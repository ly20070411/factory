using UnityEngine;
using System.Collections.Generic;

public static class 调制管理
{
    // ---------- 六爻静态变量 ----------
    public static int 初爻 = 2;
    public static int 二爻 = 2;
    public static int 三爻 = 2;
    public static int 四爻 = 2;
    public static int 五爻 = 2;
    public static int 上爻 = 2;

    // ---------- 当前金属图标 ----------
    public static Sprite 当前金属图标 = null;

    // ---------- 金属使用记录（按加入次序） ----------
    private static List<string> 金属使用记录 = new List<string>();

    /// <summary>获取当前记录的所有金属（按加入次序，只读）</summary>
    public static IReadOnlyList<string> 获取金属记录() => 金属使用记录.AsReadOnly();

    /// <summary>记录一个金属种类</summary>
    public static void 记录金属(金属爻位数据 数据)
    {
        if (数据 == null || string.IsNullOrEmpty(数据.金属名称)) return;
        金属使用记录.Add(数据.金属名称);
    }

    /// <summary>清空金属使用记录</summary>
    public static void 清空金属记录()
    {
        金属使用记录.Clear();
    }

    // 载入金属（覆盖）：是否也记录？这里默认不记录（因为载入≠加入）
    public static bool 载入金属数据(金属爻位数据 数据)
    {
        if (数据 == null) { Debug.LogError("载入失败：金属爻位数据为 null"); return false; }
        if (数据.六爻值 == null || 数据.六爻值.Length != 6) { Debug.LogError($"载入失败：{数据.金属名称} 的六爻值数组无效"); return false; }

        初爻 = 数据.六爻值[0];
        二爻 = 数据.六爻值[1];
        三爻 = 数据.六爻值[2];
        四爻 = 数据.六爻值[3];
        五爻 = 数据.六爻值[4];
        上爻 = 数据.六爻值[5];
        当前金属图标 = 数据.金属图标;

        // 载入不记录（覆盖式），如需记录可取消注释下一行
        // 记录金属(数据);

        Debug.Log($"已载入金属：{数据.金属名称}");
        return true;
    }

    public static void 加入金属(金属爻位数据 数据)
    {
        if (数据 == null) { Debug.LogError("加入失败：金属爻位数据为 null"); return; }
        if (数据.六爻值 == null || 数据.六爻值.Length != 6) { Debug.LogError($"加入失败：{数据.金属名称} 的六爻值数组无效"); return; }

        int[] 当前值 = new int[] { 初爻, 二爻, 三爻, 四爻, 五爻, 上爻 };
        int[] 加入值 = 数据.六爻值;

        for (int i = 0; i < 6; i++)
        {
            int cur = 当前值[i];
            int add = 加入值[i];
            int result;

            if (add == 2)
            {
                result = cur;
            }
            else
            {
                if (cur == 2)
                {
                    result = add;
                }
                else
                {
                    if (cur == add)
                        result = (cur == 0) ? 1 : 0;
                    else
                        result = cur;
                }
            }

            switch (i)
            {
                case 0: 初爻 = result; break;
                case 1: 二爻 = result; break;
                case 2: 三爻 = result; break;
                case 3: 四爻 = result; break;
                case 4: 五爻 = result; break;
                case 5: 上爻 = result; break;
            }
        }

        // ★ 记录本次加入的金属
        记录金属(数据);

        Debug.Log($"已叠加金属：{数据.金属名称}");
    }
}