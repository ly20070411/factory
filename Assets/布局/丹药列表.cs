using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 丹药列表：直接挂载仓储链表管理器，解锁状态读取配方预制体（配方数据）本身。
/// 显示已解锁配方的丹药名称与图标，并支持将图标拖拽到宫位（丹药容器）。
/// 挂载在 Canvas 下的空物体（带 RectTransform）上。
/// </summary>
public class 丹药列表 : MonoBehaviour
{
    [Header("配方来源文件夹（拖入 Assets 下的文件夹）")]
    public Object 配方文件夹;

    [Header("仓储链表管理器（直接挂载，用于读写库存）")]
    public 仓储链表管理器 仓储;

    [Header("列表容器（条目会生成在此物体下）")]
    public Transform 内容容器;

    [Header("条目预制体（可选）")]
    [Tooltip("包含 Image(图标) 和 Text(名称) 的预制体；留空则用代码自动生成。")]
    public GameObject 条目预制体;

    [Header("自动生成条目的布局参数（仅当未使用预制体时生效）")]
    public float 条目高度 = 80f;

    [Header("排序")]
    [Tooltip("是否按稀有度排序（橙 > 紫 > 蓝）")]
    public bool 按稀有度排序 = true;

    [Header("空列表提示（可选）")]
    public string 空列表提示 = "尚未解锁任何丹药";

    private readonly List<配方数据> _当前配方 = new List<配方数据>();

    /// <summary>
    /// 当前已解锁丹药数量
    /// </summary>
    public int 已解锁数量 => _当前配方.Count;

    void Awake()
    {
        if (内容容器 == null)
            内容容器 = transform;

        if (仓储 == null)
            仓储 = FindObjectOfType<仓储链表管理器>();
    }

    void Start()
    {
        刷新列表();
    }

    void OnEnable()
    {
        刷新列表();
    }

    /// <summary>
    /// 加载文件夹内所有配方数据。
    /// </summary>
    private List<配方数据> 加载全部配方()
    {
        var 结果 = new List<配方数据>();

        if (配方文件夹 == null)
        {
            Debug.LogWarning("丹药列表：未挂载配方文件夹！");
            return 结果;
        }

#if UNITY_EDITOR
        string path = AssetDatabase.GetAssetPath(配方文件夹);
        if (string.IsNullOrEmpty(path) || !AssetDatabase.IsValidFolder(path))
        {
            Debug.LogWarning($"丹药列表：挂载对象不是有效文件夹：{配方文件夹.name}");
            return 结果;
        }

        string[] guids = AssetDatabase.FindAssets("t:配方数据", new[] { path });
        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            配方数据 配方 = AssetDatabase.LoadAssetAtPath<配方数据>(assetPath);
            if (配方 != null)
                结果.Add(配方);
        }
#else
        结果.AddRange(Resources.LoadAll<配方数据>(""));
#endif

        return 结果;
    }

    /// <summary>
    /// 刷新列表：清理旧条目，按“配方预制体自身解锁状态”筛选并显示。
    /// </summary>
    public void 刷新列表()
    {
        if (内容容器 == null)
        {
            Debug.LogError("丹药列表：内容容器为空，无法刷新！");
            return;
        }

        for (int i = 内容容器.childCount - 1; i >= 0; i--)
        {
            Destroy(内容容器.GetChild(i).gameObject);
        }

        _当前配方.Clear();

        var 所有配方 = 加载全部配方();
        if (所有配方.Count == 0)
        {
            Debug.LogWarning("丹药列表：文件夹中没有配方数据。");
            生成空提示();
            return;
        }

        if (仓储 == null)
        {
            Debug.LogError("丹药列表：未挂载仓储链表管理器！");
            生成空提示();
            return;
        }

        // 解锁状态来自配方预制体本身，不再读 CSV 数量
        foreach (var 配方 in 所有配方)
        {
            if (配方 == null) continue;
            if (配方.是否已解锁)
                _当前配方.Add(配方);
        }

        if (按稀有度排序)
            _当前配方.Sort((a, b) => b.稀有度.CompareTo(a.稀有度));

        foreach (var 配方 in _当前配方)
            生成条目(配方);

        if (_当前配方.Count == 0)
            生成空提示();

        Debug.Log($"丹药列表：刷新完成，共显示 {_当前配方.Count} 个已解锁丹药。");
    }

    /// <summary>
    /// 将某配方标记为已解锁，并同步写入仓储链表。
    /// </summary>
    public void 解锁配方(配方数据 配方)
    {
        if (配方 == null)
        {
            Debug.LogWarning("丹药列表：解锁目标为空！");
            return;
        }

        配方.设置解锁(true);

        if (仓储 != null)
        {
            int 已有数量 = 仓储.获取数量(配方.配方名称, "配方");
            if (已有数量 == 0)
                仓储.添加物品(配方.配方名称, "配方", 1, true);
            else
                仓储.设置解锁状态(配方.配方名称, "配方", true);
        }

        刷新列表();
    }

    /// <summary>
    /// 生成一个丹药条目（优先用预制体，否则代码生成）。
    /// </summary>
    private void 生成条目(配方数据 配方)
    {
        GameObject go = 条目预制体 != null
            ? Instantiate(条目预制体, 内容容器)
            : 创建默认条目();

        go.name = 配方.获取显示名称();

        // 图标
        Image 图标 = go.GetComponentInChildren<Image>();
        if (图标 != null)
        {
            Sprite 显示图标 = 配方.获取显示图标();
            if (显示图标 != null)
            {
                图标.sprite = 显示图标;
                图标.enabled = true;
            }
            else
            {
                图标.enabled = false;
            }
        }

        // 名称
        Text 文本 = go.GetComponentInChildren<Text>();
        if (文本 != null)
        {
            文本.text = 配方.获取显示名称();
            文本.color = 配方.获取稀有度颜色();
        }

        // 挂配方引用
        var 条目组件 = go.GetComponent<丹药列表条目>();
        if (条目组件 == null)
            条目组件 = go.AddComponent<丹药列表条目>();
        条目组件.设置配方(配方);

        // 给图标物体挂拖拽组件
        GameObject 图标物体 = 图标 != null ? 图标.gameObject : go;
        var 拖 = 图标物体.GetComponent<丹药拖拽>();
        if (拖 == null)
            拖 = 图标物体.AddComponent<丹药拖拽>();
        拖.设置配方(配方);
    }

    /// <summary>
    /// 生成空列表提示文本。
    /// </summary>
    private void 生成空提示()
    {
        if (string.IsNullOrEmpty(空列表提示))
            return;

        GameObject go = new GameObject("提示", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(内容容器, false);

        Text 文本 = go.GetComponent<Text>();
        文本.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        文本.fontSize = 24;
        文本.alignment = TextAnchor.MiddleCenter;
        文本.color = new Color(0.7f, 0.7f, 0.7f, 1f);
        文本.text = 空列表提示;

        var rect = (RectTransform)go.transform;
        rect.sizeDelta = new Vector2(0f, 条目高度);
    }

    /// <summary>
    /// 用代码动态创建一个“图标 + 名称”的默认条目。
    /// </summary>
    private GameObject 创建默认条目()
    {
        GameObject go = new GameObject("丹药条目", typeof(RectTransform));
        go.transform.SetParent(内容容器, false);

        var rect = (RectTransform)go.transform;
        rect.sizeDelta = new Vector2(0f, 条目高度);

        // 图标
        GameObject 图标物体 = new GameObject("图标", typeof(RectTransform), typeof(Image));
        图标物体.transform.SetParent(go.transform, false);
        var 图标Rect = (RectTransform)图标物体.transform;
        图标Rect.anchorMin = new Vector2(0f, 0.5f);
        图标Rect.anchorMax = new Vector2(0f, 0.5f);
        图标Rect.pivot = new Vector2(0f, 0.5f);
        图标Rect.anchoredPosition = new Vector2(10f, 0f);
        图标Rect.sizeDelta = new Vector2(条目高度 - 10f, 条目高度 - 10f);

        // 名称
        GameObject 文本物体 = new GameObject("名称", typeof(RectTransform), typeof(Text));
        文本物体.transform.SetParent(go.transform, false);

        Text 文本 = 文本物体.GetComponent<Text>();
        文本.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        文本.fontSize = 24;
        文本.alignment = TextAnchor.MiddleLeft;
        文本.color = Color.white;

        var 文本Rect = (RectTransform)文本物体.transform;
        文本Rect.anchorMin = Vector2.zero;
        文本Rect.anchorMax = Vector2.one;
        文本Rect.pivot = new Vector2(0f, 0.5f);
        文本Rect.offsetMin = new Vector2(条目高度, 0f);
        文本Rect.offsetMax = Vector2.zero;

        return go;
    }
}

/// <summary>
/// 挂在每个丹药条目上，保存配方引用，方便点击查看详情。
/// </summary>
public class 丹药列表条目 : MonoBehaviour
{
    public 配方数据 配方 { get; private set; }

    public void 设置配方(配方数据 数据)
    {
        配方 = 数据;
    }
}