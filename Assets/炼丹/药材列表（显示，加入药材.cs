using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// 药材列表管理器：显示所有已添加的药材图标，点击时直接向所有五行变化量管理器发送数据
/// </summary>
public class 药材列表 : MonoBehaviour
{
    [Header("药材数据（在Inspector中拖动添加）")]
    public 药材数据[] 已添加药材;

    [Header("UI设置")]
    public Font 自定义字体;
    public int 字体大小 = 18;
    public Vector2 图标尺寸 = new Vector2(140, 50);

    private List<GameObject> 图标列表 = new List<GameObject>();

    void Start()
    {
        刷新列表();
    }

    public void 刷新列表()
    {
        foreach (Transform child in transform)
            Destroy(child.gameObject);
        图标列表.Clear();

        if (已添加药材 == null || 已添加药材.Length == 0)
        {
            Debug.LogWarning("药材列表为空，请拖动药材数据到数组");
            return;
        }

        foreach (var 药材 in 已添加药材)
        {
            if (药材 == null) continue;
            GameObject 图标 = 创建图标(药材);
            if (图标 != null)
            {
                图标.transform.SetParent(transform, false);
                图标列表.Add(图标);
            }
        }
        Debug.Log($"已生成 {图标列表.Count} 个药材图标");
    }

    private GameObject 创建图标(药材数据 药材)
    {
        GameObject 图标Obj = new GameObject($"{药材.药材名称}_药材图标");
        RectTransform rect = 图标Obj.AddComponent<RectTransform>();
        rect.sizeDelta = 图标尺寸;

        Image bg = 图标Obj.AddComponent<Image>();
        bg.color = new Color(0.85f, 0.85f, 0.85f, 1f);

        GameObject 文本Obj = new GameObject("文本");
        文本Obj.transform.SetParent(图标Obj.transform, false);
        Text txt = 文本Obj.AddComponent<Text>();
        txt.text = $"{药材.药材名称}\n木{药材.木} 火{药材.火} 土{药材.土} 水{药材.水} 金{药材.金}";
        txt.font = 自定义字体 != null ? 自定义字体 : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 字体大小;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.black;

        RectTransform txtRect = txt.GetComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.sizeDelta = Vector2.zero;

        Button btn = 图标Obj.AddComponent<Button>();
        btn.targetGraphic = bg;
        ColorBlock colors = btn.colors;
        colors.highlightedColor = new Color(0.7f, 0.7f, 0.7f);
        btn.colors = colors;

        药材数据 捕获药材 = 药材;
        btn.onClick.AddListener(() => {
            点击药材(捕获药材);
        });

        return 图标Obj;
    }

    private void 点击药材(药材数据 药材)
    {
        Debug.Log($"点击药材：{药材.药材名称}");

        // ★ 查找场景中所有五行变化量管理器，并直接调用处理
        五行变化量管理[] 管理器列表 = FindObjectsOfType<五行变化量管理>();
        if (管理器列表 == null || 管理器列表.Length == 0)
        {
            Debug.LogWarning("场景中没有找到五行变化量管理器");
            return;
        }

        foreach (var 管理器 in 管理器列表)
        {
            管理器.处理药材(药材);
        }
    }

    [ContextMenu("刷新列表")]
    private void 手动刷新() => 刷新列表();

    void OnEnable()
    {
        if (图标列表.Count == 0) 刷新列表();
    }
}