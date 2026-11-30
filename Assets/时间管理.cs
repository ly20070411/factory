using UnityEngine;
using UnityEngine.UI;    // 如需UI显示
using System;            // DateTime
using Lunar;             // lunar-csharp 核心库

public class 显示农历时间_用Lunar库 : MonoBehaviour
{
    [Header("UI 显示（可选）")]
    public Text 公历文本;
    public Text 农历文本;
    public static GuaData 轮值卦;
    void Start()
    {
        // 1. 获取当前公历时间
        DateTime 公历时间 = DateTime.Now;

        // 2. 转换为农历日期（使用 Solar 和 Lunar 类）
        Solar solar = new Solar(公历时间.Year, 公历时间.Month, 公历时间.Day);
        var lunar = solar.Lunar;  // 获取对应的农历日期对象

        // ---------- 公历显示 ----------
        string 公历字符串 = 公历时间.ToString("yyyy年MM月dd日 HH:mm:ss");
        Debug.Log($"公历时间：{公历字符串}");

        // ---------- 农历显示 ----------
        // 方法一：直接输出完整农历信息（最简单）
        string 农历完整信息 = lunar.FullString;
        Debug.Log($"农历完整信息：{农历完整信息}");

        // 方法二：单独获取各个字段（自定义格式）
        string 农历年 = lunar.YearInChinese;     // 如 "一九八六" 或 "丙午"
        string 农历月 = lunar.MonthInChinese;    // 如 "正月" 或 "六月"
        string 农历日 = lunar.DayInChinese;      // 如 "初一" 或 "十八"
        string 干支年 = lunar.YearInGanZhi;      // 如 "丙午"
        string 生肖 = lunar.YearShengXiao;       // 如 "马"

        // 组装农历显示字符串
        string 农历字符串 = $"{干支年}({生肖})年 {农历月}{农历日}";
        Debug.Log($"农历时间：{农历字符串}");

        // ---------- 更新 UI ----------
        if (公历文本 != null) 公历文本.text = 公历字符串;
        if (农历文本 != null) 农历文本.text = 农历字符串;

        //获取轮值卦象
        // ---------- 新增：定义 int 变量 “当前日期”，赋予农历日的数值 ----------
        int 当前日期 = lunar.Day;   // 农历日数字（1~30）
        Debug.Log($"农历日数字：{当前日期}");
        //int 当前时辰 = 公历时间.Hour;
        int a;
        if(公历时间.Hour >= 12 && 公历时间.Hour <= 22)
        {
            a = 0;
        }
        else if(公历时间.Hour == 23)
        {
            a = -1;
        }
        else
        {
            a = 1;
        }

        int x;
        x = 当前日期 * 2 - a + 2;
        if(x > 28)x += 2;
        if (x > 64) x = 3;

        轮值卦 = GuaLibrary.GetByIndex(x);
        Debug.Log(轮值卦);
    }
}