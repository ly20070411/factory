using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 市场「订单」页：列出当天订单（可多味丹药），提供去炼丹与提交换钱。
/// </summary>
public class 订单面板 : MonoBehaviour
{
    public RectTransform 列表区;
    public Text 日期文本;
    public Text 提示文本;
    public Button 下一天按钮;
    public Font 字体;

    public Color 行底色 = new Color(0.09f, 0.10f, 0.14f, 0.94f);
    public Color 行色亮 = new Color(0.105f, 0.115f, 0.16f, 0.94f);
    public Color 标题色 = new Color(0.93f, 0.86f, 0.68f, 1f);
    public Color 正文色 = new Color(0.80f, 0.83f, 0.90f, 1f);
    public Color 奖励色 = new Color(0.95f, 0.80f, 0.45f, 1f);

    readonly List<GameObject> 已建 = new List<GameObject>();

    void OnEnable()
    {
        游戏存档.确保加载();
        订单服务.确保加载();
        订单服务.变化 += 刷新;
        刷新();
    }

    void OnDisable()
    {
        订单服务.变化 -= 刷新;
    }

    void Start()
    {
        if (下一天按钮 != null) 下一天按钮.onClick.AddListener(下一天);
    }

    public void 下一天()
    {
        订单服务.下一天();
        刷新();
    }

    public void 刷新()
    {
        if (列表区 == null) return;

        清理();

        int 天 = 游戏存档.当前天;
        if (日期文本 != null) 日期文本.text = "第 " + 天 + " 天 / 共 " + 订单服务.总天数 + " 天 · 每日三单";

        订单单[] 单 = 订单服务.当天订单();
        float y = 0f;
        for (int i = 0; i < 单.Length; i++)
        {
            if (单[i] == null || 单[i].数据 == null) continue;
            float 高 = 建行(单[i], y);
            y -= 高 + 12f;
        }

        bool 可下一天 = 订单服务.可下一天;
        if (下一天按钮 != null)
        {
            下一天按钮.gameObject.SetActive(可下一天 || (天 >= 订单服务.总天数 && 订单服务.当天全部提交()));
            下一天按钮.interactable = 可下一天;
        }

        if (提示文本 != null && 天 >= 订单服务.总天数 && 订单服务.当天全部提交())
            提示文本.text = "四天的订单已全部完成。";
    }

    void 清理()
    {
        for (int i = 0; i < 已建.Count; i++)
        {
            if (已建[i] == null) continue;
            if (Application.isPlaying) Destroy(已建[i]);
            else DestroyImmediate(已建[i]);
        }
        已建.Clear();
    }

    float 建行(订单单 单, float y)
    {
        int 丹药数 = 单.数据.所需丹药 != null ? 单.数据.所需丹药.Count : 0;
        float 高 = 64f + 34f * 丹药数;

        GameObject 行 = new GameObject("订单_" + 单.编号, typeof(RectTransform), typeof(Image));
        行.transform.SetParent(列表区, false);

        RectTransform 框 = 行.GetComponent<RectTransform>();
        框.anchorMin = new Vector2(0f, 1f);
        框.anchorMax = new Vector2(1f, 1f);
        框.pivot = new Vector2(0.5f, 1f);
        框.sizeDelta = new Vector2(0f, 高);
        框.anchoredPosition = new Vector2(0f, y);

        Image 图 = 行.GetComponent<Image>();
        图.color = 单.已提交 ? new Color(0.08f, 0.10f, 0.09f, 0.94f) : 行底色;
        图.raycastTarget = false;

        文字(行.transform, "标题", 单.名称, 26, 标题色, new Vector2(20f, -10f), new Vector2(560f, 32f));
        文字(行.transform, "奖励", "奖励 " + 单.奖励 + " 钱", 22, 奖励色, new Vector2(700f, -10f), new Vector2(220f, 30f));

        string 状态 = 单.已提交 ? "已完成" : (单.可提交 ? "可提交" : "待炼制");
        Color 状色 = 单.已提交 ? new Color(0.55f, 0.75f, 0.55f, 1f) : 正文色;
        文字(行.transform, "状态", 状态, 22, 状色, new Vector2(950f, -10f), new Vector2(160f, 30f));

        if (!单.已提交 && 单.可提交)
        {
            按钮(行.transform, "提交", "提交", new Vector2(1230f, -8f), new Vector2(200f, 44f), () => 提交(单));
        }

        for (int i = 0; i < 丹药数; i++)
        {
            var 条 = 单.数据.所需丹药[i];
            if (条 == null || 条.丹药 == null) continue;

            int 库存 = 游戏存档.获取数量(条.丹药.丹药名称, 游戏存档.丹药类型);
            string 行内容 = 条.丹药.丹药名称 + " ×" + 条.数量 + "（库存 " + 库存 + "）";
            Color 色 = 库存 >= 条.数量 ? new Color(0.62f, 0.82f, 0.62f, 1f) : 正文色;
            文字(行.transform, "丹药" + i, 行内容, 20, 色, new Vector2(20f, -48f - i * 34f), new Vector2(600f, 28f));

            if (库存 < 条.数量 && !单.已提交)
            {
                丹药数据 丹 = 条.丹药;
                按钮(行.transform, "去炼丹" + i, "去炼丹", new Vector2(640f, -46f - i * 34f), new Vector2(130f, 30f),
                    () => 订单服务.去炼丹(单, 丹));
            }
        }

        已建.Add(行);
        return 高;
    }

    void 提交(订单单 单)
    {
        if (订单服务.提交(单))
        {
            if (提示文本 != null) 提示文本.text = "提交成功，获得 " + 单.奖励 + " 钱。";
        }
        else if (提示文本 != null)
        {
            提示文本.text = "提交失败：所需丹药不足。";
        }
    }

    void 文字(Transform 父, string 名, string 内容, int 字号, Color 色, Vector2 位, Vector2 尺)
    {
        GameObject 物 = new GameObject(名, typeof(RectTransform), typeof(Text));
        物.transform.SetParent(父, false);

        RectTransform 框 = 物.GetComponent<RectTransform>();
        框.anchorMin = new Vector2(0f, 1f);
        框.anchorMax = new Vector2(0f, 1f);
        框.pivot = new Vector2(0f, 1f);
        框.anchoredPosition = 位;
        框.sizeDelta = 尺;

        Text 文 = 物.GetComponent<Text>();
        文.font = 字体;
        文.text = 内容;
        文.fontSize = 字号;
        文.color = 色;
        文.alignment = TextAnchor.MiddleLeft;
        文.horizontalOverflow = HorizontalWrapMode.Overflow;
        文.verticalOverflow = VerticalWrapMode.Overflow;
        文.raycastTarget = false;
    }

    void 按钮(Transform 父, string 名, string 内容, Vector2 位, Vector2 尺, UnityEngine.Events.UnityAction 动作)
    {
        GameObject 物 = new GameObject(名, typeof(RectTransform), typeof(Image), typeof(Button));
        物.transform.SetParent(父, false);

        RectTransform 框 = 物.GetComponent<RectTransform>();
        框.anchorMin = new Vector2(0f, 1f);
        框.anchorMax = new Vector2(0f, 1f);
        框.pivot = new Vector2(0f, 1f);
        框.anchoredPosition = 位;
        框.sizeDelta = 尺;

        Image 图 = 物.GetComponent<Image>();
        图.color = new Color(0.30f, 0.23f, 0.10f, 1f);

        Button 钮 = 物.GetComponent<Button>();
        钮.targetGraphic = 图;
        if (动作 != null) 钮.onClick.AddListener(动作);

        GameObject 字物 = new GameObject("字", typeof(RectTransform), typeof(Text));
        字物.transform.SetParent(物.transform, false);
        RectTransform 字框 = 字物.GetComponent<RectTransform>();
        字框.anchorMin = Vector2.zero;
        字框.anchorMax = Vector2.one;
        字框.offsetMin = Vector2.zero;
        字框.offsetMax = Vector2.zero;

        Text 字 = 字物.GetComponent<Text>();
        字.font = 字体;
        字.text = 内容;
        字.fontSize = 20;
        字.color = new Color(0.95f, 0.90f, 0.78f, 1f);
        字.alignment = TextAnchor.MiddleCenter;
        字.raycastTarget = false;
    }
}
