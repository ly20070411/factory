using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>存档中的一条物品。</summary>
[Serializable]
public class 存档物品
{
    public string 名称;
    public string 类型;      // 药材 / 丹药 / 资源
    public int 数量;
    public bool 是否解锁;
    public long 总价值;      // 丹药专用

    public 存档物品() { }

    public 存档物品(string 名称, string 类型, int 数量 = 0, bool 是否解锁 = false, long 总价值 = 0)
    {
        this.名称 = 名称;
        this.类型 = 类型;
        this.数量 = 数量;
        this.是否解锁 = 是否解锁;
        this.总价值 = 总价值;
    }
}

[Serializable]
public class 存档容器
{
    public int 版本 = 2;
    public List<存档物品> 物品 = new List<存档物品>();
    public int 当前天 = 1;
    public int[] 订单状态 = new int[12];
    public string[] 订单选择 = new string[12];
    public bool[] 订单已提交 = new bool[12];
}

/// <summary>
/// 全局存档：跨场景存在的静态数据，运行时保存到 persistentDataPath。
/// 当前只有三类：药材、丹药、资源（钱）。
/// </summary>
public static class 游戏存档
{
    public static event Action 变化;

    public const string 药材类型 = "药材";
    public const string 丹药类型 = "丹药";
    public const string 资源类型 = "资源";
    public const string 钱名称 = "钱";

    public static string 存档文件名 = "阴阳丹坊_存档.json";

    static List<存档物品> _物品;
    static bool _已加载;
    static int _当前天 = 1;
    static int[] _订单状态 = new int[12];
    static string[] _订单选择 = new string[12];
    static bool[] _订单已提交 = new bool[12];

    public static string 存档路径
    {
        get { return Path.Combine(Application.persistentDataPath, 存档文件名); }
    }

    public static void 确保加载()
    {
        if (!_已加载) 加载();
    }

    public static void 加载()
    {
        _已加载 = true;
        _物品 = new List<存档物品>();
        _当前天 = 1;
        _订单状态 = new int[12];
        _订单选择 = new string[12];
        _订单已提交 = new bool[12];

        try
        {
            if (File.Exists(存档路径))
            {
                存档容器 容器 = JsonUtility.FromJson<存档容器>(File.ReadAllText(存档路径));
                if (容器 != null)
                {
                    if (容器.物品 != null) _物品 = 容器.物品;
                    _当前天 = Mathf.Clamp(容器.当前天, 1, 4);
                    if (容器.订单状态 != null)
                    {
                        for (int i = 0; i < 12 && i < 容器.订单状态.Length; i++)
                            _订单状态[i] = 容器.订单状态[i];
                    }
                    if (容器.订单选择 != null)
                    {
                        for (int i = 0; i < 12 && i < 容器.订单选择.Length; i++)
                            _订单选择[i] = 容器.订单选择[i];
                    }
                    if (容器.订单已提交 != null)
                    {
                        for (int i = 0; i < 12 && i < 容器.订单已提交.Length; i++)
                            _订单已提交[i] = 容器.订单已提交[i];
                    }
                }
            }
        }
        catch (Exception 异常)
        {
            Debug.LogWarning("读档失败，使用默认存档：" + 异常.Message);
            _物品 = new List<存档物品>();
        }

        if (_物品 == null || _物品.Count == 0) 写入种子数据();

        通知();
    }

    static void 写入种子数据()
    {
        _物品 = new List<存档物品>();
        _当前天 = 1;
        _订单状态 = new int[12];
        _订单选择 = new string[12];
        _订单已提交 = new bool[12];

        string[] 药材 = { "朱砂", "青黛", "雄黄", "寒水石", "紫石英", "云母" };
        for (int i = 0; i < 药材.Length; i++)
            _物品.Add(new 存档物品(药材[i], 药材类型, 0, true, 0));

        string[] 丹药 = { "丹药一", "丹药二", "丹药三", "丹药四" };
        for (int i = 0; i < 丹药.Length; i++)
            _物品.Add(new 存档物品(丹药[i], 丹药类型, 0, true, 0));

        _物品.Add(new 存档物品(钱名称, 资源类型, 1000, true, 0));
    }

    public static void 保存()
    {
        确保加载();
        try
        {
            存档容器 容器 = new 存档容器 { 物品 = _物品, 当前天 = _当前天, 订单状态 = _订单状态, 订单选择 = _订单选择, 订单已提交 = _订单已提交 };
            File.WriteAllText(存档路径, JsonUtility.ToJson(容器, true), new System.Text.UTF8Encoding(false));
        }
        catch (Exception 异常)
        {
            Debug.LogWarning("存档失败：" + 异常.Message);
        }
    }

    /// <summary>清空并恢复初始数据（并写盘）。</summary>
    public static void 重置存档()
    {
        _已加载 = true;
        写入种子数据();
        保存();
        通知();
    }

    static void 通知()
    {
        保存();
        if (变化 != null) 变化();
    }

    public static IReadOnlyList<存档物品> 所有物品()
    {
        确保加载();
        return _物品;
    }

    public static List<存档物品> 按类型(string 类型)
    {
        确保加载();
        return _物品.FindAll(x => x.类型 == 类型);
    }

    public static int 获取数量(string 名称, string 类型)
    {
        确保加载();
        存档物品 条目 = _物品.Find(x => x.名称 == 名称 && x.类型 == 类型);
        return 条目 != null ? 条目.数量 : 0;
    }

    public static long 获取总价值(string 名称, string 类型)
    {
        确保加载();
        存档物品 条目 = _物品.Find(x => x.名称 == 名称 && x.类型 == 类型);
        return 条目 != null ? 条目.总价值 : 0;
    }

    public static bool 获取解锁(string 名称, string 类型)
    {
        确保加载();
        存档物品 条目 = _物品.Find(x => x.名称 == 名称 && x.类型 == 类型);
        return 条目 != null && 条目.是否解锁;
    }

    public static void 设置解锁(string 名称, string 类型, bool 解锁)
    {
        确保加载();
        存档物品 条目 = _物品.Find(x => x.名称 == 名称 && x.类型 == 类型);
        if (条目 == null) 条目 = 新建(名称, 类型);
        条目.是否解锁 = 解锁;
        通知();
    }

    static 存档物品 新建(string 名称, string 类型)
    {
        存档物品 条目 = new 存档物品(名称, 类型, 0, false, 0);
        _物品.Add(条目);
        return 条目;
    }

    /// <summary>添加物品；价值会累加“单件价值 × 数量”。</summary>
    public static void 添加(string 名称, string 类型, int 数量 = 1, bool 解锁 = true, int 单件价值 = 0)
    {
        if (string.IsNullOrEmpty(名称) || 数量 <= 0) return;
        确保加载();

        存档物品 条目 = _物品.Find(x => x.名称 == 名称 && x.类型 == 类型);
        if (条目 == null) 条目 = 新建(名称, 类型);

        条目.数量 += 数量;
        if (解锁) 条目.是否解锁 = true;
        条目.总价值 += (long)单件价值 * 数量;

        通知();
    }

    public static bool 移除(string 名称, string 类型, int 数量 = 1)
    {
        if (数量 <= 0) return false;
        确保加载();

        存档物品 条目 = _物品.Find(x => x.名称 == 名称 && x.类型 == 类型);
        if (条目 == null || 条目.数量 < 数量) return false;

        条目.数量 -= 数量;
        if (条目.数量 <= 0)
        {
            条目.数量 = 0;
            条目.总价值 = 0;
        }

        通知();
        return true;
    }

    public static void 增加丹药价值(string 名称, long 增量)
    {
        if (增量 == 0) return;
        确保加载();

        存档物品 条目 = _物品.Find(x => x.名称 == 名称 && x.类型 == 丹药类型);
        if (条目 == null) 条目 = 新建(名称, 丹药类型);
        条目.总价值 += 增量;
        通知();
    }

    /// <summary>所有条目数量与价值归零（保留条目）。</summary>
    public static void 清空数量()
    {
        确保加载();
        for (int i = 0; i < _物品.Count; i++)
        {
            _物品[i].数量 = 0;
            _物品[i].总价值 = 0;
        }
        通知();
    }

    /// <summary>所有条目数量设为指定值（钱除外）。</summary>
    public static void 填满数量(int 数量)
    {
        确保加载();
        for (int i = 0; i < _物品.Count; i++)
        {
            if (_物品[i].名称 == 钱名称 && _物品[i].类型 == 资源类型) continue;
            _物品[i].数量 = 数量;
        }
        通知();
    }

    // ---------------- 日期与订单 ----------------

    public static int 当前天
    {
        get { 确保加载(); return _当前天; }
    }

    public static int 获取订单状态(int 编号)
    {
        确保加载();
        if (编号 < 0 || 编号 >= 12) return 0;
        return _订单状态[编号];
    }

    public static void 设置订单状态(int 编号, int 状态)
    {
        确保加载();
        if (编号 < 0 || 编号 >= 12) return;
        _订单状态[编号] = 状态;
        通知();
    }

    public static string 获取订单选择(int 编号)
    {
        确保加载();
        if (编号 < 0 || 编号 >= 12) return "";
        return _订单选择[编号] == null ? "" : _订单选择[编号];
    }

    public static void 设置订单选择(int 编号, string 订单名)
    {
        确保加载();
        if (编号 < 0 || 编号 >= 12) return;
        _订单选择[编号] = 订单名;
        通知();
    }

    public static bool 获取订单提交(int 编号)
    {
        确保加载();
        if (编号 < 0 || 编号 >= 12) return false;
        return _订单已提交[编号];
    }

    public static void 设置订单提交(int 编号, bool 已提交)
    {
        确保加载();
        if (编号 < 0 || 编号 >= 12) return;
        _订单已提交[编号] = 已提交;
        通知();
    }

    public static void 设置当前天(int 天)
    {
        确保加载();
        _当前天 = Mathf.Clamp(天, 1, 4);
        通知();
    }

    // ---------------- 钱 ----------------

    public static int 钱
    {
        get { return 获取数量(钱名称, 资源类型); }
    }

    public static bool 扣钱(int 金额)
    {
        if (金额 <= 0) return true;
        return 移除(钱名称, 资源类型, 金额);
    }

    public static void 加钱(int 金额)
    {
        if (金额 <= 0) return;
        添加(钱名称, 资源类型, 金额, true, 0);
    }
}
