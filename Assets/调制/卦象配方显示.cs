using UnityEngine;
using TMPro;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 卦象配方总表：每个卦象生成一个下拉列表。
/// - 标题显示卦象名（第0项占位）。
/// - 下拉项显示配方内容（金属+最终价格）。
/// - 无配方：不可点击。
/// - 刷新()：整个列表全部重新生成。
/// </summary>
public class 卦象配方总表 : MonoBehaviour
{
    public static 卦象配方总表 实例 { get; private set; }

    [Header("单个下拉预制体（TMP_Dropdown）")]
    public GameObject 下拉预制体;

    [Header("卦象配方表 CSV")]
    public TextAsset 卦象配方表;

    [Header("金属数据（算最终价格）")]
    public 金属爻位数据[] 金属数据列表;

    [Header("金属数据文件夹（自动加载）")]
    public Object 金属文件夹;

    private Dictionary<string, List<List<string>>> 配方总表 = new Dictionary<string, List<List<string>>>();
    private Dictionary<string, 金属爻位数据> 金属数据表 = new Dictionary<string, 金属爻位数据>();

    private class 下拉信息
    {
        public TMP_Dropdown 下拉;
        public bool 在设置中 = false;
    }
    private Dictionary<string, 下拉信息> 下拉表 = new Dictionary<string, 下拉信息>();

    void Awake()
    {
        实例 = this;
    }

    void Start()
    {
#if UNITY_EDITOR
        if (金属数据列表 == null || 金属数据列表.Length == 0)
            自动加载金属();
#endif
        构建金属表();
        读取配方表();
        生成所有下拉();
    }

    private void 构建金属表()
    {
        金属数据表.Clear();
        if (金属数据列表 == null) return;
        foreach (var m in 金属数据列表)
            if (m != null && !string.IsNullOrEmpty(m.金属名称))
                金属数据表[m.金属名称] = m;
    }

    private void 读取配方表()
    {
        配方总表.Clear();
        if (卦象配方表 == null) return;

        foreach (var line in 卦象配方表.text.Split('\n'))
        {
            string l = line.TrimEnd('\r').Trim();
            if (string.IsNullOrEmpty(l)) continue;
            string[] 列 = l.Split(',');
            if (列.Length < 2) continue;

            string 卦名 = 列[0].Trim();
            var 金属 = new List<string>();
            for (int i = 1; i < 列.Length; i++)
                if (!string.IsNullOrEmpty(列[i].Trim())) 金属.Add(列[i].Trim());

            if (string.IsNullOrEmpty(卦名)) continue;

            if (!配方总表.ContainsKey(卦名))
                配方总表[卦名] = new List<List<string>>();
            if (金属.Count > 0)
                配方总表[卦名].Add(金属);
        }
    }

    private void 生成所有下拉()
    {
        if (下拉预制体 == null)
        {
            Debug.LogError("未拖入下拉预制体！");
            return;
        }

        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);
        下拉表.Clear();

        var 所有卦 = GuaLibrary.GetAll();
        if (所有卦 == null || 所有卦.Count == 0) return;

        foreach (var 卦 in 所有卦)
        {
            if (卦 == null || string.IsNullOrEmpty(卦.Name)) continue;

            var 实例物体 = Instantiate(下拉预制体, transform);
            实例物体.name = 卦.Name;

            var 下拉 = 实例物体.GetComponent<TMP_Dropdown>();
            if (下拉 == null) 下拉 = 实例物体.GetComponentInChildren<TMP_Dropdown>();
            if (下拉 == null) { Destroy(实例物体); continue; }

            var 信息 = new 下拉信息 { 下拉 = 下拉 };
            下拉表[卦.Name] = 信息;

            string 卦名 = 卦.Name;
            下拉.onValueChanged.AddListener((v) => 拦截选择(卦名, v));

            填充单个下拉(卦名, 信息);
        }
    }

    private void 填充单个下拉(string 卦名, 下拉信息 信息)
    {
        var 下拉 = 信息.下拉;
        var 选项 = new List<TMP_Dropdown.OptionData>();

        选项.Add(new TMP_Dropdown.OptionData(卦名));

        bool 有配方 = 配方总表.TryGetValue(卦名, out var 配方列表) && 配方列表.Count > 0;

        if (有配方)
        {
            foreach (var 金属列表 in 配方列表)
            {
                string 内容 = string.Join("、", 金属列表);
                int 价格 = 计算价格(金属列表);
                选项.Add(new TMP_Dropdown.OptionData($"{内容}（{价格}）"));
            }
            下拉.interactable = true;
        }
        else
        {
            下拉.interactable = false;
        }

        信息.在设置中 = true;
        下拉.ClearOptions();
        下拉.AddOptions(选项);
        下拉.value = 0;
        下拉.RefreshShownValue();
        信息.在设置中 = false;
    }

    private void 拦截选择(string 卦名, int 值)
    {
        if (!下拉表.TryGetValue(卦名, out var 信息)) return;
        if (信息.在设置中) return;

        if (值 == 0)
        {
            信息.下拉.value = 0;
        }
        // 值 != 0：选中某个配方，可在此处理选中逻辑
    }

    /// <summary>
    /// 添加新配方后调用：整个列表全部重新生成。
    /// </summary>
    public void 刷新()
    {
        读取配方表();
        生成所有下拉();
    }

    private int 计算价格(List<string> 金属列表)
    {
        float 总 = 0f;
        var 调整器 = 月令日辰价格调整器.实例;
        foreach (var 名 in 金属列表)
        {
            if (!金属数据表.TryGetValue(名, out var 金属)) continue;
            总 += 调整器 != null ? 调整器.获取最终价格(金属.五行属性, 金属.基础价格) : 金属.基础价格;
        }
        return Mathf.RoundToInt(总);
    }

    /// <summary>
    /// 只重新生成某一个卦象的下拉（炼制完成时调用）。
    /// </summary>
    public void 刷新单个卦象(string 卦象名)
    {
        读取配方表();   // 先重读 CSV

        if (!下拉表.TryGetValue(卦象名, out var 信息)) return;

        填充单个下拉(卦象名, 信息);
    }

#if UNITY_EDITOR
    private void 自动加载金属()
    {
        if (金属文件夹 == null) return;
        string 路径 = AssetDatabase.GetAssetPath(金属文件夹);
        if (string.IsNullOrEmpty(路径)) return;
        string[] guids = AssetDatabase.FindAssets("t:金属爻位数据", new[] { 路径 });
        var 列表 = new List<金属爻位数据>();
        foreach (string guid in guids)
        {
            var 数据 = AssetDatabase.LoadAssetAtPath<金属爻位数据>(AssetDatabase.GUIDToAssetPath(guid));
            if (数据 != null) 列表.Add(数据);
        }
        金属数据列表 = 列表.ToArray();
    }
#endif
}