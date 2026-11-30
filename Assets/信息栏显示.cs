using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class 信息栏显示 : MonoBehaviour
{
    [Header("UI组件")]
    public Image 物品图标显示;
    public TextMeshProUGUI 物品名称显示;
    public TextMeshProUGUI 单价显示;
    public TextMeshProUGUI 总价显示;

    [Header("数量调整")]
    public 数量调整器 数量调整器;

    [Header("购买按钮")]
    public Button 购买按钮;

    private ScriptableObject 当前资产;
    private string 当前类型;
    private string 当前名称;
    private Sprite 当前图标;
    private int 当前基础价格;
    private 五行类型 当前五行;

    void Start()
    {
        if (购买按钮 != null) 购买按钮.onClick.AddListener(购买);
        if (数量调整器 != null) 数量调整器.数值变化事件 += 更新总价;
        清空信息();
    }

    public void 接收物品图标(UI物品图标 图标)
    {
        if (图标 == null || 图标.物品资产 == null) return;
        当前资产 = 图标.物品资产;
        当前类型 = 图标.物品类型;

        // 从资产提取数据
        if (当前资产 is 药材数据 药材)
        {
            当前名称 = 药材.药材名称;
            当前图标 = 药材.药材图标;
            当前基础价格 = 药材.基础价格;
            当前五行 = 药材.五行属性;
        }
        else if (当前资产 is 金属爻位数据 金属)
        {
            当前名称 = 金属.金属名称;
            当前图标 = 金属.金属图标;
            当前基础价格 = 金属.基础价格;
            当前五行 = 金属.五行属性;
        }
        else if (当前资产 is 藏品数据 藏品)
        {
            当前名称 = 藏品.藏品名称;
            当前图标 = 藏品.藏品图标;
            当前基础价格 = 藏品.基础价格;
            当前五行 = 五行类型.木;
        }
        else
        {
            Debug.LogWarning($"未知资产类型：{当前资产.GetType()}");
            return;
        }

        // 更新UI
        if (物品图标显示 != null) 物品图标显示.sprite = 当前图标;
        if (物品名称显示 != null) 物品名称显示.text = 当前名称;

        float 单价 = 计算单价();
        if (单价显示 != null) 单价显示.text = $"单价：{单价:F0}";

        if (数量调整器 != null)
            更新总价(数量调整器.当前数值);
    }

    private float 计算单价()
    {
        if (月令日辰价格调整器.实例 != null)
            return 月令日辰价格调整器.实例.获取最终价格(当前五行, 当前基础价格);
        else
            return 当前基础价格;
    }

    private void 更新总价(int 数量)
    {
        float 单价 = 计算单价();
        float 总价 = 单价 * 数量;
        if (总价显示 != null) 总价显示.text = $"总价：{总价:F0}";
    }

    private void 购买()
    {
        if (数量调整器 == null) return;
        int 数量 = 数量调整器.当前数值;
        if (数量 <= 0) return;

        float 单价 = 计算单价();
        int 总价 = Mathf.RoundToInt(单价 * 数量);

        // 检查仓储链表是否就绪
        if (仓储链表管理器.实例 == null)
        {
            Debug.LogError("仓储链表管理器未初始化，无法购买！");
            return;
        }

        // 获取当前金钱
        int 当前金钱 = 仓储链表管理器.实例.获取数量("钱", "资源");

        // 检查余额
        if (当前金钱 < 总价)
        {
            Debug.LogWarning($"金钱不足！需要 {总价}，当前 {当前金钱}");
            return;
        }

        // 扣钱（直接操作“钱”条目）
        仓储链表管理器.实例.移除物品("钱", "资源", 总价);

        // 添加购买的物品
        仓储链表管理器.实例.添加物品(当前名称, 当前类型, 数量, false);

        Debug.Log($"购买成功：{当前名称} x{数量}，花费 {总价}，剩余金钱：{仓储链表管理器.实例.获取数量("钱", "资源")}");

        // 重置数量
        数量调整器.设置数值(1);
    }

    public void 清空信息()
    {
        当前资产 = null;
        当前类型 = "";
        当前名称 = "";
        当前图标 = null;
        当前基础价格 = 0;
        当前五行 = 五行类型.木;
        if (物品图标显示 != null) 物品图标显示.sprite = null;
        if (物品名称显示 != null) 物品名称显示.text = "";
        if (单价显示 != null) 单价显示.text = "";
        if (总价显示 != null) 总价显示.text = "";
        if (数量调整器 != null) 数量调整器.设置数值(1);
    }
}