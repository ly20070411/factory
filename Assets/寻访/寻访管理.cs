using UnityEngine;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class 寻访管理 : MonoBehaviour
{
    [Header("配方文件夹（拖入 Assets 下的文件夹即可，程序会读取其中所有配方数据资产）")]
    public Object 配方文件夹;

    [Header("抽取消耗")]
    [SerializeField] private string _小鱼干名称 = "小鱼干";
    [SerializeField] private string _小鱼干类型 = "资源";

    [Header("各稀有度抽取权重（越大越容易抽中，权重为 0 则该等级不会被抽出）")]
    [SerializeField] private float _蓝权重 = 70f;
    [SerializeField] private float _紫权重 = 25f;
    [SerializeField] private float _橙权重 = 5f;

    [Header("重复抽取时各稀有度转化线索数量（重复抽中某等级时，添加对应数量的线索）")]
    [SerializeField] private int _蓝重复线索 = 1;
    [SerializeField] private int _紫重复线索 = 3;
    [SerializeField] private int _橙重复线索 = 8;

    [Tooltip("线索物品在仓库中的名称")]
    [SerializeField] private string _线索名称 = "线索";
    [SerializeField] private string _线索类型 = "资源";

    // 运行时缓存的配方资产
    private List<配方数据> _所有配方 = new List<配方数据>();

    public static 寻访管理 实例 { get; private set; }

    void Awake()
    {
        if (实例 != null && 实例 != this)
        {
            Destroy(gameObject);
            return;
        }
        实例 = this;
    }

    void Start()
    {
        刷新配方缓存();
    }

    private void 刷新配方缓存()
    {
        _所有配方.Clear();

        if (配方文件夹 == null)
        {
            Debug.LogWarning("寻访：未挂载配方文件夹！");
            return;
        }

#if UNITY_EDITOR
        string path = AssetDatabase.GetAssetPath(配方文件夹);
        if (string.IsNullOrEmpty(path) || !AssetDatabase.IsValidFolder(path))
        {
            Debug.LogWarning($"寻访：挂载对象不是有效文件夹：{配方文件夹.name}");
            return;
        }

        string[] guids = AssetDatabase.FindAssets("t:配方数据", new[] { path });
        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            配方数据 配方 = AssetDatabase.LoadAssetAtPath<配方数据>(assetPath);
            if (配方 != null)
                _所有配方.Add(配方);
        }
#else
        配方数据[] resources配方 = Resources.LoadAll<配方数据>("");
        _所有配方.AddRange(resources配方);
#endif

        Debug.Log($"寻访：从文件夹 {配方文件夹.name} 读取到 {_所有配方.Count} 个配方。");
    }

    public void 执行寻访()
    {
        if (仓储链表管理器.实例 == null)
        {
            Debug.LogError("寻访：仓储链表管理器未找到，无法保存结果！");
            return;
        }

        // 0. 先扣小鱼干（不够则终止）
        if (!扣除小鱼干())
        {
            Debug.LogWarning("寻访失败：小鱼干不足！");
            return;
        }

        刷新配方缓存();

        if (_所有配方.Count == 0)
        {
            Debug.LogWarning("寻访失败：文件夹中没有配方数据！");
            return;
        }

        // 1. 先按权重判定稀有度
        配方数据.稀有度等级 目标稀有度 = 按权重随机稀有度();

        // 2. 筛选该稀有度的所有配方
        List<配方数据> 同级配方 = new List<配方数据>();
        foreach (var 配方 in _所有配方)
        {
            if (配方 != null && 配方.稀有度 == 目标稀有度)
                同级配方.Add(配方);
        }

        if (同级配方.Count == 0)
        {
            Debug.Log($"寻访：未抽中{目标稀有度}等级配方（该等级可能没有配方）。");
            return;
        }

        // 3. 在同类配方中随机抽取一个（可重复）
        int 随机索引 = Random.Range(0, 同级配方.Count);
        配方数据 选中配方 = 同级配方[随机索引];

        int 已有数量 = 仓储链表管理器.实例.获取数量(选中配方.配方名称, "配方");

        if (已有数量 == 0)
        {
            仓储链表管理器.实例.添加物品(选中配方.配方名称, "配方", 1);
            Debug.Log($"寻访成功！解锁配方：{选中配方.配方名称}（{目标稀有度}）");
        }
        else
        {
            int 线索数量 = 获取重复线索数量(目标稀有度);
            仓储链表管理器.实例.添加物品(_线索名称, _线索类型, 线索数量);
            Debug.Log($"寻访重复：已解锁配方「{选中配方.配方名称}」转化为线索 x{线索数量}。");
        }

        配方列表管理器 管理器 = FindObjectOfType<配方列表管理器>();
        if (管理器 != null)
            管理器.刷新列表();
    }

    /// <summary>
    /// 扣除一个小鱼干。返回是否扣除成功（库存充足）。
    /// </summary>
    private bool 扣除小鱼干()
    {
        if (string.IsNullOrEmpty(_小鱼干名称))
        {
            Debug.LogError("寻访：未配置小鱼干物品名称！");
            return false;
        }

        int 库存 = 仓储链表管理器.实例.获取数量(_小鱼干名称, _小鱼干类型);

        if (库存 <= 0)
        {
            Debug.Log($"寻访：小鱼干不足（当前 {库存}）。");
            return false;
        }

        // 使用负数量添加，即扣除 1 个小鱼干
        仓储链表管理器.实例.添加物品(_小鱼干名称, _小鱼干类型, -1);
        return true;
    }

    private 配方数据.稀有度等级 按权重随机稀有度()
    {
        float 蓝 = Mathf.Max(0f, _蓝权重);
        float 紫 = Mathf.Max(0f, _紫权重);
        float 橙 = Mathf.Max(0f, _橙权重);
        float 总权重 = 蓝 + 紫 + 橙;

        if (总权重 <= 0f)
        {
            int r = Random.Range(0, 3);
            return (r == 0) ? 配方数据.稀有度等级.蓝
                 : (r == 1) ? 配方数据.稀有度等级.紫
                            : 配方数据.稀有度等级.橙;
        }

        float roll = Random.Range(0f, 总权重);
        if (roll < 蓝) return 配方数据.稀有度等级.蓝;
        if (roll < 蓝 + 紫) return 配方数据.稀有度等级.紫;
        return 配方数据.稀有度等级.橙;
    }

    private int 获取重复线索数量(配方数据.稀有度等级 稀有度)
    {
        switch (稀有度)
        {
            case 配方数据.稀有度等级.紫: return Mathf.Max(0, _紫重复线索);
            case 配方数据.稀有度等级.橙: return Mathf.Max(0, _橙重复线索);
            case 配方数据.稀有度等级.蓝:
            default: return Mathf.Max(0, _蓝重复线索);
        }
    }
}