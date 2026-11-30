using UnityEngine;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// 挂在 TMP_Dropdown 预制体上，只负责接收数据并填入下拉列表。
/// 由外部脚本（如 卦象配方数据源）调用 填入选项()。
/// </summary>
public class 下拉填充器 : MonoBehaviour
{
    private TMP_Dropdown _下拉;

    // 记录哪些索引是禁用的（暂无配方）
    private HashSet<int> 禁选索引集 = new HashSet<int>();
    private int 上次有效值 = 0;

    void Awake()
    {
        _下拉 = GetComponent<TMP_Dropdown>();
        if (_下拉 == null)
        {
            Debug.LogError("下拉填充器需要挂在 TMP_Dropdown 组件上！");
            return;
        }

        _下拉.onValueChanged.AddListener(拦截选择);
    }

    void OnDestroy()
    {
        if (_下拉 != null)
            _下拉.onValueChanged.RemoveListener(拦截选择);
    }

    /// <summary>
    /// 接收外部数据并填入下拉列表。
    /// 每条数据：显示文本 + 是否可选（false=暂无配方，禁选）。
    /// </summary>
    public void 填入选项(List<(string 显示文本, bool 可选)> 数据)
    {
        if (_下拉 == null) return;

        禁选索引集.Clear();
        var 选项 = new List<TMP_Dropdown.OptionData>();

        for (int i = 0; i < 数据.Count; i++)
        {
            选项.Add(new TMP_Dropdown.OptionData(数据[i].显示文本));
            if (!数据[i].可选)
                禁选索引集.Add(i);
        }

        _下拉.ClearOptions();
        _下拉.AddOptions(选项);

        上次有效值 = 找第一个有效索引();
        _下拉.value = 上次有效值;
        _下拉.RefreshShownValue();
    }

    private void 拦截选择(int 新值)
    {
        if (禁选索引集.Contains(新值))
        {
            _下拉.value = 上次有效值;
            return;
        }
        上次有效值 = 新值;
    }

    private int 找第一个有效索引()
    {
        for (int i = 0; i < _下拉.options.Count; i++)
            if (!禁选索引集.Contains(i)) return i;
        return 0;
    }
}