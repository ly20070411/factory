/*
 * 需求：全局公共数据容器，存储所有已解锁配方列表及最新解锁的配方。
 */

using System.Collections.Generic;

/// <summary>
/// 公共数据：全局静态容器，存储已解锁配方列表及最新解锁的配方
/// </summary>
public static class 公共数据
{
    /// <summary>
    /// 所有已解锁的配方列表
    /// </summary>
    public static List<配方数据> 已解锁配方列表 = new List<配方数据>();

    /// <summary>
    /// 当前寻访解锁的配方（最后一次解锁的配方）
    /// </summary>
    public static 配方数据 当前已解锁配方 = null;

    /// <summary>
    /// 添加配方到已解锁列表（如果尚未添加）
    /// </summary>
    public static void 添加已解锁配方(配方数据 配方)
    {
        if (配方 == null) return;
        if (!已解锁配方列表.Contains(配方))
            已解锁配方列表.Add(配方);
        当前已解锁配方 = 配方;
    }

    /// <summary>
    /// 检查指定配方是否已解锁
    /// </summary>
    public static bool 是否已解锁(配方数据 配方)
    {
        return 配方 != null && 已解锁配方列表.Contains(配方);
    }

    /// <summary>
    /// 重置所有解锁数据（用于新游戏）
    /// </summary>
    public static void 重置解锁数据()
    {
        已解锁配方列表.Clear();
        当前已解锁配方 = null;
    }
}