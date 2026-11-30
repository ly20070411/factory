using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 反向求解：给定目标丹图，用六味药材的叠加规则求一条最短炼制路径，
/// 从而得出这一关需要的药材种类与数量。
/// </summary>
public static class 阴阳配方求解器
{
    public const int 状态总数 = 19683; // 3^9

    public static readonly string[] 药材名 = { "朱砂", "青黛", "雄黄", "寒水石", "紫石英", "云母" };

    // 与炼丹场景中的六味药材保持一致：0=空，1=阴，2=阳
    public static readonly int[][] 图案 =
    {
        new[] { 2, 0, 2, 0, 2, 0, 2, 0, 2 }, // 朱砂
        new[] { 0, 1, 0, 1, 0, 1, 0, 1, 0 }, // 青黛
        new[] { 2, 2, 0, 2, 0, 0, 0, 0, 2 }, // 雄黄
        new[] { 0, 1, 1, 0, 1, 0, 1, 0, 0 }, // 寒水石
        new[] { 2, 2, 2, 0, 0, 0, 2, 2, 2 }, // 紫石英
        new[] { 1, 0, 1, 1, 0, 1, 1, 0, 1 }  // 云母
    };

    static readonly Dictionary<int, int[]> 缓存 = new Dictionary<int, int[]>();

    /// <summary>返回长度为 6 的数组：每种药材需要几份。</summary>
    public static int[] 求配方(int 关卡)
    {
        int[] 目标 = 阴阳关卡库.目标[Mathf.Clamp(关卡, 0, 阴阳关卡库.数量 - 1)];
        return 求配方(目标);
    }

    public static int[] 求配方(int[] 目标九宫)
    {
        int 目标 = 编码(目标九宫);
        if (缓存.ContainsKey(目标)) return 缓存[目标];

        int[] 结果 = 搜索(目标);
        缓存[目标] = 结果;
        return 结果;
    }

    static int 编码(int[] 九宫)
    {
        int 值 = 0;
        int 位 = 1;
        for (int i = 0; i < 9; i++)
        {
            值 += 九宫[i] * 位;
            位 *= 3;
        }
        return 值;
    }

    static int 落子(int 状态, int 药材)
    {
        int 结果 = 0;
        int 位 = 1;
        for (int i = 0; i < 9; i++)
        {
            int 当前 = (状态 / 位) % 3;
            int 药 = 图案[药材][i];
            int 新值 = 当前;

            if (药 != 0)
            {
                if (当前 == 0) 新值 = 药;
                else if (当前 == 药) 新值 = 3 - 药;
            }

            结果 += 新值 * 位;
            位 *= 3;
        }
        return 结果;
    }

    static int[] 搜索(int 目标)
    {
        int[] 结果 = new int[6];

        int[] 距离 = new int[状态总数];
        int[] 上一步 = new int[状态总数];
        int[] 用药 = new int[状态总数];
        for (int i = 0; i < 状态总数; i++)
        {
            距离[i] = -1;
            上一步[i] = -1;
            用药[i] = -1;
        }

        Queue<int> 队列 = new Queue<int>();
        距离[0] = 0;
        队列.Enqueue(0);

        while (队列.Count > 0)
        {
            int 当前 = 队列.Dequeue();
            if (当前 == 目标) break;

            for (int 药 = 0; 药 < 6; 药++)
            {
                int 下 = 落子(当前, 药);
                if (下 == 当前) continue;
                if (距离[下] != -1) continue;

                距离[下] = 距离[当前] + 1;
                上一步[下] = 当前;
                用药[下] = 药;
                队列.Enqueue(下);
            }
        }

        if (距离[目标] < 0) return 结果;

        int 节点 = 目标;
        while (节点 != 0 && 用药[节点] >= 0)
        {
            结果[用药[节点]]++;
            节点 = 上一步[节点];
        }

        return 结果;
    }

    /// <summary>把配方拼成「朱砂×1、青黛×1」这样的短句。</summary>
    public static string 配方文本(int 关卡)
    {
        int[] 配方 = 求配方(关卡);
        string 文本 = "";
        for (int i = 0; i < 配方.Length; i++)
        {
            if (配方[i] <= 0) continue;
            if (文本.Length > 0) 文本 += "、";
            文本 += 药材名[i] + "×" + 配方[i];
        }
        return 文本;
    }
}
