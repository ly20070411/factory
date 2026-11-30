using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 仓储链表管理器：保留旧接口，实际数据统一交给 游戏存档（运行时 JSON 存档，打包后可用）。
/// 类型只保留：药材 / 丹药 / 资源（钱）。
/// </summary>
public class 仓储链表管理器 : MonoBehaviour
{
    [Header("兼容旧字段（可留空，不再作为数据源）")]
    public TextAsset 数据文件;
    public bool 自动保存 = true;
    public int 填满目标数量 = 999;
    public UnityEngine.Object[] 运行时补齐文件夹;
    public bool 同步时保存 = true;
    public bool 启动时自动初始化 = false;
    public UnityEngine.Object[] 默认初始化文件夹;

    [Serializable]
    public class 物品条目
    {
        public string 名称;
        public string 类型;
        public int 数量;
        public bool 是否解锁;
        public long 总价值;

        public 物品条目(string 名称, string 类型, int 数量, bool 是否解锁 = false, long 总价值 = 0)
        {
            this.名称 = 名称;
            this.类型 = 类型;
            this.数量 = 数量;
            this.是否解锁 = 是否解锁;
            this.总价值 = 总价值;
        }

        public string 到CSV行()
        {
            if (类型 == "丹药")
                return $"{名称},{类型},{数量},{(是否解锁 ? 1 : 0)},{总价值}";
            return $"{名称},{类型},{数量},{(是否解锁 ? 1 : 0)}";
        }
    }

    public static 仓储链表管理器 实例 { get; private set; }

    /// <summary>库存变化事件（供 UI 刷新）。</summary>
    public event Action 库存变化;

    void Awake()
    {
        if (实例 != null && 实例 != this)
        {
            Destroy(gameObject);
            return;
        }

        实例 = this;
        游戏存档.确保加载();
        游戏存档.变化 += 转发变化;
    }

    void OnDestroy()
    {
        if (实例 == this)
        {
            游戏存档.变化 -= 转发变化;
            实例 = null;
        }
    }

    void 转发变化()
    {
        if (库存变化 != null) 库存变化();
    }

    // ---------------- 兼容旧接口 ----------------

    public void 加载库存() { 游戏存档.加载(); }
    public void 保存库存() { 游戏存档.保存(); }

    public int 获取数量(string 名称, string 类型) { return 游戏存档.获取数量(名称, 类型); }

    public bool 获取解锁状态(string 名称, string 类型) { return 游戏存档.获取解锁(名称, 类型); }

    public void 设置解锁状态(string 名称, string 类型, bool 是否解锁) { 游戏存档.设置解锁(名称, 类型, 是否解锁); }

    public void 添加物品(string 名称, string 类型, int 数量 = 1, bool 是否解锁 = false)
    {
        游戏存档.添加(名称, 类型, 数量, 是否解锁, 0);
    }

    public bool 移除物品(string 名称, string 类型, int 数量 = 1) { return 游戏存档.移除(名称, 类型, 数量); }

    public void 增加丹药总价值(string 丹药名, long 增量) { 游戏存档.增加丹药价值(丹药名, 增量); }

    public long 获取丹药总价值(string 丹药名) { return 游戏存档.获取总价值(丹药名, 游戏存档.丹药类型); }

    public IReadOnlyList<物品条目> 获取所有物品()
    {
        List<物品条目> 结果 = new List<物品条目>();
        IReadOnlyList<存档物品> 源 = 游戏存档.所有物品();
        for (int i = 0; i < 源.Count; i++)
            结果.Add(new 物品条目(源[i].名称, 源[i].类型, 源[i].数量, 源[i].是否解锁, 源[i].总价值));
        return 结果;
    }

    public List<物品条目> 按类型获取(string 类型)
    {
        List<物品条目> 结果 = new List<物品条目>();
        List<存档物品> 源 = 游戏存档.按类型(类型);
        for (int i = 0; i < 源.Count; i++)
            结果.Add(new 物品条目(源[i].名称, 源[i].类型, 源[i].数量, 源[i].是否解锁, 源[i].总价值));
        return 结果;
    }

    public void 清空仓库() { 游戏存档.清空数量(); }
    public void 填满仓库() { 游戏存档.填满数量(填满目标数量); }

    /// <summary>旧版同步逻辑已废弃：数据由 游戏存档 统一维护。</summary>
    public void 启动时同步(UnityEngine.Object[] 文件夹列表, bool 写盘 = true) { }

    /// <summary>旧版补齐逻辑已废弃。</summary>
    public void 补齐文件夹条目(UnityEngine.Object[] 文件夹列表, bool 写盘 = false) { }

    /// <summary>旧版初始化：改为重置存档。</summary>
    public void 初始化仓库(UnityEngine.Object[] 文件夹列表, int 默认数量 = 0, bool 默认解锁 = false) { 游戏存档.重置存档(); }

    [ContextMenu("重新加载")]
    public void 重新加载() { 游戏存档.加载(); }

    [ContextMenu("手动保存")]
    public void 手动保存() { 游戏存档.保存(); }

    [ContextMenu("重置存档（恢复初始）")]
    public void 编辑器重置存档() { 游戏存档.重置存档(); }

    [ContextMenu("清空仓库（置零）")]
    public void 编辑器清空() { 游戏存档.清空数量(); }

    [ContextMenu("填满仓库（置999）")]
    public void 编辑器填满() { 游戏存档.填满数量(填满目标数量); }
}
