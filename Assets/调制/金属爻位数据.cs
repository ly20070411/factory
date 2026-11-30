using UnityEngine;

/// <summary>
/// 金属对应的六爻数据（ScriptableObject 资产）
/// </summary>
[CreateAssetMenu(fileName = "金属爻位数据_", menuName = "易/金属爻位数据")]
public class 金属爻位数据 : ScriptableObject
{
    [Header("金属名称")]
    public string 金属名称;

    [Header("金属图标（用于UI显示）")]
    public Sprite 金属图标;

    [Header("五行属性（所属五行）")]
    [Tooltip("该金属本身属于哪一种五行")]
    public 五行类型 五行属性 = 五行类型.金;   // ★ 新增：五行归属，默认金

    [Header("商业信息")]
    [Tooltip("基础价格，用于交易系统")]
    public int 基础价格 = 0;                // ★ 新增：基础价格

    [Header("六爻值（顺序：初、二、三、四、五、上）")]
    [Tooltip("每个爻位的值：0=阴爻, 1=阳爻, 2=无爻位")]
    public int[] 六爻值 = new int[6] { 2, 2, 2, 2, 2, 2 };

    private void OnValidate()
    {
        if (六爻值.Length != 6)
        {
            Debug.LogWarning($"金属 {金属名称} 的六爻值数组长度必须为6，当前为 {六爻值.Length}，已自动修正");
            int[] 新数组 = new int[6];
            for (int i = 0; i < 6 && i < 六爻值.Length; i++)
                新数组[i] = 六爻值[i];
            for (int i = 六爻值.Length; i < 6; i++)
                新数组[i] = 2;
            六爻值 = 新数组;
        }
    }
}