#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 一键生成「炼丹」3D 场景：九宫丹炉、目标丹图、右栏药材与拖拽界面。
/// 菜单：工具 / 阴阳炼丹 / 生成炼丹场景
/// </summary>
public static class 阴阳场景构建器
{
    public const string 场景路径 = "Assets/Scenes/炼丹.unity";
    public const string 材质目录 = "Assets/炼丹/阴阳斗法/材质";
    public const string 主场景路径 = "Assets/using UnityEngine;.unity";

    static readonly Color 金色 = new Color(0.93f, 0.80f, 0.50f, 1f);
    static readonly Color 米白 = new Color(0.90f, 0.88f, 0.82f, 1f);
    static readonly Color 灰白 = new Color(0.62f, 0.65f, 0.73f, 1f);
    static readonly Color 面板底 = new Color(0.07f, 0.08f, 0.115f, 0.92f);
    static readonly Color 卡片底 = new Color(0.105f, 0.115f, 0.16f, 0.96f);

    static Font 常规字体;
    static Font 标题字体;
    static Material 空材质;
    static Material 阴材质;
    static Material 阳材质;
    static Material 底板材质;
    static Material 地面材质;

    const string 丹药目录 = "Assets/Resources/丹药";
    const string 订单目录 = "Assets/Resources/订单";
    const string 药材资产目录 = "Assets/炼丹/药材/阴阳";

    [MenuItem("工具/阴阳炼丹/生成炼丹场景")]
    public static void 生成()
    {
        准备资源();
        建数据资产();

        var 场景 = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        建环境();
        阴阳棋盘 棋盘 = 建丹炉();
        建界面(棋盘);

        EditorSceneManager.MarkSceneDirty(场景);
        EditorSceneManager.SaveScene(场景, 场景路径);
        AssetDatabase.SaveAssets();
        加入构建设置();

        Debug.Log("炼丹场景已生成：" + 场景路径);
    }

    [MenuItem("工具/阴阳炼丹/把炼丹按钮接入新场景")]
    public static void 接入主界面按钮()
    {
        准备资源();

        var 场景 = EditorSceneManager.OpenScene(主场景路径, OpenSceneMode.Single);
        GameObject 按钮物 = GameObject.Find("炼丹");

        if (按钮物 == null)
        {
            Debug.LogError("主界面未找到名为「炼丹」的按钮");
            return;
        }

        炼丹入口 入口 = 按钮物.GetComponent<炼丹入口>();
        if (入口 == null) 入口 = 按钮物.AddComponent<炼丹入口>();
        入口.目标场景路径 = 场景路径;

        // 清掉按钮原有的持久绑定，避免与场景跳转同时触发
        UnityEngine.UI.Button 按钮 = 按钮物.GetComponent<UnityEngine.UI.Button>();
        if (按钮 != null)
        {
            int 数 = 按钮.onClick.GetPersistentEventCount();
            for (int i = 数 - 1; i >= 0; i--) UnityEditor.Events.UnityEventTools.RemovePersistentListener(按钮.onClick, i);
        }

        EditorSceneManager.MarkSceneDirty(场景);
        EditorSceneManager.SaveScene(场景);
        加入构建设置();

        Debug.Log("已将「炼丹」按钮接入场景：" + 场景路径);
    }

    // ---------------------------------------------------------------- 资源

    static void 准备资源()
    {
        确保文件夹("Assets/Scenes");
        确保文件夹(材质目录);

        常规字体 = AssetDatabase.LoadAssetAtPath<Font>("Assets/字体/DENG.TTF");
        标题字体 = AssetDatabase.LoadAssetAtPath<Font>("Assets/字体/DENGB.TTF");
        if (常规字体 == null) 常规字体 = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (标题字体 == null) 标题字体 = 常规字体;

        空材质 = 建材质("空", new Color(0.17f, 0.18f, 0.22f, 1f), 0.20f, 0.35f);
        阴材质 = 建材质("阴", new Color(0.22f, 0.33f, 0.60f, 1f), 0.08f, 0.45f);
        阳材质 = 建材质("阳", new Color(0.93f, 0.72f, 0.30f, 1f), 0.10f, 0.50f);
        底板材质 = 建材质("丹炉底", new Color(0.10f, 0.11f, 0.15f, 1f), 0.45f, 0.55f);
        地面材质 = 建材质("地面", new Color(0.045f, 0.05f, 0.07f, 1f), 0.25f, 0.30f);
    }

    static Material 建材质(string 名, Color 色, float 金属, float 光滑)
    {
        string 路径 = 材质目录 + "/" + 名 + ".mat";
        Material 旧 = AssetDatabase.LoadAssetAtPath<Material>(路径);
        if (旧 != null) return 旧;

        Material 材 = new Material(Shader.Find("Standard"));
        材.color = 色;
        材.SetFloat("_Metallic", 金属);
        材.SetFloat("_Glossiness", 光滑);
        材.EnableKeyword("_EMISSION");
        材.SetColor("_EmissionColor", Color.black);
        材.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;

        AssetDatabase.CreateAsset(材, 路径);
        return 材;
    }

    static void 确保文件夹(string 路径)
    {
        if (AssetDatabase.IsValidFolder(路径)) return;

        string 父 = System.IO.Path.GetDirectoryName(路径);
        string 名 = System.IO.Path.GetFileName(路径);
        if (!string.IsNullOrEmpty(父)) 父 = 父.Replace('\\', '/');
        if (!string.IsNullOrEmpty(父) && !AssetDatabase.IsValidFolder(父)) 确保文件夹(父);

        AssetDatabase.CreateFolder(父, 名);
    }

    static void 加入构建设置()
    {
        List<EditorBuildSettingsScene> 列表 = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        bool 有主 = false;
        bool 有新 = false;

        for (int i = 0; i < 列表.Count; i++)
        {
            if (列表[i].path == 主场景路径) 有主 = true;
            if (列表[i].path == 场景路径) 有新 = true;
        }

        if (!有主) 列表.Insert(0, new EditorBuildSettingsScene(主场景路径, true));
        if (!有新) 列表.Add(new EditorBuildSettingsScene(场景路径, true));

        EditorBuildSettings.scenes = 列表.ToArray();
    }

    // ---------------------------------------------------------------- 数据资产

    static void 建数据资产()
    {
        确保文件夹("Assets/Resources");
        确保文件夹(丹药目录);
        确保文件夹(订单目录);
        确保文件夹(药材资产目录);

        丹药数据 丹一 = 建丹药("丹药一", 0, new[] { "朱砂", "青黛" }, new[] { 1, 1 });
        丹药数据 丹二 = 建丹药("丹药二", 1, new[] { "朱砂", "青黛", "云母" }, new[] { 1, 1, 1 });
        丹药数据 丹三 = 建丹药("丹药三", 2, new[] { "朱砂", "青黛", "云母" }, new[] { 2, 1, 1 });
        丹药数据 丹四 = 建丹药("丹药四", 3, new[] { "朱砂", "雄黄", "寒水石", "紫石英", "云母" }, new[] { 1, 1, 1, 1, 1 });

        建订单("订单_1_1", 60, 1, new[] { 丹一 }, new[] { 1 });
        建订单("订单_1_2", 80, 1, new[] { 丹二 }, new[] { 1 });
        建订单("订单_1_3", 100, 1, new[] { 丹三 }, new[] { 1 });

        建订单("订单_2_1", 80, 2, new[] { 丹二 }, new[] { 1 });
        建订单("订单_2_2", 100, 2, new[] { 丹三 }, new[] { 1 });
        建订单("订单_2_3", 120, 2, new[] { 丹四 }, new[] { 1 });

        建订单("订单_3_1", 120, 3, new[] { 丹一 }, new[] { 2 });
        建订单("订单_3_2", 220, 3, new[] { 丹三, 丹四 }, new[] { 1, 1 });
        建订单("订单_3_3", 160, 3, new[] { 丹二 }, new[] { 2 });

        建订单("订单_4_1", 240, 4, new[] { 丹四 }, new[] { 2 });
        建订单("订单_4_2", 140, 4, new[] { 丹一, 丹二 }, new[] { 1, 1 });
        建订单("订单_4_3", 220, 4, new[] { 丹三, 丹四 }, new[] { 1, 1 });

        AssetDatabase.SaveAssets();
    }

    static 丹药数据 建丹药(string 名, int 关卡, string[] 药材名, int[] 数量)
    {
        string 路径 = 丹药目录 + "/" + 名 + ".asset";
        丹药数据 资产 = AssetDatabase.LoadAssetAtPath<丹药数据>(路径);
        if (资产 != null) return 资产; // 已有资产保留编辑结果，不覆盖

        资产 = ScriptableObject.CreateInstance<丹药数据>();
        AssetDatabase.CreateAsset(资产, 路径);

        资产.丹药名称 = 名;
        资产.目标九宫 = (int[])阴阳关卡库.目标[关卡].Clone();
        资产.所需药材 = new List<丹药数据.药材需求>();

        for (int i = 0; i < 药材名.Length; i++)
        {
            药材数据 材 = AssetDatabase.LoadAssetAtPath<药材数据>(药材资产目录 + "/" + 药材名[i] + ".asset");
            if (材 == null)
            {
                材 = ScriptableObject.CreateInstance<药材数据>();
                材.药材名称 = 药材名[i];
                材.基础价格 = 20;
                AssetDatabase.CreateAsset(材, 药材资产目录 + "/" + 药材名[i] + ".asset");
            }

            资产.所需药材.Add(new 丹药数据.药材需求 { 药材 = 材, 数量 = 数量[i] });
        }

        EditorUtility.SetDirty(资产);
        return 资产;
    }

    static 订单数据 建订单(string 名, int 奖励, int 天, 丹药数据[] 丹药, int[] 数量)
    {
        string 路径 = 订单目录 + "/" + 名 + ".asset";
        订单数据 资产 = AssetDatabase.LoadAssetAtPath<订单数据>(路径);
        if (资产 != null) return 资产; // 已有订单保留编辑结果，不覆盖

        资产 = ScriptableObject.CreateInstance<订单数据>();
        AssetDatabase.CreateAsset(资产, 路径);

        资产.订单名称 = 名;
        资产.奖励 = 奖励;
        资产.出现天数 = 天;
        资产.所需丹药 = new List<订单数据.丹药需求>();

        for (int i = 0; i < 丹药.Length; i++)
        {
            if (丹药[i] == null) continue;
            资产.所需丹药.Add(new 订单数据.丹药需求 { 丹药 = 丹药[i], 数量 = 数量[i] });
        }

        EditorUtility.SetDirty(资产);
        return 资产;
    }

    // ---------------------------------------------------------------- 场景

    static void 建环境()
    {
        GameObject 相机物 = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        相机物.tag = "MainCamera";
        相机物.transform.position = new Vector3(0f, 7.4f, -5.0f);
        相机物.transform.rotation = Quaternion.Euler(56f, 0f, 0f);

        Camera 相机 = 相机物.GetComponent<Camera>();
        相机.clearFlags = CameraClearFlags.SolidColor;
        相机.backgroundColor = new Color(0.035f, 0.04f, 0.055f, 1f);
        相机.fieldOfView = 45f;
        相机.nearClipPlane = 0.1f;
        相机.farClipPlane = 300f;

        GameObject 光物 = new GameObject("Directional Light", typeof(Light));
        光物.transform.rotation = Quaternion.Euler(52f, -38f, 0f);
        Light 光 = 光物.GetComponent<Light>();
        光.type = LightType.Directional;
        光.color = new Color(1f, 0.96f, 0.90f);
        光.intensity = 1.15f;
        光.shadows = LightShadows.Soft;

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.16f, 0.18f, 0.24f);
        RenderSettings.fog = false;

        GameObject 地 = GameObject.CreatePrimitive(PrimitiveType.Plane);
        地.name = "地面";
        地.transform.position = new Vector3(0f, -0.45f, 0f);
        地.transform.localScale = new Vector3(8f, 1f, 8f);
        地.GetComponent<MeshRenderer>().sharedMaterial = 地面材质;
    }

    static 阴阳棋盘 建丹炉()
    {
        GameObject 根 = new GameObject("丹炉");
        GameObject 盘 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        盘.name = "炉盘";
        盘.transform.SetParent(根.transform, false);
        盘.transform.localPosition = new Vector3(0f, -0.12f, 0f);
        盘.transform.localScale = new Vector3(4.35f, 0.24f, 4.35f);
        盘.GetComponent<MeshRenderer>().sharedMaterial = 底板材质;

        GameObject 容器 = new GameObject("九宫");
        容器.transform.SetParent(根.transform, false);

        阴阳棋盘 棋盘 = 根.AddComponent<阴阳棋盘>();
        棋盘.格子 = new 阴阳格子[9];
        棋盘.空材质 = 空材质;
        棋盘.阴材质 = 阴材质;
        棋盘.阳材质 = 阳材质;

        for (int r = 0; r < 3; r++)
        for (int c = 0; c < 3; c++)
        {
            int 序 = r * 3 + c;
            GameObject 格 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            格.name = "丹格" + 序;
            格.transform.SetParent(容器.transform, false);
            格.transform.localPosition = new Vector3((c - 1) * 1.32f, 0.17f, (1 - r) * 1.32f);
            格.transform.localScale = new Vector3(1.06f, 0.34f, 1.06f);
            格.GetComponent<MeshRenderer>().sharedMaterial = 空材质;

            阴阳格子 组件 = 格.AddComponent<阴阳格子>();
            组件.序号 = 序;
            组件.渲染器 = 格.GetComponent<MeshRenderer>();
            棋盘.格子[序] = 组件;
        }

        return 棋盘;
    }

    // ---------------------------------------------------------------- 界面

    static void 建界面(阴阳棋盘 棋盘)
    {
        GameObject 画布物 = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas 画布 = 画布物.GetComponent<Canvas>();
        画布.renderMode = RenderMode.ScreenSpaceOverlay;
        画布.sortingOrder = 10;

        CanvasScaler 缩放 = 画布物.GetComponent<CanvasScaler>();
        缩放.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        缩放.referenceResolution = new Vector2(1920f, 1080f);
        缩放.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        缩放.matchWidthOrHeight = 0.5f;

        new GameObject("EventSystem",
            typeof(UnityEngine.EventSystems.EventSystem),
            typeof(UnityEngine.EventSystems.StandaloneInputModule));

        Transform 根 = 画布物.transform;

        阴阳炼丹界面 界面 = 画布物.AddComponent<阴阳炼丹界面>();
        界面.棋盘 = 棋盘;
        界面.字体 = 常规字体;
        界面.返回场景路径 = 主场景路径;

        // 拖拽 / 落药的视觉表现（纯程序化，不依赖美术资源）
        丹炉特效 特效 = 画布物.AddComponent<丹炉特效>();
        特效.棋盘 = 棋盘;
        特效.界面 = 界面;
        界面.特效 = 特效;

        // 顶部
        文字(根, "标题", "阴阳丹炉", 52, 金色, TextAnchor.MiddleLeft, 标题字体,
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(48f, -20f), new Vector2(720f, 60f));

        Text 关卡标题 = 文字(根, "关卡标题", "初爻", 26, new Color(0.86f, 0.78f, 0.58f),
            TextAnchor.MiddleLeft, 常规字体, new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(48f, -84f), new Vector2(720f, 34f));

        Text 副标题 = 文字(根, "副标题", "第 1 关 / 共 4 关", 20, 灰白, TextAnchor.MiddleLeft, 常规字体,
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(48f, -118f), new Vector2(720f, 28f));

        文字(根, "规则", "拖拽药材整块落入丹炉：空格赋属性；同属性相叠反转，异属性不变。", 19,
            new Color(0.55f, 0.58f, 0.68f), TextAnchor.MiddleLeft, 常规字体,
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(48f, -150f), new Vector2(1020f, 26f), true);

        Button 返回按钮 = 按钮(根, "返回", "返回", new Vector2(1, 1), new Vector2(1, 1),
            new Vector2(-48f, -20f), new Vector2(140f, 48f), new Color(0.13f, 0.14f, 0.19f, 0.95f), 22);

        // 目标面板
        Image 目标面板 = 面板(根, "目标面板", new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(44f, 206f), new Vector2(340f, 436f), 面板底);

        文字(目标面板.transform, "目标标题", "目标丹图", 26, 金色, TextAnchor.MiddleCenter, 常规字体,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0f, -18f), new Vector2(300f, 36f));

        RectTransform 目标宫格 = 宫格(目标面板.transform, "目标宫格", new Vector2(0.5f, 1),
            new Vector2(0.5f, 1), new Vector2(0f, -64f), 78f, 6f);

        面板(目标面板.transform, "阴标", new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(40f, 30f), new Vector2(22f, 22f), 阴阳工具.主色(阴阳属性.阴));
        文字(目标面板.transform, "阴字", "阴", 20, 米白, TextAnchor.MiddleLeft, 常规字体,
            new Vector2(0, 0), new Vector2(0, 0), new Vector2(68f, 30f), new Vector2(46f, 22f));

        面板(目标面板.transform, "阳标", new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(138f, 30f), new Vector2(22f, 22f), 阴阳工具.主色(阴阳属性.阳));
        文字(目标面板.transform, "阳字", "阳", 20, 米白, TextAnchor.MiddleLeft, 常规字体,
            new Vector2(0, 0), new Vector2(0, 0), new Vector2(166f, 30f), new Vector2(46f, 22f));

        面板(目标面板.transform, "空标", new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(236f, 30f), new Vector2(22f, 22f), 阴阳工具.主色(阴阳属性.空));
        文字(目标面板.transform, "空字", "空", 20, 米白, TextAnchor.MiddleLeft, 常规字体,
            new Vector2(0, 0), new Vector2(0, 0), new Vector2(264f, 30f), new Vector2(46f, 22f));

        // 药材栏
        Image 药材栏 = 面板(根, "药材栏", new Vector2(1, 0.5f), new Vector2(1, 0.5f),
            new Vector2(-44f, 0f), new Vector2(400f, 780f), 面板底);

        文字(药材栏.transform, "药材标题", "药材", 26, 金色, TextAnchor.MiddleCenter, 常规字体,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0f, -18f), new Vector2(360f, 36f));

        string[] 药名 = { "朱砂", "青黛", "雄黄", "寒水石", "紫石英", "云母" };
        int[][] 药图 =
        {
            new[] { 2, 0, 2, 0, 2, 0, 2, 0, 2 },
            new[] { 0, 1, 0, 1, 0, 1, 0, 1, 0 },
            new[] { 2, 2, 0, 2, 0, 0, 0, 0, 2 },
            new[] { 0, 1, 1, 0, 1, 0, 1, 0, 0 },
            new[] { 2, 2, 2, 0, 0, 0, 2, 2, 2 },
            new[] { 1, 0, 1, 1, 0, 1, 1, 0, 1 }
        };
        Vector2[] 药位 =
        {
            new Vector2(16f, -58f),
            new Vector2(208f, -58f),
            new Vector2(16f, -270f),
            new Vector2(208f, -270f),
            new Vector2(16f, -482f),
            new Vector2(208f, -482f)
        };

        List<阴阳药材卡> 卡列表 = new List<阴阳药材卡>();
        for (int i = 0; i < 药名.Length; i++)
        {
            RectTransform 卡框 = 矩形(药材栏.transform, "药材卡_" + 药名[i], new Vector2(0, 1),
                new Vector2(0, 1), 药位[i], new Vector2(176f, 200f));

            Image 卡图 = 卡框.gameObject.AddComponent<Image>();
            卡图.color = 卡片底;

            阴阳药材卡 卡 = 卡框.gameObject.AddComponent<阴阳药材卡>();
            卡.药材 = new 阴阳药材图案(药名[i], 药图[i]);
            卡.界面 = 界面;
            卡.字体 = 常规字体;
            卡.卡底 = 卡图;
            卡.宫格容器 = 宫格(卡框, "宫格", new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0f, -12f), 40f, 6f);
            卡.名称文字 = 文字(卡框, "名", 药名[i], 22, 米白, TextAnchor.MiddleCenter, 常规字体,
                new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0f, 10f), new Vector2(160f, 26f));
            卡.构建();
            卡列表.Add(卡);
        }

        文字(药材栏.transform, "药材提示", "空格可赋属性 · 拖入即整块生效", 18, 灰白, TextAnchor.MiddleCenter,
            常规字体, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0f, 22f), new Vector2(360f, 26f));

        // 底部
        Text 状态文字 = 文字(根, "状态", "拖拽右侧药材入炉…", 22, new Color(0.80f, 0.82f, 0.88f),
            TextAnchor.MiddleCenter, 常规字体, new Vector2(0.5f, 0), new Vector2(0.5f, 0),
            new Vector2(0f, 42f), new Vector2(1000f, 34f));

        Button 重置按钮 = 按钮(根, "重置", "重置", new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(44f, 44f), new Vector2(140f, 48f), new Color(0.16f, 0.17f, 0.22f, 0.95f), 22);
        Button 撤销按钮 = 按钮(根, "撤销", "撤销", new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(196f, 44f), new Vector2(140f, 48f), new Color(0.16f, 0.17f, 0.22f, 0.95f), 22);

        Text 订单文本 = 文字(根, "订单", "", 20, new Color(0.74f, 0.76f, 0.84f), TextAnchor.MiddleCenter,
            常规字体, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0f, -196f), new Vector2(1400f, 30f));

        Button 炼丹按钮 = 按钮(根, "炼制", "炼 丹", new Vector2(1, 0), new Vector2(1, 0),
            new Vector2(-60f, 60f), new Vector2(220f, 56f), new Color(0.30f, 0.23f, 0.10f, 1f), 28);

        Button 回市场按钮 = 按钮(根, "回市场", "回市场", new Vector2(1, 0), new Vector2(1, 0),
            new Vector2(-300f, 60f), new Vector2(220f, 56f), new Color(0.16f, 0.17f, 0.22f, 0.95f), 24);
        回市场按钮.gameObject.SetActive(false);

        // 通关面板
        Image 通关面板 = 面板(根, "通关面板", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 40f), new Vector2(560f, 270f), new Color(0.09f, 0.08f, 0.06f, 0.97f));

        文字(通关面板.transform, "成丹", "成丹", 84, 金色, TextAnchor.MiddleCenter, 标题字体,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0f, -30f), new Vector2(460f, 100f));
        文字(通关面板.transform, "说明", "丹图已成 · 点「炼丹」完成炼制", 24, 米白, TextAnchor.MiddleCenter,
            常规字体, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0f, -132f), new Vector2(460f, 34f));

        Button 下一关按钮 = 按钮(通关面板.transform, "下一关", "回市场", new Vector2(0.5f, 0),
            new Vector2(0.5f, 0), new Vector2(0f, 28f), new Vector2(220f, 54f),
            new Color(0.30f, 0.22f, 0.10f, 1f), 24);

        通关面板.gameObject.SetActive(false);

        // 数据
        界面.关卡标题 = 关卡标题;
        界面.副标题 = 副标题;
        界面.状态文字 = 状态文字;
        界面.订单文本 = 订单文本;
        界面.炼丹按钮 = 炼丹按钮;
        界面.回市场按钮 = 回市场按钮;
        界面.目标宫格容器 = 目标宫格;
        界面.通关面板 = 通关面板.gameObject;
        界面.下一关按钮 = 下一关按钮;
        界面.重置按钮 = 重置按钮;
        界面.撤销按钮 = 撤销按钮;
        界面.返回按钮 = 返回按钮;
        界面.药材卡列表 = 卡列表;

        界面.关卡列表 = new List<阴阳关卡数据>
        {
            关("初爻", new int[9], new[] { 2, 1, 2, 1, 2, 1, 2, 1, 2 }),
            关("两仪", new int[9], new[] { 1, 1, 1, 2, 2, 2, 1, 1, 1 }),
            关("三才", new int[9], new[] { 2, 1, 2, 2, 1, 2, 2, 1, 2 }),
            关("归元", new int[9], new[] { 2, 2, 2, 2, 2, 1, 2, 2, 2 })
        };

        string[] 丹药名 = { "丹药一", "丹药二", "丹药三", "丹药四" };
        for (int i = 0; i < 界面.关卡列表.Count && i < 丹药名.Length; i++)
            界面.关卡列表[i].产出丹药 = 丹药名[i];

        界面.构建目标格();
        界面.载入丹药(null);
    }

    static 阴阳关卡数据 关(string 名, int[] 初始, int[] 目标)
    {
        return new 阴阳关卡数据 { 名称 = 名, 初始九宫 = 初始, 目标九宫 = 目标 };
    }

    // ---------------------------------------------------------------- 组件工厂

    static RectTransform 矩形(Transform 父, string 名, Vector2 锚, Vector2 轴, Vector2 位, Vector2 尺)
    {
        GameObject 物 = new GameObject(名, typeof(RectTransform));
        物.transform.SetParent(父, false);

        RectTransform 框 = 物.GetComponent<RectTransform>();
        框.anchorMin = 锚;
        框.anchorMax = 锚;
        框.pivot = 轴;
        框.anchoredPosition = 位;
        框.sizeDelta = 尺;
        return 框;
    }

    static Text 文字(Transform 父, string 名, string 内容, int 字号, Color 色, TextAnchor 对齐,
        Font 字体, Vector2 锚, Vector2 轴, Vector2 位, Vector2 尺, bool 换行 = false)
    {
        RectTransform 框 = 矩形(父, 名, 锚, 轴, 位, 尺);
        Text 文 = 框.gameObject.AddComponent<Text>();
        文.font = 字体;
        文.text = 内容;
        文.fontSize = 字号;
        文.color = 色;
        文.alignment = 对齐;
        文.horizontalOverflow = 换行 ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
        文.verticalOverflow = VerticalWrapMode.Overflow;
        文.raycastTarget = false;
        return 文;
    }

    static Image 面板(Transform 父, string 名, Vector2 锚, Vector2 轴, Vector2 位, Vector2 尺, Color 色)
    {
        RectTransform 框 = 矩形(父, 名, 锚, 轴, 位, 尺);
        Image 图 = 框.gameObject.AddComponent<Image>();
        图.color = 色;
        图.raycastTarget = false;

        Outline 边 = 框.gameObject.AddComponent<Outline>();
        边.effectColor = new Color(0.72f, 0.60f, 0.34f, 0.28f);
        边.effectDistance = new Vector2(1f, -1f);
        return 图;
    }

    static Button 按钮(Transform 父, string 名, string 内容, Vector2 锚, Vector2 轴, Vector2 位,
        Vector2 尺, Color 底色, int 字号)
    {
        RectTransform 框 = 矩形(父, 名, 锚, 轴, 位, 尺);
        Image 图 = 框.gameObject.AddComponent<Image>();
        图.color = 底色;

        Button 钮 = 框.gameObject.AddComponent<Button>();
        钮.targetGraphic = 图;

        ColorBlock 色块 = 钮.colors;
        色块.normalColor = Color.white;
        色块.highlightedColor = new Color(1f, 0.95f, 0.82f, 1f);
        色块.pressedColor = new Color(0.85f, 0.80f, 0.70f, 1f);
        色块.selectedColor = Color.white;
        钮.colors = 色块;

        文字(框, "字", 内容, 字号, new Color(0.93f, 0.88f, 0.78f), TextAnchor.MiddleCenter,
            常规字体, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
            尺 - new Vector2(8f, 8f));

        return 钮;
    }

    static RectTransform 宫格(Transform 父, string 名, Vector2 锚, Vector2 轴, Vector2 位,
        float 格尺寸, float 间距)
    {
        RectTransform 框 = 矩形(父, 名, 锚, 轴, 位,
            new Vector2(格尺寸 * 3f + 间距 * 2f, 格尺寸 * 3f + 间距 * 2f));

        GridLayoutGroup 布 = 框.gameObject.AddComponent<GridLayoutGroup>();
        布.cellSize = new Vector2(格尺寸, 格尺寸);
        布.spacing = new Vector2(间距, 间距);
        布.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        布.constraintCount = 3;
        布.childAlignment = TextAnchor.MiddleCenter;
        布.padding = new RectOffset(0, 0, 0, 0);

        return 框;
    }
}
#endif
