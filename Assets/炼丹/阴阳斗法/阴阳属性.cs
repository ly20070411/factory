using UnityEngine;

/// <summary>三态：空格（尚未赋属性）、阴、阳。</summary>
public enum 阴阳属性
{
    空 = 0,
    阴 = 1,
    阳 = 2
}

/// <summary>阴阳属性的运算与配色工具。</summary>
public static class 阴阳工具
{
    /// <summary>阴变阳、阳变阴；空保持空。</summary>
    public static 阴阳属性 反转(阴阳属性 值)
    {
        if (值 == 阴阳属性.阴) return 阴阳属性.阳;
        if (值 == 阴阳属性.阳) return 阴阳属性.阴;
        return 阴阳属性.空;
    }

    public static 阴阳属性 由整数(int 值)
    {
        if (值 == 1) return 阴阳属性.阴;
        if (值 == 2) return 阴阳属性.阳;
        return 阴阳属性.空;
    }

    public static string 名称(阴阳属性 值)
    {
        if (值 == 阴阳属性.阴) return "阴";
        if (值 == 阴阳属性.阳) return "阳";
        return "空";
    }

    /// <summary>主色：空为墨灰，阴为靛青，阳为赤金。</summary>
    public static Color 主色(阴阳属性 值)
    {
        if (值 == 阴阳属性.阴) return new Color(0.24f, 0.35f, 0.62f, 1f);
        if (值 == 阴阳属性.阳) return new Color(0.94f, 0.73f, 0.31f, 1f);
        return new Color(0.26f, 0.27f, 0.32f, 1f);
    }

    /// <summary>写在主色上的字色。</summary>
    public static Color 字色(阴阳属性 值)
    {
        if (值 == 阴阳属性.阳) return new Color(0.16f, 0.11f, 0.03f, 1f);
        if (值 == 阴阳属性.阴) return new Color(0.92f, 0.95f, 1f, 1f);
        return new Color(0.58f, 0.61f, 0.68f, 1f);
    }

    public static Color 带透明(阴阳属性 值, float 透明)
    {
        Color 色 = 主色(值);
        色.a = 透明;
        return 色;
    }
}
