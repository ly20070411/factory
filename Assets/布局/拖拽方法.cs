using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// 挂在丹药条目图标上，实现从丹药列表拖到宫位（丹药容器）。
/// 优先射线检测（宫位有透明 Image 时命中），再用屏幕距离兜底，不依赖宫位是否有 Image。
/// </summary>
public class 丹药拖拽 : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private 配方数据 _配方;
    private CanvasGroup _画布组;
    private GameObject _拖拽预览;

    public void 设置配方(配方数据 配方)
    {
        _配方 = 配方;
    }

    void Awake()
    {
        _画布组 = GetComponent<CanvasGroup>();
        if (_画布组 == null)
            _画布组 = gameObject.AddComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (_配方 == null) return;

        _拖拽预览 = new GameObject("拖拽预览", typeof(RectTransform), typeof(Image));
        var rt = (RectTransform)_拖拽预览.transform;
        rt.SetParent(transform.root, false);
        rt.sizeDelta = new Vector2(64f, 64f);

        var img = _拖拽预览.GetComponent<Image>();
        img.sprite = _配方.获取显示图标();
        img.color = new Color(1f, 1f, 1f, 0.7f);
        img.raycastTarget = false;

        _画布组.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (_拖拽预览 == null) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)transform.root, eventData.position, eventData.pressEventCamera, out Vector2 局部坐标);
        ((RectTransform)_拖拽预览.transform).anchoredPosition = 局部坐标;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _画布组.blocksRaycasts = true;

        if (_拖拽预览 != null)
        {
            Destroy(_拖拽预览);
            _拖拽预览 = null;
        }

        if (_配方 == null) return;

        // 方案A：射线检测（宫位有透明 Image 时可命中）
        var 结果 = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, 结果);
        foreach (var r in 结果)
        {
            var 容器 = r.gameObject.GetComponentInParent<丹药容器>();
            if (容器 != null)
            {
                容器.加入丹药(_配方);
                return;
            }
        }

        // 方案B：屏幕距离兜底（不依赖宫位是否有 Image）
        丹药容器 最近容器 = 查找最近容器(eventData.position, 150f);
        if (最近容器 != null)
            最近容器.加入丹药(_配方);
    }

    /// <summary>
    /// 在所有丹药容器中找屏幕坐标最近的、距离小于 maxDistance 的容器。
    /// </summary>
    private 丹药容器 查找最近容器(Vector2 屏幕坐标, float maxDistance)
    {
        丹药容器 最近 = null;
        float 最小距离 = maxDistance;

        foreach (var 容器 in FindObjectsOfType<丹药容器>())
        {
            Vector2 容器屏幕坐标 = RectTransformUtility.WorldToScreenPoint(null, 容器.transform.position);
            float 距离 = Vector2.Distance(屏幕坐标, 容器屏幕坐标);
            if (距离 < 最小距离)
            {
                最小距离 = 距离;
                最近 = 容器;
            }
        }

        return 最近;
    }
}