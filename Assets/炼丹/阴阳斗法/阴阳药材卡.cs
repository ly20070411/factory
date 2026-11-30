using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>右栏的一味药材：3×3 宫格，每个宫格各带阴/阳属性，可拖入丹炉。</summary>
[DisallowMultipleComponent]
public class 阴阳药材卡 : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public 阴阳药材图案 药材 = new 阴阳药材图案();
    public 阴阳炼丹界面 界面;
    public RectTransform 宫格容器;
    public Image 卡底;
    public Text 名称文字;
    public Font 字体;

    /// <summary>按 药材.九宫 生成 9 个宫格子。</summary>
    public void 构建()
    {
        药材.规整();

        if (宫格容器 != null)
        {
            for (int i = 宫格容器.childCount - 1; i >= 0; i--)
            {
                GameObject 旧 = 宫格容器.GetChild(i).gameObject;
                if (Application.isPlaying) Destroy(旧);
                else DestroyImmediate(旧);
            }
        }

        for (int i = 0; i < 9; i++)
        {
            阴阳属性 值 = 药材.取(i);

            GameObject 格 = new GameObject("药格" + i, typeof(RectTransform), typeof(Image));
            格.transform.SetParent(宫格容器, false);
            Image 图 = 格.GetComponent<Image>();
            图.color = 阴阳工具.主色(值);
            图.raycastTarget = false;

            GameObject 字物 = new GameObject("字", typeof(RectTransform), typeof(Text));
            字物.transform.SetParent(格.transform, false);
            Text 字 = 字物.GetComponent<Text>();
            字.font = 字体;
            字.text = 值 == 阴阳属性.空 ? "" : 阴阳工具.名称(值);
            字.fontSize = 24;
            字.color = 阴阳工具.字色(值);
            字.alignment = TextAnchor.MiddleCenter;
            字.raycastTarget = false;
            RectTransform 字框 = 字物.GetComponent<RectTransform>();
            字框.anchorMin = Vector2.zero;
            字框.anchorMax = Vector2.one;
            字框.offsetMin = Vector2.zero;
            字框.offsetMax = Vector2.zero;
        }

        if (名称文字 != null) 名称文字.text = 药材.名称;
    }

    public void OnBeginDrag(PointerEventData 事件)
    {
        if (界面 != null) 界面.开始拖拽(this, 事件);
    }

    public void OnDrag(PointerEventData 事件)
    {
        if (界面 != null) 界面.拖拽中(事件);
    }

    public void OnEndDrag(PointerEventData 事件)
    {
        if (界面 != null) 界面.结束拖拽(事件);
    }
}
