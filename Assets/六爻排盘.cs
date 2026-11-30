using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LiuYaoPaiPan : MonoBehaviour
{
    // ==================== 基础数据 ====================

    private static readonly string[] Tiangan = { "甲", "乙", "丙", "丁", "戊", "己", "庚", "辛", "壬", "癸" };
    private static readonly string[] Dizhi = { "子", "丑", "寅", "卯", "辰", "巳", "午", "未", "申", "酉", "戌", "亥" };

    private static readonly Dictionary<string, string> DizhiWuxing = new Dictionary<string, string>
    {
        { "子", "水" }, { "丑", "土" }, { "寅", "木" }, { "卯", "木" },
        { "辰", "土" }, { "巳", "火" }, { "午", "火" }, { "未", "土" },
        { "申", "金" }, { "酉", "金" }, { "戌", "土" }, { "亥", "水" }
    };

    private static readonly Dictionary<string, string> WuxingSheng = new Dictionary<string, string>
    {
        { "木", "火" }, { "火", "土" }, { "土", "金" }, { "金", "水" }, { "水", "木" }
    };

    private static readonly Dictionary<string, string> WuxingKe = new Dictionary<string, string>
    {
        { "木", "土" }, { "土", "水" }, { "水", "火" }, { "火", "金" }, { "金", "木" }
    };

    private static readonly Dictionary<string, string> BagongWuxing = new Dictionary<string, string>
    {
        { "乾", "金" }, { "兑", "金" }, { "离", "火" }, { "震", "木" },
        { "巽", "木" }, { "坎", "水" }, { "艮", "土" }, { "坤", "土" }
    };

    private static readonly Dictionary<string, Dictionary<string, string>> LiuqinRelation =
        new Dictionary<string, Dictionary<string, string>>
        {
            { "金", new Dictionary<string, string> { { "金", "兄弟" }, { "木", "妻财" }, { "水", "子孙" }, { "火", "官鬼" }, { "土", "父母" } } },
            { "木", new Dictionary<string, string> { { "木", "兄弟" }, { "土", "妻财" }, { "火", "子孙" }, { "金", "官鬼" }, { "水", "父母" } } },
            { "水", new Dictionary<string, string> { { "水", "兄弟" }, { "火", "妻财" }, { "木", "子孙" }, { "土", "官鬼" }, { "金", "父母" } } },
            { "火", new Dictionary<string, string> { { "火", "兄弟" }, { "金", "妻财" }, { "土", "子孙" }, { "水", "官鬼" }, { "木", "父母" } } },
            { "土", new Dictionary<string, string> { { "土", "兄弟" }, { "水", "妻财" }, { "金", "子孙" }, { "木", "官鬼" }, { "火", "父母" } } }
        };

    // 八卦纳甲（区分内外卦）
    private static readonly Dictionary<string, (string neiGan, string waiGan, string[] neiZhi, string[] waiZhi)> SanGuaNajia =
        new Dictionary<string, (string, string, string[], string[])>
        {
            { "乾", ("甲", "壬", new string[] { "子", "寅", "辰" }, new string[] { "午", "申", "戌" }) },
            { "坤", ("乙", "癸", new string[] { "未", "巳", "卯" }, new string[] { "丑", "亥", "酉" }) },
            { "震", ("庚", "庚", new string[] { "子", "寅", "辰" }, new string[] { "午", "申", "戌" }) },
            { "巽", ("辛", "辛", new string[] { "丑", "亥", "酉" }, new string[] { "未", "巳", "卯" }) },
            { "坎", ("戊", "戊", new string[] { "寅", "辰", "午" }, new string[] { "申", "戌", "子" }) },
            { "离", ("己", "己", new string[] { "卯", "丑", "亥" }, new string[] { "酉", "未", "巳" }) },
            { "艮", ("丙", "丙", new string[] { "辰", "午", "申" }, new string[] { "戌", "子", "寅" }) },
            { "兑", ("丁", "丁", new string[] { "巳", "卯", "丑" }, new string[] { "亥", "酉", "未" }) }
        };

    private static readonly string[] Liushen = { "青龙", "朱雀", "勾陈", "螣蛇", "白虎", "玄武" };
    private static readonly string[] YaoweiNames = { "初爻", "二爻", "三爻", "四爻", "五爻", "上爻" };

    // ==================== 完整64卦字典（已全面核对修正） ====================
    private static readonly Dictionary<string, (string name, string gong, int shiType)> GuaDict =
        new Dictionary<string, (string, string, int)>
        {
            // ===== 乾宫（金） =====
            { "111111", ("乾为天", "乾", 0) },
            { "011111", ("天风姤", "乾", 1) },
            { "001111", ("天山遁", "乾", 2) },
            { "000111", ("天地否", "乾", 3) },
            { "000011", ("风地观", "乾", 4) },
            { "000001", ("山地剥", "乾", 5) },
            { "000101", ("火地晋", "乾", 6) },
            { "111101", ("火天大有", "乾", 7) },

            // ===== 兑宫（金） =====
            { "110110", ("兑为泽", "兑", 0) },
            { "010110", ("泽水困", "兑", 1) },
            { "000110", ("泽地萃", "兑", 2) },
            { "001110", ("泽山咸", "兑", 3) },
            { "001010", ("水山蹇", "兑", 4) },
            { "001000", ("地山谦", "兑", 5) },
            { "001100", ("雷山小过", "兑", 6) },
            { "110100", ("雷泽归妹", "兑", 7) },

            // ===== 离宫（火） =====
            { "101101", ("离为火", "离", 0) },
            { "001101", ("火山旅", "离", 1) },
            { "011101", ("火风鼎", "离", 2) },
            { "010101", ("火水未济", "离", 3) },
            { "010001", ("山水蒙", "离", 4) },
            { "010011", ("风水涣", "离", 5) },
            { "010111", ("天水讼", "离", 6) },
            { "101111", ("天火同人", "离", 7) },

            // ===== 震宫（木） =====
            { "100100", ("震为雷", "震", 0) },
            { "000100", ("雷地豫", "震", 1) },
            { "010100", ("雷水解", "震", 2) },
            { "011100", ("雷风恒", "震", 3) },
            { "011000", ("地风升", "震", 4) },
            { "011010", ("水风井", "震", 5) },
            { "011110", ("泽风大过", "震", 6) },
            { "100110", ("泽雷随", "震", 7) },

            // ===== 巽宫（木） =====
            { "011011", ("巽为风", "巽", 0) },
            { "111011", ("风天小畜", "巽", 1) },
            { "101011", ("风火家人", "巽", 2) },
            { "100011", ("风雷益", "巽", 3) },
            { "100111", ("天雷无妄", "巽", 4) },
            { "100101", ("火雷噬嗑", "巽", 5) },
            { "100001", ("山雷颐", "巽", 6) },
            { "011001", ("山风蛊", "巽", 7) },

            // ===== 坎宫（水） =====
            { "010010", ("坎为水", "坎", 0) },
            { "110010", ("水泽节", "坎", 1) },
            { "100010", ("水雷屯", "坎", 2) },
            { "101010", ("水火既济", "坎", 3) },
            { "101110", ("泽火革", "坎", 4) },
            { "101100", ("雷火丰", "坎", 5) },
            { "101000", ("地火明夷", "坎", 6) },
            { "010000", ("地水师", "坎", 7) },

            // ===== 艮宫（土） =====
            { "001001", ("艮为山", "艮", 0) },
            { "101001", ("山火贲", "艮", 1) },
            { "111001", ("山天大畜", "艮", 2) },
            { "110001", ("山泽损", "艮", 3) },
            { "110101", ("火泽睽", "艮", 4) },
            { "110111", ("天泽履", "艮", 5) },
            { "110011", ("风泽中孚", "艮", 6) },
            { "001011", ("风山渐", "艮", 7) },

            // ===== 坤宫（土） =====
            { "000000", ("坤为地", "坤", 0) },
            { "100000", ("地雷复", "坤", 1) },
            { "110000", ("地泽临", "坤", 2) },
            { "111000", ("地天泰", "坤", 3) },
            { "111100", ("雷天大壮", "坤", 4) },
            { "111110", ("泽天夬", "坤", 5) },
            { "111010", ("水天需", "坤", 6) },
            { "000010", ("水地比", "坤", 7) }
        };

    // ==================== 工具方法 ====================

    private static string GuaToKey(int[] gua)
    {
        string result = "";
        for (int i = 0; i < gua.Length; i++)
        {
            result += gua[i].ToString();
        }
        return result;
    }

    private static string GetSanGuaName(int yao1, int yao2, int yao3)
    {
        string key = "" + yao1 + yao2 + yao3;
        switch (key)
        {
            case "111": return "乾";
            case "000": return "坤";
            case "100": return "震";
            case "011": return "巽";
            case "010": return "坎";
            case "101": return "离";
            case "001": return "艮";
            case "110": return "兑";
            default: return "坤";
        }
    }

    private static (string[] tiangan, string[] dizhi) GetNajia(int[] gua)
    {
        string neiGuaName = GetSanGuaName(gua[0], gua[1], gua[2]);
        string waiGuaName = GetSanGuaName(gua[3], gua[4], gua[5]);

        var neiNajia = SanGuaNajia[neiGuaName];
        var waiNajia = SanGuaNajia[waiGuaName];

        string[] tiangan = new string[6];
        string[] dizhi = new string[6];

        tiangan[0] = neiNajia.neiGan; dizhi[0] = neiNajia.neiZhi[0];
        tiangan[1] = neiNajia.neiGan; dizhi[1] = neiNajia.neiZhi[1];
        tiangan[2] = neiNajia.neiGan; dizhi[2] = neiNajia.neiZhi[2];
        tiangan[3] = waiNajia.waiGan; dizhi[3] = waiNajia.waiZhi[0];
        tiangan[4] = waiNajia.waiGan; dizhi[4] = waiNajia.waiZhi[1];
        tiangan[5] = waiNajia.waiGan; dizhi[5] = waiNajia.waiZhi[2];

        return (tiangan, dizhi);
    }

    private static string GetLiuqin(string gongWuxing, string yaoWuxing)
    {
        if (LiuqinRelation.ContainsKey(gongWuxing))
        {
            var dict = LiuqinRelation[gongWuxing];
            if (dict.ContainsKey(yaoWuxing))
                return dict[yaoWuxing];
        }
        return "未知";
    }

    private static string[] CalculateLiushen(string richenTiangan)
    {
        int startIndex = 0;
        switch (richenTiangan)
        {
            case "甲": case "乙": startIndex = 0; break;
            case "丙": case "丁": startIndex = 1; break;
            case "戊": startIndex = 2; break;
            case "己": startIndex = 3; break;
            case "庚": case "辛": startIndex = 4; break;
            case "壬": case "癸": startIndex = 5; break;
        }

        string[] result = new string[6];
        for (int i = 0; i < 6; i++)
        {
            result[i] = Liushen[(startIndex + i) % 6];
        }
        return result;
    }

    private static int GetShengKeScore(string sourceWuxing, string targetWuxing)
    {
        if (WuxingSheng.ContainsKey(sourceWuxing) && WuxingSheng[sourceWuxing] == targetWuxing)
            return 1;
        if (WuxingKe.ContainsKey(sourceWuxing) && WuxingKe[sourceWuxing] == targetWuxing)
            return -1;
        return 0;
    }

    private static int GetShiYaoIndex(int shiType)
    {
        switch (shiType)
        {
            case 0: return 5;
            case 1: return 0;
            case 2: return 1;
            case 3: return 2;
            case 4: return 3;
            case 5: return 4;
            case 6: return 3;
            case 7: return 2;
            default: return 5;
        }
    }

    // ==================== 旺衰分析 ====================

    private class YaoInfo
    {
        public int index;
        public string yaowei;
        public string liuqin;
        public string dizhi;
        public string wuxing;
        public bool isDongYao;
        public int score;
        public List<string> details;
    }

    private List<YaoInfo> CalculateWangShuai(string yueling, string richen, int[] bengua, int[] biangua)
    {
        List<YaoInfo> result = new List<YaoInfo>();

        var benGuaInfo = GuaDict[GuaToKey(bengua)];
        string benWuxing = BagongWuxing[benGuaInfo.gong];

        var benNajia = GetNajia(bengua);
        string[] benDizhi = benNajia.dizhi;

        var bianNajia = GetNajia(biangua);
        string[] bianDizhi = bianNajia.dizhi;

        string yuelingZhi = yueling.Replace("月", "");
        string yuelingWuxing = DizhiWuxing[yuelingZhi];

        string richenZhi = richen.Substring(1, 1);
        string richenWuxing = DizhiWuxing[richenZhi];

        List<int> dongYaoList = new List<int>();
        for (int i = 0; i < 6; i++)
        {
            if (bengua[i] != biangua[i])
                dongYaoList.Add(i);
        }

        for (int i = 0; i < 6; i++)
        {
            YaoInfo info = new YaoInfo();
            info.index = i;
            info.yaowei = YaoweiNames[i];
            info.dizhi = benDizhi[i];
            info.wuxing = DizhiWuxing[benDizhi[i]];
            info.liuqin = GetLiuqin(benWuxing, info.wuxing);
            info.isDongYao = (bengua[i] != biangua[i]);
            info.score = 0;
            info.details = new List<string>();

            int yueScore = GetShengKeScore(yuelingWuxing, info.wuxing);
            if (yueScore == 1)
            {
                info.score += 1;
                info.details.Add("月令生 +1");
            }
            else if (yueScore == -1)
            {
                info.score -= 1;
                info.details.Add("月令克 -1");
            }
            else
            {
                info.details.Add("月令无作用 0");
            }

            int riScore = GetShengKeScore(richenWuxing, info.wuxing);
            if (riScore == 1)
            {
                info.score += 1;
                info.details.Add("日辰生 +1");
            }
            else if (riScore == -1)
            {
                info.score -= 1;
                info.details.Add("日辰克 -1");
            }
            else
            {
                info.details.Add("日辰无作用 0");
            }

            foreach (int dongIdx in dongYaoList)
            {
                if (dongIdx == i) continue;
                string dongWuxing = DizhiWuxing[benDizhi[dongIdx]];
                int dongScore = GetShengKeScore(dongWuxing, info.wuxing);
                if (dongScore == 1)
                {
                    info.score += 1;
                    info.details.Add(YaoweiNames[dongIdx] + "(动)生 +1");
                }
                else if (dongScore == -1)
                {
                    info.score -= 1;
                    info.details.Add(YaoweiNames[dongIdx] + "(动)克 -1");
                }
            }

            if (info.isDongYao)
            {
                string bianWuxing = DizhiWuxing[bianDizhi[i]];
                int bianScore = GetShengKeScore(bianWuxing, info.wuxing);
                if (bianScore == 1)
                {
                    info.score += 1;
                    info.details.Add("变爻生 +1");
                }
                else if (bianScore == -1)
                {
                    info.score -= 1;
                    info.details.Add("变爻克 -1");
                }
                else
                {
                    info.details.Add("变爻无作用 0");
                }
            }

            result.Add(info);
        }

        return result;
    }

    private Dictionary<string, int> SummarizeLiuqin(List<YaoInfo> yaoInfos)
    {
        Dictionary<string, int> summary = new Dictionary<string, int>
        {
            { "兄弟", 0 }, { "妻财", 0 }, { "子孙", 0 }, { "官鬼", 0 }, { "父母", 0 }
        };

        Dictionary<string, List<int>> liuqinScores = new Dictionary<string, List<int>>();
        foreach (var lq in summary.Keys.ToList())
        {
            liuqinScores[lq] = new List<int>();
        }

        foreach (var yao in yaoInfos)
        {
            if (liuqinScores.ContainsKey(yao.liuqin))
            {
                liuqinScores[yao.liuqin].Add(yao.score);
            }
        }

        foreach (var kv in liuqinScores)
        {
            if (kv.Value.Count > 0)
            {
                int max = int.MinValue;
                foreach (int v in kv.Value)
                {
                    if (v > max) max = v;
                }
                summary[kv.Key] = max;
            }
            else
            {
                summary[kv.Key] = 0;
            }
        }

        return summary;
    }

    // ==================== 排盘主函数 ====================

    public string PaiPan(string yueling, string richen, int[] bengua, int[] biangua)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        string benKey = GuaToKey(bengua);
        string bianKey = GuaToKey(biangua);

        if (!GuaDict.ContainsKey(benKey))
        {
            return "错误：本卦编码无效 " + benKey;
        }
        if (!GuaDict.ContainsKey(bianKey))
        {
            return "错误：变卦编码无效 " + bianKey;
        }

        var benInfo = GuaDict[benKey];
        var bianInfo = GuaDict[bianKey];

        string benGuaName = benInfo.name;
        string benBagong = benInfo.gong;
        string benWuxing = BagongWuxing[benBagong];
        int shiYao = GetShiYaoIndex(benInfo.shiType);
        int yingYao = (shiYao + 3) % 6;

        string bianGuaName = bianInfo.name;

        var benNajia = GetNajia(bengua);
        string[] benTiangan = benNajia.tiangan;
        string[] benDizhi = benNajia.dizhi;

        var bianNajia = GetNajia(biangua);
        string[] bianTiangan = bianNajia.tiangan;
        string[] bianDizhi = bianNajia.dizhi;

        string richenGan = richen.Substring(0, 1);
        string[] liushenList = CalculateLiushen(richenGan);

        sb.AppendLine("==================== 六爻排盘 ====================");
        sb.AppendLine();
        sb.AppendLine("【输入参数】");
        sb.AppendLine("月令: " + yueling);
        sb.AppendLine("日辰: " + richen);

        sb.Append("本卦: ");
        for (int i = 0; i < 6; i++) sb.Append(bengua[i] == 1 ? "阳 " : "阴 ");
        sb.AppendLine(" (初爻→上爻)");

        sb.Append("变卦: ");
        for (int i = 0; i < 6; i++) sb.Append(biangua[i] == 1 ? "阳 " : "阴 ");
        sb.AppendLine(" (初爻→上爻)");

        sb.AppendLine();
        sb.AppendLine("【排盘结果】");
        sb.AppendLine("本卦: " + benGuaName + " (" + benBagong + "宫, " + benWuxing + ")");
        sb.AppendLine("变卦: " + bianGuaName);
        sb.AppendLine();

        // 本卦表头
        sb.AppendLine("【本卦 " + benGuaName + "】");
        sb.AppendLine("爻位\t六神\t本卦\t\t干支\t五行\t六亲\t世应");
        sb.AppendLine("------------------------------------------------------------------------");

        string[] benLiqinArr = new string[6];
        for (int i = 5; i >= 0; i--)
        {
            string benYaoSymbol = bengua[i] == 1 ? "━━━━━" : "━━ ━━";
            string benGanzhi = benTiangan[i] + benDizhi[i];
            string benYaoWuxing = DizhiWuxing[benDizhi[i]];
            string benLiuqin = GetLiuqin(benWuxing, benYaoWuxing);
            benLiqinArr[i] = benLiuqin;

            string shiyingMark = "";
            if (i == shiYao) shiyingMark = "世";
            if (i == yingYao) shiyingMark = "应";

            sb.AppendLine(YaoweiNames[i] + "\t" + liushenList[i] + "\t" + benYaoSymbol + "\t" + benGanzhi + "\t" + benYaoWuxing + "\t" + benLiuqin + "\t" + shiyingMark);
        }

        sb.AppendLine();
        sb.AppendLine("【变卦 " + bianGuaName + "】");
        sb.AppendLine("爻位\t变卦\t\t干支\t五行\t六亲\t动爻");
        sb.AppendLine("------------------------------------------------------------------------");

        for (int i = 5; i >= 0; i--)
        {
            string bianYaoSymbol = biangua[i] == 1 ? "━━━━━" : "━━ ━━";
            string bianGanzhi = bianTiangan[i] + bianDizhi[i];
            string bianYaoWuxing = DizhiWuxing[bianDizhi[i]];
            // 六亲以本卦宫位五行定（六爻规则）
            string bianLiuqin = GetLiuqin(benWuxing, bianYaoWuxing);

            bool isDongYao = (bengua[i] != biangua[i]);
            string dongMark = isDongYao ? "★动" : "";

            sb.AppendLine(YaoweiNames[i] + "\t" + bianYaoSymbol + "\t" + bianGanzhi + "\t" + bianYaoWuxing + "\t" + bianLiuqin + "\t" + dongMark);
        }

        sb.AppendLine();
        sb.AppendLine("【详细信息】");
        sb.AppendLine("本卦宫位: " + benBagong + "宫");
        sb.AppendLine("本宫五行: " + benWuxing);
        sb.AppendLine("世爻位置: " + YaoweiNames[shiYao]);
        sb.AppendLine("应爻位置: " + YaoweiNames[yingYao]);

        List<string> dongYaoList = new List<string>();
        for (int i = 0; i < 6; i++)
        {
            if (bengua[i] != biangua[i])
                dongYaoList.Add(YaoweiNames[i]);
        }
        if (dongYaoList.Count > 0)
            sb.AppendLine("动爻: " + string.Join(", ", dongYaoList.ToArray()));
        else
            sb.AppendLine("动爻: 无（静卦）");

        // 旺衰分析
        sb.AppendLine();
        sb.AppendLine("【旺衰分析】");

        List<YaoInfo> yaoInfos = CalculateWangShuai(yueling, richen, bengua, biangua);

        sb.AppendLine("各爻得分明细（从上爻到初爻）：");
        sb.AppendLine("爻位\t六亲\t五行\t得分\t明细");
        sb.AppendLine("------------------------------------------------------------------------");
        for (int i = 5; i >= 0; i--)
        {
            YaoInfo info = yaoInfos[i];
            string details = string.Join(", ", info.details.ToArray());
            string dongMark = info.isDongYao ? " [动]" : "";
            sb.AppendLine(info.yaowei + "\t" + info.liuqin + "\t" + info.wuxing + "\t" + info.score + "\t" + details + dongMark);
        }

        Dictionary<string, int> summary = SummarizeLiuqin(yaoInfos);

        sb.AppendLine();
        sb.AppendLine("六亲最终得分（缺六亲计0，多爻取最高）：");
        sb.AppendLine("六亲\t得分");
        sb.AppendLine("----------------");
        foreach (var kv in summary)
        {
            sb.AppendLine(kv.Key + "\t" + kv.Value);
        }

        sb.AppendLine("==================================================");

        return sb.ToString();
    }

    // ==================== 自检 ====================

    private void SelfCheck()
    {
        Debug.Log("六十四卦字典条目数: " + GuaDict.Count);
        if (GuaDict.Count != 64)
        {
            Debug.LogError("错误：六十四卦字典不完整！当前条目数: " + GuaDict.Count);
        }
        else
        {
            Debug.Log("六十四卦字典完整性检查通过（64/64）");
        }
    }

    // ==================== 测试 ====================

    private static readonly System.Random Rand = new System.Random();

    void Start()
    {
        SelfCheck();
        Debug.Log("\n");

        RunBugCaseTest();
        Debug.Log("\n\n\n");

        RunRandomTest(3);
    }

    void RunBugCaseTest()
    {
        Debug.Log(">>>>>>>>>>>>>> 修复验证：水火既济 -> 天火同人 <<<<<<<<<<<<<<");

        string yueling = "巳月";
        string richen = "戊巳日";
        int[] bengua = { 1, 0, 1, 0, 1, 0 };  // 水火既济
        int[] biangua = { 1, 0, 1, 1, 1, 1 }; // 天火同人

        string result = PaiPan(yueling, richen, bengua, biangua);
        Debug.Log(result);
    }

    void RunRandomTest(int numTests)
    {
        for (int t = 0; t < numTests; t++)
        {
            Debug.Log(">>>>>>>>>>>>>> 随机测试 " + (t + 1) + " <<<<<<<<<<<<<<");

            string yueling = Dizhi[Rand.Next(12)] + "月";
            string richen = Tiangan[Rand.Next(10)] + Dizhi[Rand.Next(12)] + "日";

            int[] bengua = new int[6];
            for (int i = 0; i < 6; i++)
            {
                bengua[i] = Rand.Next(2);
            }

            int[] biangua = (int[])bengua.Clone();
            int numChanges = Rand.Next(1, 4);
            List<int> indices = new List<int> { 0, 1, 2, 3, 4, 5 };
            for (int c = 0; c < numChanges; c++)
            {
                int idx = Rand.Next(indices.Count);
                int pos = indices[idx];
                indices.RemoveAt(idx);
                biangua[pos] = 1 - biangua[pos];
            }

            string result = PaiPan(yueling, richen, bengua, biangua);
            Debug.Log(result);
        }
    }
}