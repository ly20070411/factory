using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 丹炉视觉表现（技术美术用，纯程序化，不依赖任何美术资源）。
/// 包含药材拖拽时的光晕呼吸 + 拖尾余像 + 悬停吸附；以及落药时 格子弹跳闪白 + 粒子迸发 + 涟漪。
/// 挂载方法：挂在炼丹场景任意物体（推荐 Canvas）上即可，引用部分不把棋盘拖进去也行，脚本会自动查找需要的对象。
/// </summary>
[DisallowMultipleComponent]
public class 丹炉特效 : MonoBehaviour
{
    [Header("引用（留空自动查找）")]
    public 阴阳棋盘 棋盘;
    public 阴阳炼丹界面 界面;

    [Header("配色")]
    public Color 阴色 = new Color(0.36f, 0.62f, 1.00f, 1f);
    public Color 阳色 = new Color(1.00f, 0.80f, 0.38f, 1f);
    public Color 中性色 = new Color(0.62f, 0.86f, 0.95f, 1f);

    [Header("拖拽")]
    [Tooltip("拖拽光晕的最大直径（UI 像素）")]
    public float 光晕尺寸 = 270f;
    public float 光晕呼吸速度 = 3.4f;
    [Tooltip("每隔多久留一个残影，越大越省")]
    [Range(0.01f, 0.15f)] public float 拖尾间隔 = 0.045f;
    public float 拖尾寿命 = 0.26f;
    public float 拖尾尺寸 = 150f;
    [Tooltip("悬停到丹炉上时幽灵缩到多小")]
    [Range(0.5f, 1f)] public float 吸附缩放 = 0.84f;
    public float 吸附速度 = 14f;

    [Header("落药")]
    [Tooltip("每个变化格迸出多少粒子")]
    public int 每格粒子数 = 12;
    public float 粒子速度 = 2.4f;
    public float 粒子寿命 = 0.7f;
    public float 涟漪时长 = 0.6f;
    [Tooltip("涟漪最终半径（世界单位）")]
    public float 涟漪半径 = 2.6f;
    public float 格子弹跳 = 0.18f;
    public float 格子闪光时长 = 0.3f;

    [Header("通关")]
    public float 通关波间隔 = 0.035f;

    const int 拖尾池上限 = 12;

    static readonly int 自发光编号 = Shader.PropertyToID("_EmissionColor");

    Texture2D 软圆贴图;
    Material 加色材质;
    GameObject 特效根;
    ParticleSystem 粒子;
    Mesh 环网格;

    Canvas 画布;
    RectTransform 画布框;
    RawImage 光晕;
    readonly List<RawImage> 拖尾池 = new List<RawImage>();
    int 拖尾游标;
    float 上次拖尾时刻;

    readonly Dictionary<阴阳格子, Vector3> 基缩放 = new Dictionary<阴阳格子, Vector3>();
    readonly Dictionary<阴阳格子, MaterialPropertyBlock> 属性块 = new Dictionary<阴阳格子, MaterialPropertyBlock>();

    阴阳药材图案 当前药材;
    bool 拖拽中;
    bool 悬停盘上;
    Vector2 光晕位置;

    // ---------------------------------------------------------------- 生命周期

    void Awake()
    {
        if (棋盘 == null) 棋盘 = FindObjectOfType<阴阳棋盘>();
        if (界面 == null) 界面 = FindObjectOfType<阴阳炼丹界面>();

        造资源();
        造粒子();
    }

    void OnDestroy()
    {
        if (光晕 != null) Destroy(光晕.gameObject);
        for (int i = 0; i < 拖尾池.Count; i++)
            if (拖尾池[i] != null) Destroy(拖尾池[i].gameObject);
        if (特效根 != null) Destroy(特效根);
        if (加色材质 != null) Destroy(加色材质);
        if (软圆贴图 != null) Destroy(软圆贴图);
        if (环网格 != null) Destroy(环网格);
    }

    void Update()
    {
        if (!拖拽中)
        {
            if (光晕 != null && 光晕.gameObject.activeSelf) 光晕.gameObject.SetActive(false);
            return;
        }

        确保光晕();
        if (光晕 == null) return;

        // 光晕：呼吸 + 吸附缩放
        Color 色 = 取颜色(当前药材);
        float 呼吸 = 0.6f + Mathf.PingPong(Time.time * 光晕呼吸速度, 1f) * 0.4f;
        色.a = 0.34f * 呼吸;
        光晕.color = 色;

        float 尺 = 光晕尺寸 * (0.94f + 呼吸 * 0.12f) * (悬停盘上 ? 吸附缩放 : 1f);
        光晕.rectTransform.sizeDelta = new Vector2(尺, 尺);
        光晕.rectTransform.anchoredPosition = 光晕位置;

        // 拖尾
        if (Time.time - 上次拖尾时刻 >= 拖尾间隔)
        {
            上次拖尾时刻 = Time.time;
            生成拖尾(光晕位置, 色);
        }

        // 吸附：幽灵整体缩一点，读作"要落进去了"
        if (界面 != null && 界面.幽灵框 != null)
        {
            float 目标 = 悬停盘上 ? 吸附缩放 : 1f;
            界面.幽灵框.localScale = Vector3.Lerp(界面.幽灵框.localScale,
                Vector3.one * 目标, Time.deltaTime * 吸附速度);
        }
    }

    /// <summary>在棋盘刷新之后覆写自发光，做"将变化的格子在呼吸"。</summary>
    void LateUpdate()
    {
        if (!拖拽中 || !悬停盘上 || 棋盘 == null || 当前药材 == null) return;

        int[] 变化 = 棋盘.预测变化(当前药材);
        if (变化 == null || 变化.Length == 0) return;

        float 呼吸 = 0.5f + Mathf.PingPong(Time.time * 2.1f, 1f) * 0.5f;
        Color 光 = 棋盘.变化高亮色 * (呼吸 * 棋盘.高亮强度);

        for (int i = 0; i < 变化.Length; i++)
        {
            阴阳格子 格 = 取格(变化[i]);
            if (格 != null) 设自发光(格, 光);
        }
    }

    // ---------------------------------------------------------------- 对外接口

    /// <summary>开始拖拽某味药材。</summary>
    public void 拖拽开始(阴阳药材图案 药材, Vector2 屏幕点)
    {
        当前药材 = 药材;
        拖拽中 = true;
        悬停盘上 = 棋盘 != null && 棋盘.悬停格(屏幕点) >= 0;
        上次拖尾时刻 = 0f;
        转画布坐标(屏幕点, out 光晕位置);
    }

    /// <summary>拖拽移动中，在盘上时 ghost 会被吸住。</summary>
    public void 拖拽移动(Vector2 屏幕点, bool 在盘上)
    {
        if (!拖拽中) return;
        悬停盘上 = 在盘上;
        转画布坐标(屏幕点, out 光晕位置);
    }

    /// <summary>松手收尾：清掉光晕与吸附缩放。</summary>
    public void 拖拽结束()
    {
        拖拽中 = false;
        悬停盘上 = false;
        当前药材 = null;

        if (光晕 != null) 光晕.gameObject.SetActive(false);
        if (界面 != null && 界面.幽灵框 != null) 界面.幽灵框.localScale = Vector3.one;
    }

    /// <summary>落药反馈：变化格弹跳闪白 + 迸粒子 + 中心涟漪。</summary>
    public void 落药(int[] 变化格, bool 成功, 阴阳药材图案 药材)
    {
        if (棋盘 == null) return;

        Color 色 = 取颜色(药材);

        if (!成功 || 变化格 == null || 变化格.Length == 0)
        {
            // 无效落点：只给一发发灰的小涟漪，手感上"这药白扔了"
            Color 灰 = Color.Lerp(色, new Color(0.75f, 0.78f, 0.85f, 1f), 0.7f);
            StartCoroutine(放涟漪(棋盘.transform.position + Vector3.up * 0.05f, 灰, 涟漪半径 * 0.6f));
            return;
        }

        Vector3 中心 = Vector3.zero;
        int 计数 = 0;

        for (int i = 0; i < 变化格.Length; i++)
        {
            阴阳格子 格 = 取格(变化格[i]);
            if (格 == null) continue;

            StartCoroutine(格子冲击(格, 色));
            中心 += 格.transform.position;
            计数++;

            if (粒子 != null) 喷粒子(格.transform.position + Vector3.up * 0.3f, 色);
        }

        中心 = 计数 > 0 ? 中心 / 计数 : 棋盘.transform.position;
        StartCoroutine(放涟漪(中心 + Vector3.up * 0.06f, 色, 涟漪半径));
    }

    /// <summary>通关：全盘逐格金光波 + 双环。</summary>
    public void 通关()
    {
        if (棋盘 == null) return;
        StartCoroutine(通关波());
    }

    // ---------------------------------------------------------------- 落药表现

    void 喷粒子(Vector3 位置, Color 色)
    {
        var 参 = new ParticleSystem.EmitParams
        {
            position = 位置,
            applyShapeToPosition = false,
            startColor = 色
        };
        粒子.Emit(参, Mathf.Max(1, 每格粒子数));
    }

    IEnumerator 格子冲击(阴阳格子 格, Color 色)
    {
        if (格 == null) yield break;

        Transform 变 = 格.transform;
        if (!基缩放.TryGetValue(格, out Vector3 基))
        {
            基 = 变.localScale;
            基缩放[格] = 基;
        }

        float 时长 = Mathf.Max(0.02f, 格子闪光时长);
        float 已用 = 0f;

        while (已用 < 时长)
        {
            已用 += Time.deltaTime;
            float p = Mathf.Clamp01(已用 / 时长);

            变.localScale = 基 * (1f + Mathf.Sin(p * Mathf.PI) * 格子弹跳);

            Color 闪 = 色;
            闪.a = 1f;
            设自发光(格, 闪 * ((1f - p) * 1.3f));

            yield return null;
        }

        变.localScale = 基;
        设自发光(格, Color.black);
    }

    IEnumerator 放涟漪(Vector3 位置, Color 色, float 半径)
    {
        if (环网格 == null || 加色材质 == null) yield break;

        var 物 = new GameObject("涟漪");
        物.transform.SetParent(特效根 != null ? 特效根.transform : null, false);
        物.transform.position = 位置;
        物.transform.rotation = Quaternion.Euler(-90f, 0f, 0f); // 平铺在炉面上

        物.AddComponent<MeshFilter>().sharedMesh = 环网格;

        var 材 = new Material(加色材质);
        材.mainTexture = Texture2D.whiteTexture; // 环靠顶点色，不需要贴图
        if (材.HasProperty("_Intensity")) 材.SetFloat("_Intensity", 1.8f);

        var 渲 = 物.AddComponent<MeshRenderer>();
        渲.sharedMaterial = 材;
        渲.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        渲.receiveShadows = false;

        float 起始 = 半径 * 0.18f;
        float 时长 = Mathf.Max(0.05f, 涟漪时长);
        float 已用 = 0f;

        while (已用 < 时长)
        {
            已用 += Time.deltaTime;
            float p = Mathf.Clamp01(已用 / 时长);

            float s = Mathf.Lerp(起始, 半径, 1f - Mathf.Pow(1f - p, 3f)); // 快出慢停
            物.transform.localScale = new Vector3(s, s, s);

            Color c = 色;
            c.a = (1f - p) * 0.9f;
            if (材.HasProperty("_Color")) 材.SetColor("_Color", c);

            yield return null;
        }

        Destroy(材);
        Destroy(物);
    }

    IEnumerator 通关波()
    {
        阴阳格子[] 格表 = 棋盘.格子;
        if (格表 == null) yield break;

        for (int i = 0; i < 格表.Length; i++)
        {
            if (格表[i] != null) StartCoroutine(格子冲击(格表[i], 阳色));
            yield return new WaitForSeconds(通关波间隔);
        }

        yield return new WaitForSeconds(0.12f);

        Vector3 中 = 棋盘.transform.position + Vector3.up * 0.06f;
        StartCoroutine(放涟漪(中, 阳色, 涟漪半径 * 1.2f));
        StartCoroutine(放涟漪(中 + Vector3.up * 0.02f, 阳色, 涟漪半径 * 1.8f));
    }

    // ---------------------------------------------------------------- UI（光晕 / 拖尾）

    void 确保画布()
    {
        if (画布框 != null) return;

        if (画布 == null && 界面 != null) 画布 = 界面.GetComponentInParent<Canvas>();
        if (画布 == null) 画布 = FindObjectOfType<Canvas>();
        if (画布 != null) 画布框 = 画布.rootCanvas.transform as RectTransform;
    }

    bool 转画布坐标(Vector2 屏幕点, out Vector2 局部)
    {
        确保画布();
        if (画布框 == null)
        {
            局部 = Vector2.zero;
            return false;
        }

        Camera 相机 = 画布.renderMode == RenderMode.ScreenSpaceOverlay ? null : 画布.worldCamera;
        return RectTransformUtility.ScreenPointToLocalPointInRectangle(画布框, 屏幕点, 相机, out 局部);
    }

    void 确保光晕()
    {
        if (光晕 != null) return;

        确保画布();
        if (画布框 == null) return;

        var 物 = new GameObject("药材光晕", typeof(RectTransform), typeof(RawImage));
        物.transform.SetParent(画布框, false);

        // 压在幽灵下面：加色叠在药材格上会把颜色洗掉
        if (界面 != null && 界面.幽灵框 != null)
            物.transform.SetSiblingIndex(Mathf.Max(0, 界面.幽灵框.GetSiblingIndex()));

        var 框 = 物.GetComponent<RectTransform>();
        框.anchorMin = new Vector2(0.5f, 0.5f);
        框.anchorMax = new Vector2(0.5f, 0.5f);
        框.pivot = new Vector2(0.5f, 0.5f);
        框.sizeDelta = new Vector2(光晕尺寸, 光晕尺寸);

        光晕 = 物.GetComponent<RawImage>();
        光晕.texture = 软圆贴图;
        光晕.material = 加色材质;
        光晕.raycastTarget = false;
        光晕.gameObject.SetActive(false);
    }

    void 生成拖尾(Vector2 局部, Color 色)
    {
        确保画布();
        if (画布框 == null) return;

        RawImage 图 = 取拖尾图();
        if (图 == null) return;

        var 框 = 图.rectTransform;
        框.anchoredPosition = 局部;
        框.sizeDelta = new Vector2(拖尾尺寸, 拖尾尺寸);
        框.localScale = Vector3.one;
        框.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

        Color c = 色;
        c.a = 0.28f;
        图.color = c;
        图.gameObject.SetActive(true);

        // 排在幽灵后面，别糊住药材格本身
        RectTransform 幽灵 = 界面 != null ? 界面.幽灵框 : null;
        if (幽灵 != null) 图.transform.SetSiblingIndex(Mathf.Max(0, 幽灵.GetSiblingIndex()));
        else 图.transform.SetAsLastSibling();

        StartCoroutine(拖尾淡出(图, c));
    }

    RawImage 取拖尾图()
    {
        for (int i = 0; i < 拖尾池.Count; i++)
        {
            int 位 = (拖尾游标 + i) % 拖尾池.Count;
            if (!拖尾池[位].gameObject.activeSelf)
            {
                拖尾游标 = (位 + 1) % 拖尾池.Count;
                return 拖尾池[位];
            }
        }

        if (拖尾池.Count >= 拖尾池上限) return null;

        确保画布();
        if (画布框 == null) return null;

        var 物 = new GameObject("药材拖尾", typeof(RectTransform), typeof(RawImage));
        物.transform.SetParent(画布框, false);

        var 框 = 物.GetComponent<RectTransform>();
        框.anchorMin = new Vector2(0.5f, 0.5f);
        框.anchorMax = new Vector2(0.5f, 0.5f);
        框.pivot = new Vector2(0.5f, 0.5f);

        var 图 = 物.GetComponent<RawImage>();
        图.texture = 软圆贴图;
        图.material = 加色材质;
        图.raycastTarget = false;

        拖尾池.Add(图);
        拖尾游标 = 0;
        return 图;
    }

    IEnumerator 拖尾淡出(RawImage 图, Color 起始)
    {
        float 时长 = Mathf.Max(0.02f, 拖尾寿命);
        float 已用 = 0f;

        var 框 = 图.rectTransform;
        Vector2 起始尺 = 框.sizeDelta;

        while (已用 < 时长)
        {
            已用 += Time.deltaTime;
            float p = Mathf.Clamp01(已用 / 时长);

            Color c = 起始;
            c.a = 起始.a * (1f - p) * (1f - p);
            图.color = c;

            框.sizeDelta = 起始尺 * Mathf.Lerp(1f, 0.55f, p);
            yield return null;
        }

        图.gameObject.SetActive(false);
    }

    // ---------------------------------------------------------------- 格子的自发光

    void 设自发光(阴阳格子 格, Color 色)
    {
        if (格 == null || 格.渲染器 == null) return;

        if (!属性块.TryGetValue(格, out MaterialPropertyBlock 块))
        {
            块 = new MaterialPropertyBlock();
            属性块[格] = 块;
        }

        格.渲染器.GetPropertyBlock(块);
        块.SetColor(自发光编号, 色);
        格.渲染器.SetPropertyBlock(块);
    }

    阴阳格子 取格(int 序)
    {
        if (棋盘 == null || 棋盘.格子 == null) return null;
        if (序 < 0 || 序 >= 棋盘.格子.Length) return null;
        return 棋盘.格子[序];
    }

    /// <summary>按药材里阴/阳的数量混一个主色。</summary>
    Color 取颜色(阴阳药材图案 药材)
    {
        if (药材 == null || 药材.九宫 == null) return 中性色;

        int 阴 = 0, 阳 = 0;
        int[] 值 = 药材.九宫;

        for (int i = 0; i < 值.Length; i++)
        {
            if (值[i] == 1) 阴++;
            else if (值[i] == 2) 阳++;
        }

        if (阴 + 阳 == 0) return 中性色;
        return Color.Lerp(阴色, 阳色, 阳 / (float)(阴 + 阳));
    }

    // ---------------------------------------------------------------- 程序化资源

    Texture2D 造软圆(int 尺寸)
    {
        var 图 = new Texture2D(尺寸, 尺寸, TextureFormat.RGBA32, false)
        {
            name = "丹炉软圆",
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };

        var 像素 = new Color32[尺寸 * 尺寸];
        float 半 = (尺寸 - 1) * 0.5f;

        for (int y = 0; y < 尺寸; y++)
        for (int x = 0; x < 尺寸; x++)
        {
            float dx = (x - 半) / 半;
            float dy = (y - 半) / 半;
            float r = Mathf.Sqrt(dx * dx + dy * dy);

            float a = Mathf.Clamp01(1f - r);
            a *= a; // 中心实、边缘柔

            像素[y * 尺寸 + x] = new Color32(255, 255, 255, (byte)(a * 255f));
        }

        图.SetPixels32(像素);
        图.Apply(false, false);
        return 图;
    }

    /// <summary>三道同心环：内 0.78 透明、0.94 实、1.0 透明，做出柔边圆环。</summary>
    Mesh 造环网格(int 段数)
    {
        var 网格 = new Mesh { name = "丹炉涟漪" };

        float[] 半径表 = { 0.78f, 0.94f, 1f };
        float[] 透明表 = { 0f, 1f, 0f };
        int 每环 = 段数 + 1;

        var 顶点 = new List<Vector3>();
        var 色 = new List<Color>();
        var 三角 = new List<int>();

        for (int r = 0; r < 半径表.Length; r++)
        for (int i = 0; i <= 段数; i++)
        {
            float a = i / (float)段数 * Mathf.PI * 2f;
            float 半径 = 半径表[r];
            顶点.Add(new Vector3(Mathf.Cos(a) * 半径, Mathf.Sin(a) * 半径, 0f));
            色.Add(new Color(1f, 1f, 1f, 透明表[r]));
        }

        for (int r = 0; r < 半径表.Length - 1; r++)
        for (int i = 0; i < 段数; i++)
        {
            int a = r * 每环 + i;
            int b = a + 1;
            int c = a + 每环;
            int d = c + 1;

            三角.Add(a); 三角.Add(c); 三角.Add(b);
            三角.Add(b); 三角.Add(c); 三角.Add(d);
        }

        网格.SetVertices(顶点);
        网格.SetColors(色);
        网格.SetTriangles(三角, 0);
        网格.RecalculateBounds();
        return 网格;
    }

    void 造资源()
    {
        软圆贴图 = 造软圆(128);
        环网格 = 造环网格(64);

        Shader 着色 = Shader.Find("狸奴丹坊/炼丹加色");
        if (着色 == null) 着色 = Shader.Find("Sprites/Default"); // 兜底，保证打包不空

        加色材质 = new Material(着色);
        加色材质.mainTexture = 软圆贴图;
        if (加色材质.HasProperty("_Color")) 加色材质.SetColor("_Color", Color.white);
        if (加色材质.HasProperty("_Intensity")) 加色材质.SetFloat("_Intensity", 1.4f);
        加色材质.renderQueue = 3000;
    }

    void 造粒子()
    {
        特效根 = new GameObject("丹炉特效");
        特效根.transform.SetParent(棋盘 != null ? 棋盘.transform : transform, false);

        var 物 = new GameObject("落药粒子");
        物.transform.SetParent(特效根.transform, false);

        粒子 = 物.AddComponent<ParticleSystem>();

        var 主 = 粒子.main;
        主.loop = true;
        主.playOnAwake = true;
        主.duration = 1f;
        主.startLifetime = new ParticleSystem.MinMaxCurve(粒子寿命 * 0.5f, 粒子寿命);
        主.startSpeed = new ParticleSystem.MinMaxCurve(粒子速度 * 0.3f, 粒子速度);
        主.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.17f);
        主.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        主.startColor = Color.white;
        主.gravityModifier = new ParticleSystem.MinMaxCurve(-0.06f); // 微微上飘
        主.simulationSpace = ParticleSystemSimulationSpace.World;
        主.maxParticles = 800;

        var 发射 = 粒子.emission;
        发射.enabled = true;
        发射.rateOverTime = 0f; // 只靠 Emit 手动喷

        var 形状 = 粒子.shape;
        形状.enabled = true;
        形状.shapeType = ParticleSystemShapeType.Sphere;
        形状.radius = 0.16f;
        形状.radiusThickness = 1f;

        var 色随命 = 粒子.colorOverLifetime;
        色随命.enabled = true;
        var 渐变 = new Gradient();
        渐变.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.12f), new GradientAlphaKey(0f, 1f) });
        色随命.color = new ParticleSystem.MinMaxGradient(渐变);

        var 尺随命 = 粒子.sizeOverLifetime;
        尺随命.enabled = true;
        尺随命.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
            new Keyframe(0f, 0.35f), new Keyframe(0.2f, 1f), new Keyframe(1f, 0.1f)));

        var 渲 = 物.GetComponent<ParticleSystemRenderer>();
        渲.renderMode = ParticleSystemRenderMode.Billboard;
        渲.sharedMaterial = 加色材质;
        渲.sortingOrder = 60;
        渲.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        渲.receiveShadows = false;

        粒子.Play();
    }
}
