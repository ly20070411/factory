using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;
using Lunar;

/// <summary>
/// 奇门遁甲排盘 UI 输入控制器
/// 使用 Lunar 库获取年干、月干、日柱，并动态向前搜索最近节气（不依赖硬编码日期）
/// 用户手动选择时干时支，调用 QimenDunjia 排盘
/// </summary>
public class QimenInputController : MonoBehaviour
{
    [Header("用户输入（必填）")]
    public TMP_Dropdown shiGanDropdown;   // 时干下拉列表
    public TMP_Dropdown shiZhiDropdown;   // 时支下拉列表

    [Header("自动显示（只读）")]
    public TMP_InputField yearGanDisplay;   // 年干
    public TMP_InputField monthGanDisplay;  // 月干
    public TMP_InputField dayGanDisplay;    // 日干（日柱干支）
    public TMP_InputField jieQiDisplay;     // 当前节气
    public TMP_InputField xunShouDisplay;   // 旬首（显示用）

    [Header("结果")]
    public TextMeshProUGUI resultText;

    [Header("状态提示（可选）")]
    public TextMeshProUGUI statusText;

    // ----- 排盘数据中枢 -----
    private QimenDunjia.QimenFullPanResult _currentPan;
    public QimenDunjia.QimenFullPanResult CurrentPan
    {
        get => _currentPan;
        private set
        {
            _currentPan = value;
            OnPanUpdated?.Invoke();
        }
    }
    public static event Action OnPanUpdated;

    private bool hasInitialized = false;
    private bool isSettingOptions = false;

    // 基础数据
    private static readonly List<string> TianGanList = new List<string> { "甲", "乙", "丙", "丁", "戊", "己", "庚", "辛", "壬", "癸" };
    private static readonly List<string> YangZhiList = new List<string> { "子", "寅", "辰", "午", "申", "戌" };
    private static readonly List<string> YinZhiList = new List<string> { "丑", "卯", "巳", "未", "酉", "亥" };
    private static readonly HashSet<string> YangGanSet = new HashSet<string> { "甲", "丙", "戊", "庚", "壬" };

    private void Start() => Initialize();
    private void OnEnable()
    {
        RefreshAutoFields(DateTime.Now);
        if (!hasInitialized) Initialize();
    }

    private void Initialize()
    {
        if (hasInitialized) return;

        if (shiGanDropdown != null)
        {
            shiGanDropdown.ClearOptions();
            shiGanDropdown.AddOptions(TianGanList);
            shiGanDropdown.onValueChanged.AddListener(OnShiGanChanged);
        }
        if (shiZhiDropdown != null)
        {
            shiZhiDropdown.ClearOptions();
            shiZhiDropdown.onValueChanged.AddListener(OnShiZhiChanged);
        }

        RefreshAutoFields(DateTime.Now);
        AutoFillShiGanZhi();
        UpdateShiZhiOptions();
        UpdateStatus();
        hasInitialized = true;

        if (shiGanDropdown != null && shiZhiDropdown != null)
        {
            string gan = GetSelectedText(shiGanDropdown);
            string zhi = GetSelectedText(shiZhiDropdown);
            if (!string.IsNullOrEmpty(gan) && !string.IsNullOrEmpty(zhi))
                PerformAutoDisplay();
        }
    }

    private void OnShiGanChanged(int idx)
    {
        if (isSettingOptions) return;
        UpdateShiZhiOptions();
        UpdateStatus();
        if (hasInitialized) PerformAutoDisplay();
    }

    private void OnShiZhiChanged(int idx)
    {
        if (isSettingOptions) return;
        UpdateStatus();
        if (hasInitialized) PerformAutoDisplay();
    }

    private void UpdateShiZhiOptions()
    {
        if (shiZhiDropdown == null) return;
        string currentGan = GetSelectedText(shiGanDropdown);
        if (string.IsNullOrEmpty(currentGan))
        {
            shiZhiDropdown.ClearOptions();
            return;
        }
        bool isYang = YangGanSet.Contains(currentGan);
        List<string> targetList = isYang ? YangZhiList : YinZhiList;

        isSettingOptions = true;
        shiZhiDropdown.ClearOptions();
        shiZhiDropdown.AddOptions(targetList);
        string currentZhi = GetSelectedText(shiZhiDropdown);
        if (!targetList.Contains(currentZhi)) shiZhiDropdown.value = 0;
        isSettingOptions = false;
    }

    private void AutoFillShiGanZhi()
    {
        try
        {
            var solar = new Solar(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
            var lunar = solar.Lunar;
            string timeGanZhi = lunar.TimeInGanZhi;
            if (!string.IsNullOrEmpty(timeGanZhi) && timeGanZhi.Length >= 2)
            {
                string gan = timeGanZhi[0].ToString();
                string zhi = timeGanZhi[1].ToString();
                if (shiGanDropdown != null && shiGanDropdown.value == 0)
                    SetDropdownValue(shiGanDropdown, gan);
                if (shiZhiDropdown != null && shiZhiDropdown.value == 0)
                    SetDropdownValue(shiZhiDropdown, zhi);
            }
        }
        catch (Exception ex) { Debug.LogWarning($"自动填充时柱失败：{ex.Message}"); }
    }

    private string GetSelectedText(TMP_Dropdown dropdown)
    {
        if (dropdown == null || dropdown.options.Count == 0) return "";
        int idx = dropdown.value;
        return (idx >= 0 && idx < dropdown.options.Count) ? dropdown.options[idx].text : "";
    }

    private void SetDropdownValue(TMP_Dropdown dropdown, string text)
    {
        if (dropdown == null) return;
        for (int i = 0; i < dropdown.options.Count; i++)
        {
            if (dropdown.options[i].text == text) { dropdown.value = i; return; }
        }
        dropdown.value = 0;
    }

    private void UpdateStatus()
    {
        string gan = GetSelectedText(shiGanDropdown);
        string zhi = GetSelectedText(shiZhiDropdown);
        string msg = string.IsNullOrEmpty(gan) || string.IsNullOrEmpty(zhi) ? "请选择时干时支" : $"当前时柱：{gan}{zhi}";
        if (statusText != null) statusText.text = msg;
        else Debug.Log($"【奇门排盘】{msg}");
    }

    /// <summary>
    /// 动态搜索最近的节气（从当前日期向前查找，最多30天）
    /// 返回节气名称，若未找到返回空字符串
    /// </summary>
    private string GetCurrentJieQiFromLunar(DateTime dt)
    {
        for (int i = 0; i <= 30; i++) // 最多往前30天
        {
            DateTime checkDate = dt.AddDays(-i);
            var solar = new Solar(checkDate.Year, checkDate.Month, checkDate.Day);
            var lunar = solar.Lunar;
            if (!string.IsNullOrEmpty(lunar.JieQi))
                return lunar.JieQi;
        }
        return ""; // 如果未找到，返回空（理论上不可能）
    }

    /// <summary>
    /// 核心：获取当前四柱、节气，调用排盘
    /// </summary>
    private void PerformAutoDisplay()
    {
        string shiGan = GetSelectedText(shiGanDropdown);
        string shiZhi = GetSelectedText(shiZhiDropdown);
        if (string.IsNullOrEmpty(shiGan) || string.IsNullOrEmpty(shiZhi))
        {
            if (resultText != null) resultText.text = "";
            if (statusText != null) statusText.text = "请选择时干时支";
            return;
        }

        DateTime dt = DateTime.Now;
        RefreshAutoFields(dt);

        // 校验
        var validGan = new HashSet<string> { "甲", "乙", "丙", "丁", "戊", "己", "庚", "辛", "壬", "癸" };
        var validZhi = new HashSet<string> { "子", "丑", "寅", "卯", "辰", "巳", "午", "未", "申", "酉", "戌", "亥" };
        if (!validGan.Contains(shiGan) || !validZhi.Contains(shiZhi))
        {
            if (resultText != null) resultText.text = "⚠️ 请选择正确的天干地支！";
            if (statusText != null) statusText.text = "输入有误，请重新选择";
            return;
        }

        // ---- 1. 从 Lunar 获取年干、月干、日柱，并动态搜索节气 ----
        string yearGan, monthGan, dayGanZhi, jieQi;
        try
        {
            var solar = new Solar(dt.Year, dt.Month, dt.Day);
            var lunar = solar.Lunar;
            yearGan = lunar.YearInGanZhi.Length > 0 ? lunar.YearInGanZhi[0].ToString() : "";
            monthGan = lunar.MonthInGanZhi.Length > 0 ? lunar.MonthInGanZhi[0].ToString() : "";
            dayGanZhi = lunar.DayInGanZhi;
            jieQi = GetCurrentJieQiFromLunar(dt); // 动态搜索
        }
        catch (Exception ex)
        {
            if (resultText != null) resultText.text = $"❌ 获取四柱/节气失败：{ex.Message}";
            if (statusText != null) statusText.text = "获取数据失败";
            return;
        }

        // ---- 2. 调试输出 ----
        Debug.Log($"【奇门排盘调试】日期: {dt:yyyy年MM月dd日 HH:mm:ss} | 节气: {jieQi} | 年干: {yearGan} | 月干: {monthGan} | 日柱: {dayGanZhi} | 时柱: {shiGan}{shiZhi}");

        // ---- 3. 获取定局（用于显示，排盘内部也会调用） ----
        var dingJu = QimenDunjia.GetDingJu(jieQi, dayGanZhi);
        if (dingJu == null)
        {
            if (resultText != null) resultText.text = "❌ 定局失败，请检查节气或日柱";
            if (statusText != null) statusText.text = "定局失败";
            return;
        }
        if (jieQiDisplay != null) jieQiDisplay.text = dingJu.JieQi;

        // ---- 4. 计算旬首（仅用于显示） ----
        string xunShou = CalculateXunShou(shiGan, shiZhi);
        if (xunShouDisplay != null) xunShouDisplay.text = xunShou ?? "未知";

        // ---- 5. 调用排盘 ----
        try
        {
            var pan = QimenDunjia.PaiPan(jieQi, dayGanZhi, shiGan, shiZhi);
            if (pan == null)
            {
                if (resultText != null) resultText.text = "❌ 排盘返回空结果";
                if (statusText != null) statusText.text = "排盘失败";
                return;
            }
            if (resultText != null) resultText.text = pan.ToString();
            CurrentPan = pan;
            RefreshAllDisplays();
            if (statusText != null) statusText.text = $"排盘完成：{shiGan}{shiZhi}";
            else Debug.Log($"【奇门排盘】排盘完成：{shiGan}{shiZhi}");
        }
        catch (Exception ex)
        {
            if (resultText != null) resultText.text = $"❌ 排盘出错：{ex.Message}";
            if (statusText != null) statusText.text = "排盘出错，请检查日志";
        }
    }

    private void RefreshAllDisplays()
    {
        var displays = FindObjectsOfType<QimenDisplayController>();
        foreach (var d in displays) d.Refresh();
    }

    private void RefreshAutoFields(DateTime dt)
    {
        try
        {
            var solar = new Solar(dt.Year, dt.Month, dt.Day);
            var lunar = solar.Lunar;
            if (yearGanDisplay != null)
                yearGanDisplay.text = lunar.YearInGanZhi.Length > 0 ? lunar.YearInGanZhi[0].ToString() : "";
            if (monthGanDisplay != null)
                monthGanDisplay.text = lunar.MonthInGanZhi.Length > 0 ? lunar.MonthInGanZhi[0].ToString() : "";
            if (dayGanDisplay != null)
                dayGanDisplay.text = lunar.DayInGanZhi;

            if (jieQiDisplay != null)
                jieQiDisplay.text = GetCurrentJieQiFromLunar(dt);
        }
        catch (Exception ex) { Debug.LogWarning($"自动填充四柱失败：{ex.Message}"); }
    }

    private string CalculateXunShou(string shiGan, string shiZhi)
    {
        var ganIndex = new Dictionary<string, int>
        {
            {"甲",1},{"乙",2},{"丙",3},{"丁",4},{"戊",5},
            {"己",6},{"庚",7},{"辛",8},{"壬",9},{"癸",10}
        };
        var zhiIndex = new Dictionary<string, int>
        {
            {"子",1},{"丑",2},{"寅",3},{"卯",4},{"辰",5},{"巳",6},
            {"午",7},{"未",8},{"申",9},{"酉",10},{"戌",11},{"亥",12}
        };
        if (!ganIndex.ContainsKey(shiGan) || !zhiIndex.ContainsKey(shiZhi)) return null;
        int diff = (zhiIndex[shiZhi] - ganIndex[shiGan] + 12) % 12;
        var diffToXun = new Dictionary<int, string>
        {
            {0,"甲子"},{2,"甲寅"},{4,"甲辰"},
            {6,"甲午"},{8,"甲申"},{10,"甲戌"}
        };
        return diffToXun.TryGetValue(diff, out string xun) ? xun : null;
    }
}