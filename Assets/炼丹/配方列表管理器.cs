/*
 * 需求：在配方列表空物体中生成所有已解锁配方的图标（使用配方自身的图标）。
 * 数据来源：仓储链表（CSV 文件）中类型为“配方”且数量 > 0 的条目。
 * 配方数据资产：由用户在 Inspector 中手动拖拽所有配方资产到数组，建立名称映射。
 * 点击图标检查仓库中卦象和药材库存是否足够，通过后隐藏选择配方页面，并激活炼丹页面。
 */

using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class 配方列表管理器 : MonoBehaviour
{
    [Header("UI设置")]
    [Tooltip("图标尺寸（宽度 x 高度）")]
    public Vector2 图标尺寸 = new Vector2(100, 100);

    [Header("页面引用（手动拖拽）")]
    [Tooltip("选择配方页面的根 GameObject（将被隐藏）")]
    public GameObject 选择配方页面;

    [Tooltip("炼丹页面（场景中已挂载的实例，初始为隐藏）")]
    public GameObject 炼丹页面;   // ★ 改为场景实例，而非预制体

    [Header("配方数据资产（手动拖拽所有配方数据，用于名称映射）")]
    public 配方数据[] 所有配方资产;

    // 名称到配方资产的字典
    private Dictionary<string, 配方数据> 配方字典 = new Dictionary<string, 配方数据>();

    private List<GameObject> 图标列表 = new List<GameObject>();

    void Start()
    {
        配方字典.Clear();
        if (所有配方资产 != null && 所有配方资产.Length > 0)
        {
            foreach (var 配方 in 所有配方资产)
            {
                if (配方 != null && !string.IsNullOrEmpty(配方.配方名称))
                {
                    if (!配方字典.ContainsKey(配方.配方名称))
                        配方字典.Add(配方.配方名称, 配方);
                    else
                        Debug.LogWarning($"重复的配方名称：{配方.配方名称}，已跳过");
                }
            }
            Debug.Log($"已缓存 {配方字典.Count} 个配方数据");
        }
        else
        {
            Debug.LogWarning("未在 Inspector 中拖入任何配方数据资产，配方列表将无法匹配！");
        }

        刷新列表();
    }

    void OnEnable()
    {
        刷新列表();
    }

    public void 刷新列表()
    {
        foreach (Transform child in transform)
            Destroy(child.gameObject);
        图标列表.Clear();

        if (仓储链表管理器.实例 == null)
        {
            Debug.LogWarning("仓储链表管理器未初始化");
            return;
        }

        var 所有条目 = 仓储链表管理器.实例.获取所有物品();
        List<配方数据> 已解锁配方 = new List<配方数据>();

        foreach (var 条目 in 所有条目)
        {
            if (条目.类型 != "配方" || 条目.数量 <= 0)
                continue;

            if (配方字典.TryGetValue(条目.名称, out 配方数据 配方))
            {
                已解锁配方.Add(配方);
                Debug.Log($"匹配到配方：{条目.名称} (数量 {条目.数量})");
            }
            else
            {
                Debug.LogWarning($"仓库中的配方“{条目.名称}”未找到对应的配方资产，请检查是否已拖入数组");
            }
        }

        if (已解锁配方.Count == 0)
        {
            Debug.Log("当前没有已解锁的配方（仓库中无配方或数量为0）");
            return;
        }

        foreach (var 配方 in 已解锁配方)
        {
            GameObject 图标 = 创建图标(配方);
            if (图标 != null)
            {
                图标.transform.SetParent(transform, false);
                图标列表.Add(图标);
            }
        }
        Debug.Log($"配方列表已刷新，显示 {图标列表.Count} 个已解锁配方");
    }

    private GameObject 创建图标(配方数据 配方)
    {
        string 显示名称 = 配方.获取显示名称();

        GameObject 图标Obj = new GameObject($"{显示名称}_配方图标");
        RectTransform rect = 图标Obj.AddComponent<RectTransform>();
        rect.sizeDelta = 图标尺寸;

        Image img = 图标Obj.AddComponent<Image>();
        if (配方.配方图标 != null)
            img.sprite = 配方.配方图标;
        else
            img.color = new Color(0.8f, 0.9f, 0.8f, 1f);
        img.raycastTarget = true;

        Button btn = 图标Obj.AddComponent<Button>();
        btn.targetGraphic = img;
        ColorBlock colors = btn.colors;
        colors.highlightedColor = new Color(0.6f, 0.8f, 0.6f);
        colors.pressedColor = new Color(0.4f, 0.6f, 0.4f);
        btn.colors = colors;

        配方数据 捕获配方 = 配方;
        btn.onClick.AddListener(() => {
            if (!捕获配方.资源是否充足())
            {
                Debug.LogWarning($"配方 {捕获配方.配方名称} 所需资源不足，无法炼制");
                return;
            }

            Debug.Log($"配方 {捕获配方.配方名称} 资源充足，可以炼制");

            // 存入配方容器
            if (配方容器.实例 != null)
                配方容器.实例.设置当前配方(捕获配方);
            else
            {
                Debug.LogError("配方容器未找到");
                return;
            }

            // ★ 隐藏选择配方页面
            if (选择配方页面 != null)
                选择配方页面.SetActive(false);
            else
                Debug.LogWarning("选择配方页面未挂载");

            // ★ 激活炼丹页面（场景实例）
            if (炼丹页面 != null)
                炼丹页面.SetActive(true);
            else
                Debug.LogError("炼丹页面未挂载，无法打开");
        });

        return 图标Obj;
    }

    [ContextMenu("刷新列表")]
    private void 手动刷新() => 刷新列表();
}