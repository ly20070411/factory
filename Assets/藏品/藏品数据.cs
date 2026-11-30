using UnityEngine;

/// <summary>
/// 藏品数据资产：包含名称、图标、基础价格
/// </summary>
[CreateAssetMenu(fileName = "藏品_", menuName = "市场/藏品数据")]
public class 藏品数据 : ScriptableObject
{
    [Header("藏品名称")]
    public string 藏品名称;
    [Header("图标")]
    public Sprite 藏品图标;
    [Header("基础价格")]
    public int 基础价格;
}