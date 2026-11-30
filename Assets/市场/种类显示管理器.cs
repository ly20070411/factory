using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class 种类显示管理器 : MonoBehaviour
{
    public enum 显示种类 { 药材, 金属, 藏品, 杂物, 出售 }

    [System.Serializable]
    public class 手动映射条目
    {
        public string 名称;
        public Sprite 图标;
        public int 价格;
    }

    [Header("UI 设置")]
    public GameObject 条目预制件;
    public Transform 内容父物体;

    [Header("导航按钮（拖入对应 Button，启动自动绑定）")]
    public Button 药材按钮;
    public Button 金属按钮;
    public Button 藏品按钮;
    public Button 杂物按钮;
    public Button 出售按钮;

    [Header("栏位切换（按页面启用/禁用）")]
    public GameObject 信息栏物体;   // 购买相关空物体（非出售页启用）
    public GameObject 出售栏物体;   // 出售相关空物体（出售页启用）

    [Header("资产文件夹")]
    public UnityEngine.Object 药材文件夹;
    public UnityEngine.Object 金属文件夹;
    public UnityEngine.Object 藏品文件夹;
    public UnityEngine.Object 丹药文件夹;   // 配方文件夹（出售页用）

    [Header("杂物映射")]
    public 手动映射条目[] 杂物映射;

    [Header("当前种类")]
    public 显示种类 当前种类 = 显示种类.药材;

    private 药材数据[] 药材列表 = new 药材数据[0];
    private 金属爻位数据[] 金属列表 = new 金属爻位数据[0];
    private 藏品数据[] 藏品列表 = new 藏品数据[0];
    private 配方数据[] 丹药列表 = new 配方数据[0];

    private List<GameObject> 图标实例列表 = new List<GameObject>();

    void Start()
    {
#if UNITY_EDITOR
        加载所有资产();
#endif
        绑定按钮();
        切换栏位();
        刷新显示();
    }

    // ---------- 按钮绑定 ----------

    private void 绑定按钮()
    {
        if (药材按钮 != null) 药材按钮.onClick.AddListener(() => 切换页面(显示种类.药材));
        if (金属按钮 != null) 金属按钮.onClick.AddListener(() => 切换页面(显示种类.金属));
        if (藏品按钮 != null) 藏品按钮.onClick.AddListener(() => 切换页面(显示种类.藏品));
        if (杂物按钮 != null) 杂物按钮.onClick.AddListener(() => 切换页面(显示种类.杂物));
        if (出售按钮 != null) 出售按钮.onClick.AddListener(() => 切换页面(显示种类.出售));
    }

    // ---------- 页面切换 ----------

    public void 显示药材() => 切换页面(显示种类.药材);
    public void 显示金属() => 切换页面(显示种类.金属);
    public void 显示藏品() => 切换页面(显示种类.藏品);
    public void 显示杂物() => 切换页面(显示种类.杂物);
    public void 显示出售() => 切换页面(显示种类.出售);

    private void 切换页面(显示种类 种类)
    {
        当前种类 = 种类;
        切换栏位();
        刷新显示();
    }

    public void 切换栏位()
    {
        bool 是出售页 = 当前种类 == 显示种类.出售;

        if (信息栏物体 != null)
            信息栏物体.SetActive(!是出售页);

        if (出售栏物体 != null)
            出售栏物体.SetActive(是出售页);
    }

    // ---------- 刷新列表 ----------

    public void 刷新显示()
    {
        切换栏位();

        foreach (var go in 图标实例列表)
        {
            if (go != null) Destroy(go);
        }
        图标实例列表.Clear();

        if (仓储链表管理器.实例 == null)
        {
            Debug.LogWarning("仓储链表管理器未初始化");
            return;
        }

        string 目标类型 = 当前种类 switch
        {
            显示种类.药材 => "药材",
            显示种类.金属 => "金属",
            显示种类.藏品 => "藏品",
            显示种类.出售 => "丹药",
            显示种类.杂物 => "杂物",
            _ => ""
        };

        var 所有条目 = 仓储链表管理器.实例.获取所有物品();

        foreach (var 条目 in 所有条目)
        {
            if (条目.类型 != 目标类型)
                continue;

            // 出售页 = 丹药页
            if (当前种类 == 显示种类.出售)
            {
                配方数据 配方 = 获取丹药配方(条目.名称);
                if (配方 == null)
                {
                    Debug.LogWarning($"找不到丹药配方：{条目.名称}");
                    continue;
                }

                GameObject 丹药GO = Instantiate(条目预制件, 内容父物体);
                丹药GO.SetActive(true);
                图标实例列表.Add(丹药GO);

                var 丹药UI = 丹药GO.GetComponent<UI物品图标>();
                if (丹药UI != null)
                    丹药UI.设置丹药数据(配方, 条目.数量, 条目.总价值);
                else
                {
                    Debug.LogError("预制件缺少 UI物品图标 组件！");
                    Destroy(丹药GO);
                }
                continue;
            }

            // 其它种类：要求已解锁
            if (!条目.是否解锁)
                continue;

            ScriptableObject 资产 = 获取物品资产(条目.名称);
            if (资产 == null)
            {
                Debug.LogWarning($"仓库中有未匹配的物品：{条目.名称}（{条目.类型}），请检查资产文件");
                continue;
            }

            GameObject 图标GO = Instantiate(条目预制件, 内容父物体);
            图标GO.SetActive(true);
            图标实例列表.Add(图标GO);

            UI物品图标 ui = 图标GO.GetComponent<UI物品图标>();
            if (ui != null)
                ui.设置数据(资产, 目标类型);
            else
            {
                Debug.LogError("预制件缺少 UI物品图标 组件！");
                Destroy(图标GO);
            }
        }
    }

    private 配方数据 获取丹药配方(string 丹药名)
    {
        foreach (var 配方 in 丹药列表)
        {
            if (配方 == null) continue;
            string 名 = string.IsNullOrEmpty(配方.丹药名称) ? 配方.配方名称 : 配方.丹药名称;
            if (名 == 丹药名)
                return 配方;
        }
        return null;
    }

    private ScriptableObject 获取物品资产(string 名称)
    {
        switch (当前种类)
        {
            case 显示种类.药材:
                foreach (var 药材 in 药材列表)
                    if (药材 != null && 药材.药材名称 == 名称) return 药材;
                break;
            case 显示种类.金属:
                foreach (var 金属 in 金属列表)
                    if (金属 != null && 金属.金属名称 == 名称) return 金属;
                break;
            case 显示种类.藏品:
                foreach (var 藏品 in 藏品列表)
                    if (藏品 != null && 藏品.藏品名称 == 名称) return 藏品;
                break;
            case 显示种类.出售:
                return 获取丹药配方(名称);
            case 显示种类.杂物:
                break;
        }
        return null;
    }

#if UNITY_EDITOR
    [ContextMenu("加载所有资产")]
    private void 加载所有资产()
    {
        药材列表 = 从文件夹加载<药材数据>(药材文件夹);
        金属列表 = 从文件夹加载<金属爻位数据>(金属文件夹);
        藏品列表 = 从文件夹加载<藏品数据>(藏品文件夹);
        丹药列表 = 从文件夹加载<配方数据>(丹药文件夹);
    }

    private T[] 从文件夹加载<T>(UnityEngine.Object 文件夹) where T : UnityEngine.Object
    {
        if (文件夹 == null) return new T[0];
        string 路径 = AssetDatabase.GetAssetPath(文件夹);
        if (string.IsNullOrEmpty(路径)) return new T[0];
        string[] guids = AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { 路径 });
        List<T> 结果 = new List<T>();
        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            T 资产 = AssetDatabase.LoadAssetAtPath<T>(assetPath);
            if (资产 != null) 结果.Add(资产);
        }
        return 结果.ToArray();
    }

    private void OnValidate()
    {
        if ((药材列表 == null || 药材列表.Length == 0) && 药材文件夹 != null)
            药材列表 = 从文件夹加载<药材数据>(药材文件夹);
        if ((金属列表 == null || 金属列表.Length == 0) && 金属文件夹 != null)
            金属列表 = 从文件夹加载<金属爻位数据>(金属文件夹);
        if ((藏品列表 == null || 藏品列表.Length == 0) && 藏品文件夹 != null)
            藏品列表 = 从文件夹加载<藏品数据>(藏品文件夹);
        if ((丹药列表 == null || 丹药列表.Length == 0) && 丹药文件夹 != null)
            丹药列表 = 从文件夹加载<配方数据>(丹药文件夹);
    }
#endif
}