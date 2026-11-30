using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 仓库面板：只显示「药材」与「丹药」两类，数据来自 游戏存档。
/// </summary>
public class 仓库面板 : MonoBehaviour
{
    public RectTransform 内容区;
    public Text 汇总文本;
    public Font 字体;

    public Color 表头色 = new Color(0.93f, 0.80f, 0.50f, 1f);
    public Color 行色 = new Color(0.86f, 0.88f, 0.94f, 1f);
    public Color 隔行色 = new Color(0.10f, 0.11f, 0.16f, 0.85f);

    readonly List<GameObject> 已建行 = new List<GameObject>();
    float 行高 = 44f;
    float 顶部 = 12f;

    void OnEnable()
    {
        游戏存档.确保加载();
        游戏存档.变化 += 刷新;
        刷新();
    }

    void OnDisable()
    {
        游戏存档.变化 -= 刷新;
    }

    void Start()
    {
        刷新();
    }

    public void 刷新()
    {
        if (内容区 == null) return;

        清理();
        float y = 顶部;

        建行(y, "物品", "类型", "数量", "总价值", true, 0f);
        y += 行高;

        IReadOnlyList<存档物品> 所有 = 游戏存档.所有物品();
        int 序号 = 0;
        for (int i = 0; i < 所有.Count; i++)
        {
            存档物品 条目 = 所有[i];
            if (条目 == null) continue;
            if (条目.类型 != 游戏存档.药材类型 && 条目.类型 != 游戏存档.丹药类型) continue;

            string 价值 = 条目.类型 == 游戏存档.丹药类型 ? 条目.总价值.ToString() : "-";
            建行(y, 条目.名称, 条目.类型, 条目.数量.ToString(), 价值, false, 序号 % 2 == 0 ? 0f : 1f);
            y += 行高;
            序号++;
        }

        if (汇总文本 != null)
        {
            汇总文本.text = "现有药材 " + 计数(游戏存档.药材类型) + " 种 · 丹药 " + 计数(游戏存档.丹药类型) + " 种 · 钱 " + 游戏存档.钱;
        }
    }

    int 计数(string 类型)
    {
        List<存档物品> 列表 = 游戏存档.按类型(类型);
        int 数 = 0;
        for (int i = 0; i < 列表.Count; i++) if (列表[i].数量 > 0) 数++;
        return 数;
    }

    void 清理()
    {
        for (int i = 0; i < 已建行.Count; i++)
        {
            if (已建行[i] == null) continue;
            if (Application.isPlaying) Destroy(已建行[i]);
            else DestroyImmediate(已建行[i]);
        }
        已建行.Clear();
    }

    void 建行(float y, string 名称, string 类型, string 数量, string 价值, bool 表头, float 底色)
    {
        GameObject 行 = new GameObject("行_" + 名称, typeof(RectTransform), typeof(Image));
        行.transform.SetParent(内容区, false);

        RectTransform 框 = 行.GetComponent<RectTransform>();
        框.anchorMin = new Vector2(0f, 1f);
        框.anchorMax = new Vector2(1f, 1f);
        框.pivot = new Vector2(0.5f, 1f);
        框.offsetMin = new Vector2(0f, 0f);
        框.offsetMax = new Vector2(0f, 0f);
        框.sizeDelta = new Vector2(0f, 行高 - 4f);
        框.anchoredPosition = new Vector2(0f, -y);

        Image 图 = 行.GetComponent<Image>();
        图.color = 表头 ? new Color(0.18f, 0.16f, 0.12f, 0.9f)
            : (底色 > 0.5f ? 隔行色 : new Color(0.09f, 0.10f, 0.14f, 0.94f));
        图.raycastTarget = false;

        文字(行.transform, "名", 名称, 88f, 表头);
        文字(行.transform, "类", 类型, 470f, 表头);
        文字(行.transform, "数", 数量, 640f, 表头);
        文字(行.transform, "值", 价值, 760f, 表头);

        已建行.Add(行);
    }

    void 文字(Transform 父, string 名, string 内容, float x, bool 表头)
    {
        GameObject 物 = new GameObject(名, typeof(RectTransform), typeof(Text));
        物.transform.SetParent(父, false);

        RectTransform 框 = 物.GetComponent<RectTransform>();
        框.anchorMin = new Vector2(0f, 0f);
        框.anchorMax = new Vector2(0f, 1f);
        框.pivot = new Vector2(0f, 0.5f);
        框.anchoredPosition = new Vector2(x, 0f);
        框.sizeDelta = new Vector2(360f, 0f);

        Text 文 = 物.GetComponent<Text>();
        文.font = 字体;
        文.text = 内容;
        文.fontSize = 22;
        文.alignment = TextAnchor.MiddleLeft;
        文.color = 表头 ? 表头色 : 行色;
        文.raycastTarget = false;
    }
}
