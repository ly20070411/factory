using System.Collections;
using UnityEngine;
using TMPro;          // TMP_Text
using Lunar;          // 农历库
using System;          // DateTime

public class 轮值卦象显示 : MonoBehaviour
{
    private TMP_Text tmpText;          // 要显示的文本组件
    private GuaData currentGua;        // 当前卦象

    void Start()
    {
        tmpText = GetComponent<TMP_Text>();
        // 立即显示一次
        UpdateGuaAndDisplay();
        // 开启协程，每60秒刷新一次
        StartCoroutine(RefreshEvery60Seconds());
    }

    IEnumerator RefreshEvery60Seconds()
    {
        while (true)
        {
            yield return new WaitForSeconds(60f);
            UpdateGuaAndDisplay();
        }
    }

    void UpdateGuaAndDisplay()
    {
        // ---- 复制自 显示农历时间_用Lunar库 的计算逻辑 ----
        DateTime 公历时间 = DateTime.Now;
        Solar solar = new Solar(公历时间.Year, 公历时间.Month, 公历时间.Day);
        var lunar = solar.Lunar;

        int 当前日期 = lunar.Day;   // 农历日数字（1~30）
        int a;
        if (公历时间.Hour >= 12 && 公历时间.Hour <= 22)
            a = 0;
        else if (公历时间.Hour == 23)
            a = -1;
        else
            a = 1;

        int x = 当前日期 * 2 - a + 2;
        if (x > 28) x += 2;
        if (x > 64) x = 3;

        // 获取卦象
        currentGua = GuaLibrary.GetByIndex(x);
        // 更新显示
        if (tmpText != null && currentGua != null)
        {
            tmpText.text = currentGua.Name;   // 只显示卦名，如需更多信息可拼接
        }
        else if (tmpText != null)
        {
            tmpText.text = "无卦";
        }
    }
}