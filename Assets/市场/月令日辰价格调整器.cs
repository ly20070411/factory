using UnityEngine;
using System;
using Lunar;

public class 月令日辰价格调整器 : MonoBehaviour
{
    public static 月令日辰价格调整器 实例 { get; private set; }

    [Header("调整百分比（五种状态）")]
    public float 旺调整 = 0.2f;
    public float 相调整 = 0.1f;
    public float 休调整 = 0f;
    public float 囚调整 = -0.1f;
    public float 死调整 = -0.2f;

    private 五行类型 月令五行;
    private 五行类型 日辰五行;
    private bool 已计算 = false;

    void Awake()
    {
        if (实例 != null && 实例 != this)
        {
            Destroy(gameObject);
            return;
        }
        实例 = this;
        计算月令日辰五行();
    }

    private void 计算月令日辰五行()
    {
        DateTime 公历 = DateTime.Now;
        Solar solar = new Solar(公历.Year, 公历.Month, 公历.Day);
        var lunar = solar.Lunar;

        string 月柱 = lunar.MonthInGanZhi;
        string 日柱 = lunar.DayInGanZhi;
        if (string.IsNullOrEmpty(月柱) || 月柱.Length < 2 || string.IsNullOrEmpty(日柱) || 日柱.Length < 2)
        {
            Debug.LogError("无法获取月柱或日柱干支");
            return;
        }

        地支 月令地支 = 字符转地支(月柱[1]);
        地支 日辰地支 = 字符转地支(日柱[1]);
        if (月令地支 == 地支.无效 || 日辰地支 == 地支.无效)
        {
            Debug.LogError("地支转换失败");
            return;
        }

        月令五行 = 地支五行映射(月令地支);
        日辰五行 = 地支五行映射(日辰地支);
        已计算 = true;
    }

    public float 获取最终价格(五行类型 物品五行, int 基础价格)
    {
        if (!已计算) 计算月令日辰五行();
        float 月令调整 = 获取调整百分比(物品五行, 月令五行);
        float 日辰调整 = 获取调整百分比(物品五行, 日辰五行);
        float 总调整 = 月令调整 + 日辰调整;
        return 基础价格 * (1 + 总调整);
    }

    private float 获取调整百分比(五行类型 物品五行, 五行类型 月令日辰五行)
    {
        if (物品五行 == 月令日辰五行) return 旺调整;
        if (五行生(月令日辰五行) == 物品五行) return 相调整;
        if (五行生(物品五行) == 月令日辰五行) return 休调整;
        if (五行克(物品五行) == 月令日辰五行) return 囚调整;
        if (五行克(月令日辰五行) == 物品五行) return 死调整;
        return 0f;
    }

    private enum 地支 { 子, 丑, 寅, 卯, 辰, 巳, 午, 未, 申, 酉, 戌, 亥, 无效 }
    private 地支 字符转地支(char c)
    {
        switch (c)
        {
            case '子': return 地支.子;
            case '丑': return 地支.丑;
            case '寅': return 地支.寅;
            case '卯': return 地支.卯;
            case '辰': return 地支.辰;
            case '巳': return 地支.巳;
            case '午': return 地支.午;
            case '未': return 地支.未;
            case '申': return 地支.申;
            case '酉': return 地支.酉;
            case '戌': return 地支.戌;
            case '亥': return 地支.亥;
            default: return 地支.无效;
        }
    }

    private 五行类型 地支五行映射(地支 支)
    {
        switch (支)
        {
            case 地支.寅: case 地支.卯: return 五行类型.木;
            case 地支.巳: case 地支.午: return 五行类型.火;
            case 地支.申: case 地支.酉: return 五行类型.金;
            case 地支.亥: case 地支.子: return 五行类型.水;
            case 地支.丑: case 地支.辰: case 地支.未: case 地支.戌: return 五行类型.土;
            default: return 五行类型.木;
        }
    }

    private 五行类型 五行生(五行类型 源)
    {
        switch (源)
        {
            case 五行类型.木: return 五行类型.火;
            case 五行类型.火: return 五行类型.土;
            case 五行类型.土: return 五行类型.金;
            case 五行类型.金: return 五行类型.水;
            case 五行类型.水: return 五行类型.木;
            default: return 五行类型.木;
        }
    }

    private 五行类型 五行克(五行类型 源)
    {
        switch (源)
        {
            case 五行类型.木: return 五行类型.土;
            case 五行类型.火: return 五行类型.金;
            case 五行类型.土: return 五行类型.水;
            case 五行类型.金: return 五行类型.木;
            case 五行类型.水: return 五行类型.火;
            default: return 五行类型.木;
        }
    }
}