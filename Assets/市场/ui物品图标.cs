using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UI物品图标 : MonoBehaviour
{
    [Header("UI组件")]
    public Image 图标图像;
    public TextMeshProUGUI 名称文本;
    public TextMeshProUGUI 价格文本;
    public TextMeshProUGUI 数量文本;     // 丹药数量
    public TextMeshProUGUI 总价值文本;   // 丹药总价值

    [Header("物品资产（由种类显示管理器设置）")]
    public ScriptableObject 物品资产;
    public string 物品类型;            // "药材"、"金属"、"藏品"、"杂物"、"丹药"

    [Header("信息栏（可选，留空则自动查找）")]
    public 信息栏显示 信息栏;

    private Button 按钮;

    void Start()
    {
        if (信息栏 == null)
        {
            信息栏 = FindObjectOfType<信息栏显示>();
        }

        if (物品资产 != null)
            刷新显示();

        按钮 = GetComponent<Button>();
        if (按钮 == null) 按钮 = gameObject.AddComponent<Button>();
        按钮.onClick.RemoveAllListeners();
        按钮.onClick.AddListener(点击传递);

        Image img = GetComponent<Image>();
        if (img != null) img.raycastTarget = true;
    }

    public void 刷新显示()
    {
        if (物品资产 == null) return;

        string 名称 = "";
        Sprite 图标 = null;
        int 基础价格 = 0;
        五行类型 五行 = 五行类型.木;

        if (物品资产 is 药材数据 药材)
        {
            名称 = 药材.药材名称;
            图标 = 药材.药材图标;
            基础价格 = 药材.基础价格;
            五行 = 药材.五行属性;
        }
        else if (物品资产 is 金属爻位数据 金属)
        {
            名称 = 金属.金属名称;
            图标 = 金属.金属图标;
            基础价格 = 金属.基础价格;
            五行 = 金属.五行属性;
        }
        else if (物品资产 is 藏品数据 藏品)
        {
            名称 = 藏品.藏品名称;
            图标 = 藏品.藏品图标;
            基础价格 = 藏品.基础价格;
            五行 = 五行类型.木;
        }
        else if (物品资产 is 配方数据 配方)
        {
            // 丹药：显示丹药名、丹药图标、数量、总价值
            名称 = 配方.获取显示名称();
            图标 = 配方.获取显示图标();
            if (图标图像 != null) 图标图像.sprite = 图标;
            if (名称文本 != null) 名称文本.text = 名称;
            if (价格文本 != null) 价格文本.text = "";
            if (数量文本 != null) 数量文本.text = $"数量：{数量}";
            if (总价值文本 != null) 总价值文本.text = $"总价值：{总价值}";
            return;
        }
        else
        {
            return;
        }

        if (图标图像 != null) 图标图像.sprite = 图标;
        if (名称文本 != null) 名称文本.text = 名称;
        if (价格文本 != null)
        {
            float 最终价格 = 计算最终价格(五行, 基础价格);
            价格文本.text = $"价格：{最终价格:F0}";
        }
    }

    private float 计算最终价格(五行类型 五行, int 基础价格)
    {
        if (月令日辰价格调整器.实例 != null)
            return 月令日辰价格调整器.实例.获取最终价格(五行, 基础价格);
        else
            return 基础价格;
    }

    public int 数量;
    public long 总价值;

    public void 设置数据(ScriptableObject 资产, string 类型)
    {
        物品资产 = 资产;
        物品类型 = 类型;
        数量 = 0;
        总价值 = 0;
        刷新显示();
    }

    public void 设置丹药数据(配方数据 配方, int 数量, long 总价值)
    {
        物品资产 = 配方;
        物品类型 = "丹药";
        this.数量 = 数量;
        this.总价值 = 总价值;
        刷新显示();
    }

    private void 点击传递()
    {
        if (信息栏 != null)
        {
            信息栏.接收物品图标(this);
        }

        // 丹药点击：通知出售页面选中
        if (物品类型 == "丹药")
        {
            物品出售管理器.选中丹药(物品资产 as 配方数据);
        }
    }
}