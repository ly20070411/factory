using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class QimenDunjia
{
    // ========================================
    // 一、九宫基础
    // ========================================

    private static readonly string[] PalaceNames = {
        "坎一", "坤二", "震三", "巽四", "中五", "乾六", "兑七", "艮八", "离九"
    };

    private static readonly string[] BaGua = {
        "坎", "坤", "震", "巽", "中", "乾", "兑", "艮", "离"
    };

    private static readonly string[] DiZhiInPalace = {
        "子", "未申", "卯", "辰巳", "", "戌亥", "酉", "丑寅", "午"
    };

    // 飞布路径（九宫洛书顺序，含中五，用于地盘三奇六仪、值使门飞布）
    private static readonly int[] FlyPathYang = { 0, 1, 2, 3, 4, 5, 6, 7, 8 };
    private static readonly int[] FlyPathYin = { 0, 8, 7, 6, 5, 4, 3, 2, 1 };

    // 转布路径（顺时针/逆时针，跳过中五宫，用于九星、八门转布）
    private static readonly int[] RotatePathClockwise = { 0, 7, 2, 3, 8, 1, 6, 5 };
    private static readonly int[] RotatePathCounterClockwise = { 0, 5, 6, 1, 8, 3, 2, 7 };

    // ========================================
    // 二、节气与局数表
    // ========================================

    private static readonly string[] SolarTermNames = {
        "冬至", "小寒", "大寒", "立春", "雨水", "惊蛰",
        "春分", "清明", "谷雨", "立夏", "小满", "芒种",
        "夏至", "小暑", "大暑", "立秋", "处暑", "白露",
        "秋分", "寒露", "霜降", "立冬", "小雪", "大雪"
    };

    private static readonly int[,] JuShuTable = {
        /* 冬至 */ {1, 7, 4},
        /* 小寒 */ {2, 8, 5},
        /* 大寒 */ {3, 9, 6},
        /* 立春 */ {8, 5, 2},
        /* 雨水 */ {9, 6, 3},
        /* 惊蛰 */ {1, 7, 4},
        /* 春分 */ {3, 9, 6},
        /* 清明 */ {4, 1, 7},
        /* 谷雨 */ {5, 2, 8},
        /* 立夏 */ {4, 1, 7},
        /* 小满 */ {5, 2, 8},
        /* 芒种 */ {6, 3, 9},
        /* 夏至 */ {9, 3, 6},
        /* 小暑 */ {8, 2, 5},
        /* 大暑 */ {7, 1, 4},
        /* 立秋 */ {2, 5, 8},
        /* 处暑 */ {1, 4, 7},
        /* 白露 */ {9, 3, 6},
        /* 秋分 */ {7, 1, 4},
        /* 寒露 */ {6, 9, 3},
        /* 霜降 */ {5, 8, 2},
        /* 立冬 */ {6, 9, 3},
        /* 小雪 */ {5, 8, 2},
        /* 大雪 */ {4, 7, 1}
    };

    // ========================================
    // 三、六十甲子三元对应表
    // ========================================

    private static readonly string[] UpperYuanGanZhi = {
        "甲子", "乙丑", "丙寅", "丁卯", "戊辰",
        "己卯", "庚辰", "辛巳", "壬午", "癸未",
        "甲午", "乙未", "丙申", "丁酉", "戊戌",
        "己酉", "庚戌", "辛亥", "壬子", "癸丑"
    };

    private static readonly string[] MiddleYuanGanZhi = {
        "己巳", "庚午", "辛未", "壬申", "癸酉",
        "甲申", "乙酉", "丙戌", "丁亥", "戊子",
        "己亥", "庚子", "辛丑", "壬寅", "癸卯",
        "甲寅", "乙卯", "丙辰", "丁巳", "戊午"
    };

    private static readonly string[] LowerYuanGanZhi = {
        "甲戌", "乙亥", "丙子", "丁丑", "戊寅",
        "己丑", "庚寅", "辛卯", "壬辰", "癸巳",
        "甲辰", "乙巳", "丙午", "丁未", "戊申",
        "己未", "庚申", "辛酉", "壬戌", "癸亥"
    };

    private static readonly HashSet<string> UpperYuanSet = new HashSet<string>(UpperYuanGanZhi);
    private static readonly HashSet<string> MiddleYuanSet = new HashSet<string>(MiddleYuanGanZhi);
    private static readonly HashSet<string> LowerYuanSet = new HashSet<string>(LowerYuanGanZhi);

    // ========================================
    // 四、定局方法
    // ========================================

    private static readonly Dictionary<string, int> YuanIndexMap = new Dictionary<string, int>
    {
        { "上元", 0 },
        { "中元", 1 },
        { "下元", 2 }
    };

    public class DingJuResult
    {
        public string JieQi;
        public string YuanName;
        public bool IsYang;
        public int JuNumber;
        public override string ToString() => $"{JieQi} {YuanName} | {(IsYang ? "阳" : "阴")}遁{JuNumber}局";
    }

    public static DingJuResult GetDingJu(string jieQi, string dayGanZhi)
    {
        int jieQiIndex = Array.IndexOf(SolarTermNames, jieQi);
        if (jieQiIndex == -1)
        {
            Debug.LogError($"未知节气: {jieQi}");
            return null;
        }

        string yuanName = GetYuanByGanZhi(dayGanZhi);
        if (!YuanIndexMap.TryGetValue(yuanName, out int yuanIndex))
        {
            Debug.LogError($"无法识别日柱三元: {dayGanZhi}");
            return null;
        }

        int ju = JuShuTable[jieQiIndex, yuanIndex];
        bool isYang = jieQiIndex < 12;

        return new DingJuResult
        {
            JieQi = jieQi,
            YuanName = yuanName,
            IsYang = isYang,
            JuNumber = ju
        };
    }

    // ========================================
    // 五、旬首与六仪计算
    // ========================================

    private static readonly Dictionary<int, string> DiffToXunShou = new Dictionary<int, string>
    {
        {0, "甲子"},
        {2, "甲寅"},
        {4, "甲辰"},
        {6, "甲午"},
        {8, "甲申"},
        {10, "甲戌"}
    };

    private static readonly Dictionary<string, string> XunShouToLiuYi = new Dictionary<string, string>
    {
        {"甲子", "戊"},
        {"甲戌", "己"},
        {"甲申", "庚"},
        {"甲午", "辛"},
        {"甲辰", "壬"},
        {"甲寅", "癸"}
    };

    private static readonly Dictionary<string, int> GanIndex = new Dictionary<string, int>
    {
        {"甲", 1}, {"乙", 2}, {"丙", 3}, {"丁", 4}, {"戊", 5},
        {"己", 6}, {"庚", 7}, {"辛", 8}, {"壬", 9}, {"癸", 10}
    };

    private static readonly Dictionary<string, int> ZhiIndex = new Dictionary<string, int>
    {
        {"子", 1}, {"丑", 2}, {"寅", 3}, {"卯", 4}, {"辰", 5}, {"巳", 6},
        {"午", 7}, {"未", 8}, {"申", 9}, {"酉", 10}, {"戌", 11}, {"亥", 12}
    };

    public static string GetXunShou(string shiGan, string shiZhi)
    {
        if (!GanIndex.TryGetValue(shiGan, out int ganIdx) || !ZhiIndex.TryGetValue(shiZhi, out int zhiIdx))
            return null;
        int diff = (zhiIdx - ganIdx + 12) % 12;
        return DiffToXunShou.TryGetValue(diff, out string xun) ? xun : null;
    }

    public static string GetLiuYiByShiZhu(string shiGan, string shiZhi)
    {
        string xun = GetXunShou(shiGan, shiZhi);
        return string.IsNullOrEmpty(xun) ? null : XunShouToLiuYi.GetValueOrDefault(xun);
    }

    public static string GetYuanByGanZhi(string ganZhi)
    {
        if (UpperYuanSet.Contains(ganZhi)) return "上元";
        if (MiddleYuanSet.Contains(ganZhi)) return "中元";
        if (LowerYuanSet.Contains(ganZhi)) return "下元";
        return "未知";
    }

    private static bool ValidateGanZhi(string gan, string zhi)
    {
        return !string.IsNullOrEmpty(gan) && !string.IsNullOrEmpty(zhi)
            && GanIndex.ContainsKey(gan) && ZhiIndex.ContainsKey(zhi);
    }

    // ========================================
    // 六、九星、八门、八神定义
    // ========================================

    private static readonly string[] NineStars = {
        "天蓬", "天芮", "天冲", "天辅", "天禽", "天心", "天柱", "天任", "天英"
    };

    // 八门数组索引即宫位索引（0休,1死,2伤,3杜,4中,5开,6惊,7生,8景）
    // 中五宫无门，实际排盘时中五寄坤二取死门；"中门"仅作占位保留。
    private static readonly string[] EightDoors = {
        "休门", "死门", "伤门", "杜门", "中门", "开门", "惊门", "生门", "景门"
    };

    // 顺时针八门顺序（坎一→艮八→震三→巽四→离九→坤二→兑七→乾六）
    private static readonly int[] DoorOrderClockwise = { 0, 7, 2, 3, 8, 1, 6, 5 };

    private static readonly string[] EightGods = {
        "值符", "螣蛇", "太阴", "六合", "白虎", "玄武", "九地", "九天"
    };

    // ========================================
    // 七、数据结构
    // ========================================

    public class PalaceInfo
    {
        public int Index;
        public string Name;
        public string BaGua;
        public string DiZhi;
        public string EarthStem;
        public string SkyStem;
        public string Star;
        public string Door;
        public string God;
        public override string ToString() =>
            $"宫{Index + 1}({Name}): 卦[{BaGua}] 支[{DiZhi}] 地盘[{EarthStem}] 天盘[{SkyStem}] 星[{Star}] 门[{Door}] 神[{God}]";
    }

    public class QimenFullPanResult
    {
        public DingJuResult DingJu;
        public string XunShou;
        public string ZhiFuStar;
        public int ZhiFuOriginalPalace;
        public string ZhiShiDoor;
        public int ZhiShiOriginalPalace;
        public int ZhiShiPalace;
        public List<PalaceInfo> Palaces = new List<PalaceInfo>();

        public override string ToString()
        {
            string palStr = string.Join("\n", Palaces.Select(p => p.ToString()));
            return $"【{DingJu}】旬首:{XunShou} 值符:{ZhiFuStar} 值使:{ZhiShiDoor}落{GetPalaceName(ZhiShiPalace)}\n{palStr}";
        }

        private string GetPalaceName(int idx) => idx < 0 ? "" : PalaceNames[idx];
    }

    // ========================================
    // 八、排盘子功能
    // ========================================

    private static readonly string[] StemOrder = { "戊", "己", "庚", "辛", "壬", "癸", "丁", "丙", "乙" };

    /// <summary>
    /// 排地盘三奇六仪（公开接口，保持原输出约定：中五寄坤二，中五为空、坤二合并）
    /// </summary>
    public static string[] PaiDiPan(int juNumber, bool isYang)
    {
        if (juNumber < 1 || juNumber > 9)
        {
            Debug.LogError($"局数非法: {juNumber}（应为 1-9）");
            return new string[9];
        }

        string[] raw = PaiDiPanRaw(juNumber, isYang);

        string[] result = (string[])raw.Clone();
        result[1] = result[1] + result[4];
        result[4] = "";
        return result;
    }

    /// <summary>
    /// 排原始九宫地盘干（中五宫保留，寄坤在显示层处理）。
    /// 内部排盘统一使用此原始地盘，以便正确识别中五宫（天禽、中五寄坤二门）。
    /// </summary>
    private static string[] PaiDiPanRaw(int juNumber, bool isYang)
    {
        string[] result = new string[9];
        int startPalace = juNumber - 1;
        int[] flyPath = isYang ? FlyPathYang : FlyPathYin;
        int startIdx = Array.IndexOf(flyPath, startPalace);

        for (int i = 0; i < 9; i++)
        {
            int palace = flyPath[(startIdx + i) % 9];
            result[palace] = StemOrder[i];
        }
        return result;
    }

    /// <summary>
    /// 在地盘中查找某干所在宫位。返回 4 表示该干原在中五宫。
    /// 兼容两种输入：
    /// 1) 原始九宫地盘（中五非空）；
    /// 2) 已寄坤的地盘（中五为空、坤二为“本宫干+中宫干”）。
    /// </summary>
    private static int FindGanPalace(string[] diPanGan, string gan)
    {
        if (string.IsNullOrEmpty(gan)) return -1;

        // 兼容已寄坤输入：坤二宫末位是原中五宫干
        if (string.IsNullOrEmpty(diPanGan[4]) && !string.IsNullOrEmpty(diPanGan[1]))
        {
            string kunGan = diPanGan[1];
            if (kunGan.Length >= 2 && kunGan[kunGan.Length - 1].ToString() == gan)
                return 4;
        }

        for (int i = 0; i < diPanGan.Length; i++)
        {
            string g = diPanGan[i];
            if (!string.IsNullOrEmpty(g) && g.Contains(gan))
                return i;
        }
        return -1;
    }

    /// <summary>
    /// 取转盘路径上某宫的源干；坤二宫含中五寄宫干。
    /// </summary>
    private static string GetRotateStem(string[] diPanGan, int palace)
    {
        if (palace == 1)
            return (diPanGan[1] ?? "") + (diPanGan[4] ?? "");
        return diPanGan[palace] ?? "";
    }

    /// <summary>
    /// 显示用：中五寄坤二（中五不显示，坤二显示本宫干+寄宫干）。
    /// </summary>
    private static string GetDisplayEarthStem(string[] diPanRaw, int palace)
    {
        if (palace == 4) return "";
        if (palace == 1) return (diPanRaw[1] ?? "") + (diPanRaw[4] ?? "");
        return diPanRaw[palace] ?? "";
    }

    /// <summary>
    /// 排天盘干与九星。
    /// 天禽居中五宫，不寄坤二：8 星转盘不含天禽，中五宫天盘星固定为天禽。
    /// </summary>
    public static void PaiTianPan(string[] diPanGan, string shiGan, string shiZhi, bool isYang,
        out string[] outSkyStem, out string[] outStars, out string outZhiFuStar, out int outZhiFuPalace)
    {
        outSkyStem = new string[9];
        outStars = new string[9];
        outZhiFuStar = "";
        outZhiFuPalace = -1;

        string liuYi = GetLiuYiByShiZhu(shiGan, shiZhi);
        if (string.IsNullOrEmpty(liuYi))
        {
            Debug.LogError("无法获取旬首六仪");
            return;
        }

        // 旬首六仪原宫（FindGanPalace 返回 4 表示原在中五）
        int liuYiPalace = FindGanPalace(diPanGan, liuYi);
        if (liuYiPalace == -1)
        {
            Debug.LogError($"未找到六仪 {liuYi} 在地盘中的位置");
            return;
        }

        // 值符星：中五宫星为天禽，不寄坤二
        outZhiFuStar = NineStars[liuYiPalace];
        outZhiFuPalace = liuYiPalace;

        // 时干（甲遁：甲用旬首六仪替代）
        string actualShiGan = shiGan == "甲" ? liuYi : shiGan;
        int shiGanPalace = FindGanPalace(diPanGan, actualShiGan);
        if (shiGanPalace == -1)
        {
            Debug.LogError($"未找到时干 {shiGan}（实际查找：{actualShiGan}）在地盘中的位置");
            return;
        }

        // 转盘：值符随时干，阳顺阴逆；中五宫在转盘路径中寄坤二定位
        int[] rotatePath = isYang ? RotatePathClockwise : RotatePathCounterClockwise;
        int startPalace = shiGanPalace == 4 ? 1 : shiGanPalace;  // 时干落宫（中五寄坤二）
        int sourcePalace = liuYiPalace == 4 ? 1 : liuYiPalace;   // 值符原宫（中五寄坤二定位）

        int startIdx = Array.IndexOf(rotatePath, startPalace);
        int sourceIdx = Array.IndexOf(rotatePath, sourcePalace);
        if (startIdx == -1 || sourceIdx == -1)
        {
            Debug.LogError("转布路径中未找到宫位");
            return;
        }

        for (int i = 0; i < 8; i++)
        {
            int target = rotatePath[(startIdx + i) % 8];
            int src = rotatePath[(sourceIdx + i) % 8];

            outSkyStem[target] = GetRotateStem(diPanGan, src);
            // src 恒不为 4，天禽不进入 8 宫转盘序列
            outStars[target] = NineStars[src];
        }

        // 中五宫：干仍寄坤二复制；星固定为天禽（居中宫，不寄坤二）
        outSkyStem[4] = outSkyStem[1];
        outStars[4] = NineStars[4]; // 天禽
    }

    /// <summary>
    /// 排八门。
    /// 值使门 = 旬首六仪所在地盘宫位对应的门（中五寄坤二取死门）；
    /// 从该原宫位起，按阳顺阴逆飞布“旬首到时干”的步数（天干序数-1）；
    /// 其余门随值使门顺时针转布。
    /// </summary>
    public static void PaiBaMen(string[] diPanGan, string shiGan, string shiZhi, bool isYang,
        out string[] outDoors, out string outZhiShiDoor, out int outZhiShiPalace, out int outZhiShiOriginalPalace)
    {
        outDoors = new string[9];
        outZhiShiDoor = "";
        outZhiShiPalace = -1;
        outZhiShiOriginalPalace = -1;

        string liuYi = GetLiuYiByShiZhu(shiGan, shiZhi);
        if (string.IsNullOrEmpty(liuYi))
        {
            Debug.LogError("无法获取旬首六仪");
            return;
        }

        int liuYiPalace = FindGanPalace(diPanGan, liuYi);
        if (liuYiPalace == -1)
        {
            Debug.LogError($"未找到六仪 {liuYi}");
            return;
        }

        // 值使门身份：中五宫无门，寄坤二取死门
        int zhiShiIndex = liuYiPalace == 4 ? 1 : liuYiPalace;
        outZhiShiDoor = EightDoors[zhiShiIndex];
        outZhiShiOriginalPalace = zhiShiIndex;

        if (!GanIndex.TryGetValue(shiGan, out int ganIdx))
        {
            Debug.LogError($"时干非法: {shiGan}");
            return;
        }

        // 步数 = 旬首（甲）到时干 = 天干序数 - 1（甲=0，乙=1，…，癸=9）
        int step = ganIdx - 1;

        // 值使门飞布：从旬首原宫位起，阳顺阴逆飞布 step 步（九宫洛书飞，含中五）
        int[] flyPath = isYang ? FlyPathYang : FlyPathYin;
        int srcIdx = Array.IndexOf(flyPath, liuYiPalace);
        if (srcIdx == -1)
        {
            Debug.LogError("值使门原宫位不在飞布路径中");
            return;
        }

        int zhiShiPalace = flyPath[(srcIdx + step) % 9];

        // 值使门落中五时，寄坤二
        if (zhiShiPalace == 4)
            zhiShiPalace = 1;

        outZhiShiPalace = zhiShiPalace;

        // 其余门随值使门顺时针转布
        int[] rotatePath = RotatePathClockwise;
        int startRotIdx = Array.IndexOf(rotatePath, zhiShiPalace);
        int startDoorPos = Array.IndexOf(DoorOrderClockwise, zhiShiIndex);
        if (startRotIdx == -1 || startDoorPos == -1)
        {
            Debug.LogError("值使门落宫或门序错误");
            return;
        }

        for (int i = 0; i < 8; i++)
        {
            int targetPalace = rotatePath[(startRotIdx + i) % 8];
            int doorIdx = DoorOrderClockwise[(startDoorPos + i) % 8];
            outDoors[targetPalace] = EightDoors[doorIdx];
        }

        outDoors[4] = "无";
    }

    /// <summary>
    /// 排八神（值符落时干宫，阳顺阴逆）
    /// </summary>
    private static string[] PaiBaShen(string[] diPanGan, string actualShiGan, bool isYang)
    {
        string[] gods = new string[9];

        int shiGanPalace = FindGanPalace(diPanGan, actualShiGan);
        if (shiGanPalace == -1)
        {
            Debug.LogError($"未找到时干 {actualShiGan} 在地盘中的位置");
            return gods;
        }

        int startPalace = shiGanPalace == 4 ? 1 : shiGanPalace; // 中五寄坤二
        int[] rotatePath = isYang ? RotatePathClockwise : RotatePathCounterClockwise;
        int startIdx = Array.IndexOf(rotatePath, startPalace);
        if (startIdx == -1)
        {
            Debug.LogError("起始宫位不在转布路径中");
            return gods;
        }

        for (int i = 0; i < 8; i++)
        {
            int palace = rotatePath[(startIdx + i) % 8];
            gods[palace] = EightGods[i];
        }
        gods[4] = "无";
        return gods;
    }

    // ========================================
    // 九、排盘入口
    // ========================================

    public static QimenFullPanResult PaiPan(string jieQi, string dayGanZhi, string shiGan, string shiZhi)
    {
        var dingJu = GetDingJu(jieQi, dayGanZhi);
        if (dingJu == null)
        {
            Debug.LogError("定局失败，请检查节气名称和日柱");
            return null;
        }

        Debug.Log($"【奇门排盘调试】节气: {dingJu.JieQi} | 日柱: {dayGanZhi} | 局数: {dingJu}");
        return PaiPanCore(dingJu, dayGanZhi, shiGan, shiZhi);
    }

    public static QimenFullPanResult PaiPan(int juNumber, bool isYang, string dayGanZhi, string shiGan, string shiZhi, string jieQi)
    {
        if (juNumber < 1 || juNumber > 9)
        {
            Debug.LogError($"局数非法: {juNumber}（应为 1-9）");
            return null;
        }

        var dingJu = new DingJuResult
        {
            JieQi = jieQi,
            YuanName = GetYuanByGanZhi(dayGanZhi),
            IsYang = isYang,
            JuNumber = juNumber
        };

        Debug.Log($"【奇门排盘调试】节气: {jieQi} | 日柱: {dayGanZhi} | 局数: {dingJu}");
        return PaiPanCore(dingJu, dayGanZhi, shiGan, shiZhi);
    }

    private static QimenFullPanResult PaiPanCore(DingJuResult dingJu, string dayGanZhi, string shiGan, string shiZhi)
    {
        if (!ValidateGanZhi(shiGan, shiZhi))
        {
            Debug.LogError($"时柱非法: {shiGan}{shiZhi}");
            return null;
        }

        // 原始九宫地盘（中五保留，寄坤在显示层处理）
        string[] diPan = PaiDiPanRaw(dingJu.JuNumber, dingJu.IsYang);

        // 天盘与八门内部会按原始时柱推旬首并处理甲遁：
        // 甲时直接传“甲”，保证旬首正确、值使门步数为 0。
        PaiTianPan(diPan, shiGan, shiZhi, dingJu.IsYang,
            out string[] skyStem, out string[] stars, out string zhiFuStar, out int zhiFuPalace);
        PaiBaMen(diPan, shiGan, shiZhi, dingJu.IsYang,
            out string[] doors, out string zhiShiDoor, out int zhiShiPalace, out int zhiShiOriginalPalace);

        // 八神不推旬首，只找“时干在地盘的位置”，甲时需使用甲遁后的六仪
        string actualShiGan = shiGan;
        if (shiGan == "甲")
        {
            string liuYi = GetLiuYiByShiZhu(shiGan, shiZhi);
            if (!string.IsNullOrEmpty(liuYi))
                actualShiGan = liuYi;
            else
                Debug.LogWarning("时干为甲，但无法获取六仪，将使用原值");
        }
        string[] gods = PaiBaShen(diPan, actualShiGan, dingJu.IsYang);

        var result = new QimenFullPanResult
        {
            DingJu = dingJu,
            XunShou = GetXunShou(shiGan, shiZhi),
            ZhiFuStar = zhiFuStar,
            ZhiFuOriginalPalace = zhiFuPalace,
            ZhiShiDoor = zhiShiDoor,
            ZhiShiOriginalPalace = zhiShiOriginalPalace,
            ZhiShiPalace = zhiShiPalace
        };

        for (int i = 0; i < 9; i++)
        {
            result.Palaces.Add(new PalaceInfo
            {
                Index = i,
                Name = PalaceNames[i],
                BaGua = BaGua[i],
                DiZhi = DiZhiInPalace[i],
                EarthStem = GetDisplayEarthStem(diPan, i),
                SkyStem = skyStem[i] ?? "",
                Star = stars[i] ?? "",
                Door = doors[i] ?? "无",
                God = gods[i] ?? ""
            });
        }

        return result;
    }
}