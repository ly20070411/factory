using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 市场面板：只出售药材。选中药材后设置数量，用「钱」购买。
/// </summary>
public class 市场面板 : MonoBehaviour
{
    public 药材数据[] 药材列表;
    public RectTransform 列表区;
    public Font 字体;

    public Text 钱文本;
    public Text 名称文本;
    public Text 单价文本;
    public Text 库存文本;
    public Text 数量文本;
    public Text 总价文本;
    public Text 提示文本;

    public Button 购买按钮;
    public Button 加号按钮;
    public Button 减号按钮;

    [Header("页签")]
    public GameObject 订单页;
    public Button 页签_药材;
    public Button 页签_订单;
    public Color 页签选中色 = new Color(0.30f, 0.23f, 0.10f, 1f);
    public Color 页签普通色 = new Color(0.14f, 0.15f, 0.20f, 1f);

    public Color 普通色 = new Color(0.13f, 0.14f, 0.19f, 0.95f);
    public Color 选中色 = new Color(0.30f, 0.23f, 0.10f, 0.98f);

    int 当前序号;
    int 数量 = 1;

    药材数据 当前药材
    {
        get
        {
            if (药材列表 == null || 药材列表.Length == 0) return null;
            return 药材列表[Mathf.Clamp(当前序号, 0, 药材列表.Length - 1)];
        }
    }

    readonly List<Image> 行底色 = new List<Image>();
    readonly List<Text> 行文字 = new List<Text>();

    void Start()
    {
        if (购买按钮 != null) 购买按钮.onClick.AddListener(购买);
        if (加号按钮 != null) 加号按钮.onClick.AddListener(() => { 数量 = Mathf.Min(99, 数量 + 1); 刷新(); });
        if (减号按钮 != null) 减号按钮.onClick.AddListener(() => { 数量 = Mathf.Max(1, 数量 - 1); 刷新(); });
        if (页签_药材 != null) 页签_药材.onClick.AddListener(() => 显示订单页(false));
        if (页签_订单 != null) 页签_订单.onClick.AddListener(() => 显示订单页(true));
        显示订单页(false);

        建造列表();
        刷新();
    }

    /// <summary>切换「药材 / 订单」两个页签。</summary>
    public void 显示订单页(bool 显示)
    {
        if (订单页 == null) return;
        订单页.SetActive(显示);

        设页签色(页签_药材, !显示);
        设页签色(页签_订单, 显示);

        if (显示)
        {
            订单页.transform.SetAsLastSibling();
            if (页签_药材 != null) 页签_药材.transform.SetAsLastSibling();
            if (页签_订单 != null) 页签_订单.transform.SetAsLastSibling();
            Transform 关 = transform.Find("关闭");
            if (关 != null) 关.SetAsLastSibling();
        }
    }

    void 设页签色(Button 钮, bool 选中)
    {
        if (钮 == null) return;
        Image 图 = 钮.GetComponent<Image>();
        if (图 != null) 图.color = 选中 ? 页签选中色 : 页签普通色;
    }

    void OnEnable()
    {
        游戏存档.确保加载();
        游戏存档.变化 += 刷新;
        if (行底色.Count == 0) 建造列表();
        刷新();
    }

    void OnDisable()
    {
        游戏存档.变化 -= 刷新;
    }

    void 建造列表()
    {
        if (列表区 == null) return;

        for (int i = 列表区.childCount - 1; i >= 0; i--)
        {
            GameObject 旧 = 列表区.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(旧);
            else DestroyImmediate(旧);
        }
        行底色.Clear();
        行文字.Clear();

        if (药材列表 == null) return;

        float 行高 = 64f;
        for (int i = 0; i < 药材列表.Length; i++)
        {
            药材数据 药材 = 药材列表[i];
            if (药材 == null) continue;

            int 序 = i;
            GameObject 行 = new GameObject("药材_" + 药材.药材名称, typeof(RectTransform), typeof(Image), typeof(Button));
            行.transform.SetParent(列表区, false);

            RectTransform 框 = 行.GetComponent<RectTransform>();
            框.anchorMin = new Vector2(0f, 1f);
            框.anchorMax = new Vector2(1f, 1f);
            框.pivot = new Vector2(0.5f, 1f);
            框.sizeDelta = new Vector2(0f, 行高 - 6f);
            框.anchoredPosition = new Vector2(0f, -i * 行高);

            Image 图 = 行.GetComponent<Image>();
            图.color = 普通色;

            Button 钮 = 行.GetComponent<Button>();
            钮.targetGraphic = 图;
            钮.onClick.AddListener(() => { 当前序号 = 序; 数量 = 1; 刷新(); });

            行底色.Add(图);
            行文字.Add(建文字(行.transform, 药材.药材名称, 18f, TextAnchor.MiddleLeft, new Vector2(18f, 0f), new Vector2(240f, 26f)));
            行文字.Add(建文字(行.transform, "", 470f, TextAnchor.MiddleLeft, new Vector2(0f, 0f), new Vector2(200f, 26f)));
        }
    }

    public void 刷新()
    {
        if (钱文本 != null) 钱文本.text = "钱：" + 游戏存档.钱;

        for (int i = 0; i < 行底色.Count && i < 药材列表.Length; i++)
        {
            药材数据 药 = 药材列表[i];
            if (药 == null) continue;
            行底色[i].color = (i == 当前序号) ? 选中色 : 普通色;

            Text 价 = 行文字[i * 2 + 1];
            if (价 != null) 价.text = "价 " + 药.基础价格 + " · 库存 " + 游戏存档.获取数量(药.药材名称, 游戏存档.药材类型);
        }

        药材数据 当前 = 当前药材;
        if (当前 == null)
        {
            if (名称文本 != null) 名称文本.text = "（无药材）";
            return;
        }

        int 单价 = 当前.基础价格;
        int 总价 = 单价 * 数量;

        if (名称文本 != null) 名称文本.text = 当前.药材名称;
        if (单价文本 != null) 单价文本.text = "单价：" + 单价;
        if (库存文本 != null) 库存文本.text = "库存：" + 游戏存档.获取数量(当前.药材名称, 游戏存档.药材类型);
        if (数量文本 != null) 数量文本.text = "数量：" + 数量;
        if (总价文本 != null) 总价文本.text = "合计：" + 总价;

        if (购买按钮 != null) 购买按钮.interactable = 游戏存档.钱 >= 总价;
    }

    public void 购买()
    {
        药材数据 当前 = 当前药材;
        if (当前 == null) return;

        int 总价 = 当前.基础价格 * 数量;
        if (游戏存档.钱 < 总价)
        {
            if (提示文本 != null) 提示文本.text = "钱不够，还差 " + (总价 - 游戏存档.钱);
            return;
        }

        if (!游戏存档.扣钱(总价))
        {
            if (提示文本 != null) 提示文本.text = "钱不够";
            return;
        }

        游戏存档.添加(当前.药材名称, 游戏存档.药材类型, 数量, true, 0);
        if (提示文本 != null) 提示文本.text = "购得 " + 当前.药材名称 + " ×" + 数量;
        刷新();
    }

    Text 建文字(Transform 父, string 内容, float x, TextAnchor 对齐, Vector2 偏移, Vector2 尺寸)
    {
        GameObject 物 = new GameObject("文字", typeof(RectTransform), typeof(Text));
        物.transform.SetParent(父, false);

        RectTransform 框 = 物.GetComponent<RectTransform>();
        框.anchorMin = new Vector2(0f, 0.5f);
        框.anchorMax = new Vector2(0f, 0.5f);
        框.pivot = new Vector2(0f, 0.5f);
        框.anchoredPosition = new Vector2(x, 0f);
        框.sizeDelta = 尺寸;

        Text 文 = 物.GetComponent<Text>();
        文.font = 字体;
        文.text = 内容;
        文.fontSize = 22;
        文.alignment = 对齐;
        文.color = new Color(0.88f, 0.90f, 0.95f, 1f);
        文.raycastTarget = false;
        return 文;
    }
}
