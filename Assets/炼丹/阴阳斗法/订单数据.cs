using System.Collections.Generic;
using UnityEngine;

/// <summary>订单数据：需要哪些丹药、奖励、出现天数（0 = 随机）。</summary>
[CreateAssetMenu(fileName = "订单_", menuName = "炼丹/订单数据")]
public class 订单数据 : ScriptableObject
{
    public string 订单名称 = "新订单";

    [Header("所需丹药（可为多个）")]
    public List<丹药需求> 所需丹药 = new List<丹药需求>();

    [Header("奖励")]
    public int 奖励 = 60;

    [Header("出现天数（0 = 随机出现；1~4 = 指定天）")]
    public int 出现天数 = 0;

    [System.Serializable]
    public class 丹药需求
    {
        public 丹药数据 丹药;
        public int 数量 = 1;
    }

    public string 丹药文本()
    {
        string 文本 = "";
        for (int i = 0; i < 所需丹药.Count; i++)
        {
            var 条 = 所需丹药[i];
            if (条 == null || 条.丹药 == null || 条.数量 <= 0) continue;
            if (文本.Length > 0) 文本 += "、";
            文本 += 条.丹药.丹药名称 + "×" + 条.数量;
        }
        return 文本;
    }
}
