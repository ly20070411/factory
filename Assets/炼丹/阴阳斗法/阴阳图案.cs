using UnityEngine;

/// <summary>一味药材的九宫图案：每个格子各带阴/阳属性。</summary>
[System.Serializable]
public class 阴阳药材图案
{
    public string 名称 = "药材";

    [Tooltip("九宫属性：0 = 空，1 = 阴，2 = 阳。顺序为左上、上中、右上、中左、中、中右、左下、下中、右下。")]
    public int[] 九宫 = new int[9];

    public 阴阳药材图案()
    {
    }

    public 阴阳药材图案(string 名, int[] 值)
    {
        名称 = 名;
        九宫 = 值;
    }

    public 阴阳属性 取(int 序)
    {
        if (九宫 == null || 序 < 0 || 序 >= 九宫.Length) return 阴阳属性.空;
        return 阴阳工具.由整数(九宫[序]);
    }

    public void 规整()
    {
        if (九宫 == null || 九宫.Length != 9)
        {
            int[] 新 = new int[9];
            if (九宫 != null)
            {
                for (int i = 0; i < 9 && i < 九宫.Length; i++) 新[i] = 九宫[i];
            }
            九宫 = 新;
        }
        for (int i = 0; i < 9; i++) 九宫[i] = Mathf.Clamp(九宫[i], 0, 2);
    }
}

/// <summary>一关的阴阳丹图：开局盘面与目标盘面。</summary>
[System.Serializable]
public class 阴阳关卡数据
{
    public string 名称 = "第一关";

    [Tooltip("开局九宫：0 = 空，1 = 阴，2 = 阳。")]
    public int[] 初始九宫 = new int[9];

    [Tooltip("目标九宫：0 = 空，1 = 阴，2 = 阳。")]
    public int[] 目标九宫 = new int[9];

    [Tooltip("成丹后产出的丹药名（占位：丹药一…四）")]
    public string 产出丹药 = "丹药一";

    [Tooltip("每颗丹药的价值（占位 0，之后填写）")]
    public int 产出价值 = 0;

    public 阴阳属性 初始(int 序)
    {
        if (初始九宫 == null || 序 < 0 || 序 >= 初始九宫.Length) return 阴阳属性.空;
        return 阴阳工具.由整数(初始九宫[序]);
    }

    public 阴阳属性 目标(int 序)
    {
        if (目标九宫 == null || 序 < 0 || 序 >= 目标九宫.Length) return 阴阳属性.空;
        return 阴阳工具.由整数(目标九宫[序]);
    }
}
