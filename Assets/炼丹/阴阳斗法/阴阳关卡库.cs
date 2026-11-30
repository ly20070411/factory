using UnityEngine;

/// <summary>四张丹图的静态配置（订单与炼丹场景共用，避免数据漂移）。</summary>
public static class 阴阳关卡库
{
    public static readonly string[] 名称 = { "初爻", "两仪", "三才", "归元" };
    public static readonly string[] 丹药 = { "丹药一", "丹药二", "丹药三", "丹药四" };

    public static readonly int[][] 目标 =
    {
        new[] { 2, 1, 2, 1, 2, 1, 2, 1, 2 },
        new[] { 1, 1, 1, 2, 2, 2, 1, 1, 1 },
        new[] { 2, 1, 2, 2, 1, 2, 2, 1, 2 },
        new[] { 2, 2, 2, 2, 2, 1, 2, 2, 2 }
    };

    public static int 数量 { get { return 目标.Length; } }

    public static int[] 初始(int 关)
    {
        return new int[9];
    }

    public static string 名(int 关)
    {
        if (关 < 0 || 关 >= 名称.Length) return "未知";
        return 名称[关];
    }

    public static string 丹(int 关)
    {
        if (关 < 0 || 关 >= 丹药.Length) return "丹药一";
        return 丹药[关];
    }
}
