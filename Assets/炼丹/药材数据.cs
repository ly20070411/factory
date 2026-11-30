using UnityEngine;

/// <summary>
/// 五行类型枚举
/// </summary>
public enum 五行类型
{
    木,
    火,
    土,
    水,
    金
}

/// <summary>
/// 药材数据资产：可在项目中创建，包含图标、名称、所属五行、五行属性值、基础价格等
/// </summary>
[CreateAssetMenu(fileName = "药材_", menuName = "炼丹/药材数据")]
public class 药材数据 : ScriptableObject
{
    [Header("基本信息")]
    public string 药材名称;
    public Sprite 药材图标;

    [Header("五行属性（所属五行）")]
    [Tooltip("该药材本身属于哪一种五行")]
    public 五行类型 五行属性 = 五行类型.木;   // ★ 新增：药材本身的五行归属

    [Header("五行属性值（对五行的影响，可正可负）")]
    [Range(-10, 10)] public int 木;
    [Range(-10, 10)] public int 火;
    [Range(-10, 10)] public int 土;
    [Range(-10, 10)] public int 水;
    [Range(-10, 10)] public int 金;

    [Header("商业信息")]
    [Tooltip("基础价格，用于交易系统")]
    public int 基础价格 = 0;

    /// <summary>
    /// 修改指定五行的属性值（增加 delta，可为负）
    /// </summary>
    public void 改变属性(五行类型 类型, int delta)
    {
        switch (类型)
        {
            case 五行类型.木: 木 += delta; break;
            case 五行类型.火: 火 += delta; break;
            case 五行类型.土: 土 += delta; break;
            case 五行类型.水: 水 += delta; break;
            case 五行类型.金: 金 += delta; break;
        }
    }

    /// <summary>
    /// 批量修改所有属性（提供五个增量，顺序：木火土水金）
    /// </summary>
    public void 改变全部属性(int 木增量, int 火增量, int 土增量, int 水增量, int 金增量)
    {
        木 += 木增量;
        火 += 火增量;
        土 += 土增量;
        水 += 水增量;
        金 += 金增量;
    }
}