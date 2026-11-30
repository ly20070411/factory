using System;
using System.Collections.Generic;

/// <summary>
/// 三才类型枚举
/// </summary>
public enum 三才类型
{
    无,   // 未指定
    天,
    地,
    人
}

/// <summary>
/// 单个卦象的数据结构
/// </summary>
public class GuaData
{
    public string Name { get; set; }        // 卦名（如 "乾"）
    public int Index { get; set; }          // 序号（1~64）
    public string Binary { get; set; }      // 六爻二进制字符串（如 "111111"）

    // ----- 新增字段 -----
    public bool IsUnlocked { get; set; } = false;   // 解锁状态，默认未解锁
    public int 丹液数量 { get; set; } = 0;          // 卦象丹液数量

    // 三才属性（可手动选择）
    public 三才类型 三才 { get; set; } = 三才类型.无;

    // 卦象效果委托（外部可随时赋值具体方法）
    public Action 卦象效果;

    /// <summary>
    /// 执行卦象效果（如果委托不为空）
    /// </summary>
    public void 执行效果()
    {
        卦象效果?.Invoke();
    }

    // 原有的辅助属性
    public string UpperTrigram => Binary?.Substring(0, 3);   // 上三爻
    public string LowerTrigram => Binary?.Substring(3, 3);   // 下三爻

    public override string ToString() => $"{Index}.{Name} ({Binary})";
}

/// <summary>
/// 卦象数据库（静态类，启动时加载所有64卦）
/// </summary>
public static class GuaLibrary
{
    private static readonly Dictionary<int, GuaData> _byIndex = new Dictionary<int, GuaData>();
    private static readonly Dictionary<string, GuaData> _byName = new Dictionary<string, GuaData>();

    // 静态构造函数，加载所有数据
    static GuaLibrary()
    {
        var allGua = new List<GuaData>
        {
            new GuaData { Name = "乾", Index = 1, Binary = "111111" },
            new GuaData { Name = "坤", Index = 2, Binary = "000000" },
            new GuaData { Name = "屯", Index = 3, Binary = "100010" },
            new GuaData { Name = "蒙", Index = 4, Binary = "010001" },
            new GuaData { Name = "需", Index = 5, Binary = "111010" },
            new GuaData { Name = "讼", Index = 6, Binary = "010111" },
            new GuaData { Name = "师", Index = 7, Binary = "010000" },
            new GuaData { Name = "比", Index = 8, Binary = "000010" },
            new GuaData { Name = "小畜", Index = 9, Binary = "111011" },
            new GuaData { Name = "履", Index = 10, Binary = "110111" },
            new GuaData { Name = "泰", Index = 11, Binary = "111000" },
            new GuaData { Name = "否", Index = 12, Binary = "000111" },
            new GuaData { Name = "同人", Index = 13, Binary = "101111" },
            new GuaData { Name = "大有", Index = 14, Binary = "111101" },
            new GuaData { Name = "谦", Index = 15, Binary = "001000" },
            new GuaData { Name = "豫", Index = 16, Binary = "000100" },
            new GuaData { Name = "随", Index = 17, Binary = "100110" },
            new GuaData { Name = "蛊", Index = 18, Binary = "011001" },
            new GuaData { Name = "临", Index = 19, Binary = "110000" },
            new GuaData { Name = "观", Index = 20, Binary = "000011" },
            new GuaData { Name = "噬嗑", Index = 21, Binary = "100101" },
            new GuaData { Name = "贲", Index = 22, Binary = "101001" },
            new GuaData { Name = "剥", Index = 23, Binary = "000001" },
            new GuaData { Name = "复", Index = 24, Binary = "100000" },
            new GuaData { Name = "无妄", Index = 25, Binary = "100111" },
            new GuaData { Name = "大畜", Index = 26, Binary = "111001" },
            new GuaData { Name = "颐", Index = 27, Binary = "100001" },
            new GuaData { Name = "大过", Index = 28, Binary = "011110" },
            new GuaData { Name = "坎", Index = 29, Binary = "010010" },
            new GuaData { Name = "离", Index = 30, Binary = "101101" },
            new GuaData { Name = "咸", Index = 31, Binary = "001110" },
            new GuaData { Name = "恒", Index = 32, Binary = "011100" },
            new GuaData { Name = "遯", Index = 33, Binary = "001111" },
            new GuaData { Name = "大壮", Index = 34, Binary = "111100" },
            new GuaData { Name = "晋", Index = 35, Binary = "000101" },
            new GuaData { Name = "明夷", Index = 36, Binary = "101000" },
            new GuaData { Name = "家人", Index = 37, Binary = "101011" },
            new GuaData { Name = "睽", Index = 38, Binary = "110101" },
            new GuaData { Name = "蹇", Index = 39, Binary = "001010" },
            new GuaData { Name = "解", Index = 40, Binary = "010100" },
            new GuaData { Name = "损", Index = 41, Binary = "110001" },
            new GuaData { Name = "益", Index = 42, Binary = "100011" },
            new GuaData { Name = "夬", Index = 43, Binary = "111110" },
            new GuaData { Name = "姤", Index = 44, Binary = "011111" },
            new GuaData { Name = "萃", Index = 45, Binary = "000110" },
            new GuaData { Name = "升", Index = 46, Binary = "011000" },
            new GuaData { Name = "困", Index = 47, Binary = "010110" },
            new GuaData { Name = "井", Index = 48, Binary = "011010" },
            new GuaData { Name = "革", Index = 49, Binary = "101110" },
            new GuaData { Name = "鼎", Index = 50, Binary = "011101" },
            new GuaData { Name = "震", Index = 51, Binary = "100100" },
            new GuaData { Name = "艮", Index = 52, Binary = "001001" },
            new GuaData { Name = "渐", Index = 53, Binary = "001011" },
            new GuaData { Name = "归妹", Index = 54, Binary = "110100" },
            new GuaData { Name = "丰", Index = 55, Binary = "101100" },
            new GuaData { Name = "旅", Index = 56, Binary = "001101" },
            new GuaData { Name = "巽", Index = 57, Binary = "011011" },
            new GuaData { Name = "兑", Index = 58, Binary = "110110" },
            new GuaData { Name = "涣", Index = 59, Binary = "010011" },
            new GuaData { Name = "节", Index = 60, Binary = "110010" },
            new GuaData { Name = "中孚", Index = 61, Binary = "110011" },
            new GuaData { Name = "小过", Index = 62, Binary = "001100" },
            new GuaData { Name = "既济", Index = 63, Binary = "101010" },
            new GuaData { Name = "未济", Index = 64, Binary = "010101" }
        };

        // 填充字典
        foreach (var gua in allGua)
        {
            _byIndex[gua.Index] = gua;
            _byName[gua.Name] = gua;
        }
    }

    // ----- 对外查询接口 -----
    public static GuaData GetByIndex(int index)
    {
        _byIndex.TryGetValue(index, out var result);
        return result;
    }

    public static GuaData GetByName(string name)
    {
        _byName.TryGetValue(name, out var result);
        return result;
    }

    // 获取所有卦象（列表形式）
    public static IReadOnlyList<GuaData> GetAll() => new List<GuaData>(_byIndex.Values);
}