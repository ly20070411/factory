using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>运行时的一条订单（绑定到订单数据资产）。</summary>
public class 订单单
{
    public 订单数据 数据;
    public int 编号;
    public int 天;
    public int 位;

    public bool 已提交 { get { return 游戏存档.获取订单提交(编号); } }
    public string 名称 { get { return 数据 != null ? 数据.订单名称 : "未知订单"; } }
    public int 奖励 { get { return 数据 != null ? 数据.奖励 : 0; } }

    public bool 可提交
    {
        get
        {
            if (数据 == null || 已提交) return false;
            for (int i = 0; i < 数据.所需丹药.Count; i++)
            {
                var 条 = 数据.所需丹药[i];
                if (条 == null || 条.丹药 == null || 条.数量 <= 0) continue;
                if (游戏存档.获取数量(条.丹药.丹药名称, 游戏存档.丹药类型) < 条.数量) return false;
            }
            return true;
        }
    }
}

/// <summary>订单服务：从 Resources 读取订单/丹药资产，管理每天三单与提交。</summary>
public static class 订单服务
{
    public const int 总天数 = 4;
    public const int 每日单数 = 3;
    public const string 炼丹场景路径 = "Assets/Scenes/炼丹.unity";
    public const string 主场景路径 = "Assets/using UnityEngine;.unity";

    public static 订单数据[] 全部订单;
    public static 丹药数据[] 全部丹药;
    public static 订单单 当前订单;
    public static 丹药数据 当前丹药;
    public static event Action 变化;

    static bool 已加载;

    public static void 确保加载()
    {
        if (已加载) return;
        已加载 = true;

        全部订单 = Resources.LoadAll<订单数据>("订单");
        全部丹药 = Resources.LoadAll<丹药数据>("丹药");

        if (全部订单 == null) 全部订单 = new 订单数据[0];
        if (全部丹药 == null) 全部丹药 = new 丹药数据[0];
    }

    public static 丹药数据 找丹药(string 名称)
    {
        确保加载();
        for (int i = 0; i < 全部丹药.Length; i++)
        {
            if (全部丹药[i] != null && 全部丹药[i].丹药名称 == 名称) return 全部丹药[i];
        }
        return null;
    }

    public static 订单单[] 当天订单()
    {
        确保加载();
        int 天 = 游戏存档.当前天;
        订单单[] 结果 = new 订单单[每日单数];
        HashSet<string> 当天已选 = new HashSet<string>();

        for (int 位 = 0; 位 < 每日单数; 位++)
        {
            int 编号 = (天 - 1) * 每日单数 + 位;
            string 已存 = 游戏存档.获取订单选择(编号);

            订单数据 数据 = 按名查找(已存);
            if (数据 == null)
            {
                数据 = 随机选择(天, 当天已选);
                if (数据 != null) 游戏存档.设置订单选择(编号, 数据.订单名称);
            }

            if (数据 != null) 当天已选.Add(数据.订单名称);

            结果[位] = new 订单单 { 数据 = 数据, 编号 = 编号, 天 = 天, 位 = 位 };
        }

        return 结果;
    }

    static 订单数据 按名查找(string 名称)
    {
        if (string.IsNullOrEmpty(名称)) return null;
        for (int i = 0; i < 全部订单.Length; i++)
        {
            if (全部订单[i] != null && 全部订单[i].订单名称 == 名称) return 全部订单[i];
        }
        return null;
    }

    static 订单数据 随机选择(int 天, HashSet<string> 已选)
    {
        List<订单数据> 候选 = new List<订单数据>();
        for (int i = 0; i < 全部订单.Length; i++)
        {
            订单数据 单 = 全部订单[i];
            if (单 == null) continue;
            if (单.出现天数 != 0 && 单.出现天数 != 天) continue;
            if (已选 != null && 已选.Contains(单.订单名称)) continue;
            候选.Add(单);
        }

        if (候选.Count == 0)
        {
            // 放宽限制，避免订单池不够
            for (int i = 0; i < 全部订单.Length; i++)
            {
                订单数据 单 = 全部订单[i];
                if (单 == null) continue;
                if (单.出现天数 != 0 && 单.出现天数 != 天) continue;
                候选.Add(单);
            }
        }

        if (候选.Count == 0) return null;
        return 候选[UnityEngine.Random.Range(0, 候选.Count)];
    }

    public static bool 当天全部提交()
    {
        订单单[] 单 = 当天订单();
        for (int i = 0; i < 单.Length; i++)
        {
            if (!单[i].已提交) return false;
        }
        return true;
    }

    public static bool 可下一天
    {
        get { return 游戏存档.当前天 < 总天数 && 当天全部提交(); }
    }

    public static void 下一天()
    {
        if (!可下一天) return;
        游戏存档.设置当前天(游戏存档.当前天 + 1);
        if (变化 != null) 变化();
    }

    public static bool 提交(订单单 单)
    {
        if (单 == null || !单.可提交) return false;

        for (int i = 0; i < 单.数据.所需丹药.Count; i++)
        {
            var 条 = 单.数据.所需丹药[i];
            if (条 == null || 条.丹药 == null || 条.数量 <= 0) continue;
            if (!游戏存档.移除(条.丹药.丹药名称, 游戏存档.丹药类型, 条.数量)) return false;
        }

        游戏存档.加钱(单.奖励);
        游戏存档.设置订单提交(单.编号, true);
        if (变化 != null) 变化();
        return true;
    }

    public static void 去炼丹(订单单 单, 丹药数据 丹)
    {
        当前订单 = 单;
        当前丹药 = 丹;
        int 索引 = SceneUtility.GetBuildIndexByScenePath(炼丹场景路径);
        if (索引 >= 0) SceneManager.LoadScene(索引);
        else Debug.LogError("炼丹场景未加入 Build Settings：" + 炼丹场景路径);
    }

    public static void 回市场()
    {
        页面管理器.启动后打开页面 = "市场页面";
        int 索引 = SceneUtility.GetBuildIndexByScenePath(主场景路径);
        if (索引 >= 0) SceneManager.LoadScene(索引);
    }
}
