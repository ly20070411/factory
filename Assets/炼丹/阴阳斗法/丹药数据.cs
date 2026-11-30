using System.Collections.Generic;
using UnityEngine;

/// <summary>丹药数据：成丹目标图形、所需药材、图标与名称。</summary>
[CreateAssetMenu(fileName = "丹药_", menuName = "炼丹/丹药数据")]
public class 丹药数据 : ScriptableObject
{
    [Header("基本信息")]
    public string 丹药名称 = "新丹药";
    public Sprite 图标;

    [Header("目标丹图（0=空，1=阴，2=阳，左上→右下）")]
    public int[] 目标九宫 = new int[9];

    [Header("所需药材")]
    public List<药材需求> 所需药材 = new List<药材需求>();

    [System.Serializable]
    public class 药材需求
    {
        public 药材数据 药材;
        public int 数量 = 1;
    }

    public string 药材文本()
    {
        string 文本 = "";
        for (int i = 0; i < 所需药材.Count; i++)
        {
            var 条 = 所需药材[i];
            if (条 == null || 条.药材 == null || 条.数量 <= 0) continue;
            if (文本.Length > 0) 文本 += "、";
            文本 += 条.药材.药材名称 + "×" + 条.数量;
        }
        return 文本;
    }

    void OnValidate()
    {
        if (目标九宫 == null || 目标九宫.Length != 9)
        {
            int[] 新 = new int[9];
            if (目标九宫 != null)
                for (int i = 0; i < 9 && i < 目标九宫.Length; i++) 新[i] = 目标九宫[i];
            目标九宫 = 新;
        }
        for (int i = 0; i < 9; i++) 目标九宫[i] = Mathf.Clamp(目标九宫[i], 0, 2);
    }
}
