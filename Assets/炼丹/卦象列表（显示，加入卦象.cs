using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// 丹液列表管理器：显示所有已解锁卦象的简易图标，支持选择模式（点击卦象选中，供属性条使用）
/// </summary>
public class 丹液列表管理器 : MonoBehaviour
{
    [Header("UI 设置")]
    [Tooltip("可选：自定义图标预制体（建议包含 Text 组件）")]
    public GameObject 图标预制体;

    [Tooltip("如果没有预制体，是否自动创建基础文本图标")]
    public bool 自动创建基础图标 = true;

    [Tooltip("手动指定字体（如不指定则使用内置 LegacyRuntime）")]
    public Font 自定义字体;

    [Tooltip("自动创建图标时的字体大小")]
    public int 字体大小 = 20;

    [Tooltip("图标之间的间距（仅对自动创建有效）")]
    public float 间距 = 5f;

    [Header("选择模式设置")]
    [Tooltip("勾选后点击图标仅选中，不消耗丹液；取消则执行原丹液消耗逻辑")]
    public bool 选择模式 = true;

    [Tooltip("选中高亮颜色")]
    public Color 选中颜色 = Color.green;

    // 当前选中的卦（静态方便外部访问）
    public static GuaData 当前选中的卦 = null;

    private GameObject 当前高亮图标 = null;
    private List<GameObject> 已生成图标 = new List<GameObject>();

    void Start()
    {
        刷新列表();
    }

    void OnEnable()
    {
        if (已生成图标.Count == 0) 刷新列表();
    }

    /// <summary>
    /// 公共方法：刷新列表，重新生成所有已解锁卦象的图标
    /// </summary>
    public void 刷新列表()
    {
        // 清空已有子物体
        foreach (Transform child in transform)
            Destroy(child.gameObject);
        已生成图标.Clear();
        当前高亮图标 = null; // 清除高亮状态

        var 所有卦 = GuaLibrary.GetAll();
        int 计数 = 0;

        foreach (var 卦 in 所有卦)
        {
            if (!卦.IsUnlocked) continue;

            GameObject 图标Obj = 创建图标(卦);
            if (图标Obj != null)
            {
                图标Obj.transform.SetParent(transform, false);
                已生成图标.Add(图标Obj);
                计数++;
            }
        }

        // 如果当前选中的卦还在列表中，恢复高亮
        if (当前选中的卦 != null)
        {
            foreach (var go in 已生成图标)
            {
                if (go.name.Contains(当前选中的卦.Name))
                {
                    更新高亮(go);
                    break;
                }
            }
        }

        Debug.Log($"丹液列表已刷新，共显示 {计数} 个已解锁卦象");
    }

    private GameObject 创建图标(GuaData 卦)
    {
        GameObject 图标Obj;

        if (图标预制体 != null)
        {
            图标Obj = Instantiate(图标预制体);
            Text txt = 图标Obj.GetComponentInChildren<Text>();
            if (txt != null)
                txt.text = $"{卦.Name}（{卦.丹液数量}）";
            else
                Debug.LogWarning($"预制体 {图标预制体.name} 中未找到 Text 组件，无法显示卦名");
        }
        else if (自动创建基础图标)
        {
            图标Obj = new GameObject($"{卦.Name}_丹液图标");
            RectTransform rect = 图标Obj.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(120, 36);

            Image bg = 图标Obj.AddComponent<Image>();
            bg.color = new Color(0.9f, 0.9f, 0.9f, 1f);

            GameObject 文本Obj = new GameObject("文本");
            文本Obj.transform.SetParent(图标Obj.transform, false);
            Text txt = 文本Obj.AddComponent<Text>();
            txt.text = $"{卦.Name}（{卦.丹液数量}）";
            txt.font = 自定义字体 != null ? 自定义字体 : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.fontSize = 字体大小;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.black;

            RectTransform txtRect = txt.GetComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.sizeDelta = Vector2.zero;

            LayoutElement layout = 图标Obj.AddComponent<LayoutElement>();
            layout.minHeight = 36;
            layout.minWidth = 100;
        }
        else
        {
            Debug.LogError("既没有预制体，也未允许自动创建，无法生成图标");
            return null;
        }

        图标Obj.name = $"{卦.Name}_丹液图标";

        // 添加按钮交互
        Button btn = 图标Obj.GetComponent<Button>();
        if (btn == null) btn = 图标Obj.AddComponent<Button>();
        GuaData 捕获卦 = 卦;
        btn.onClick.AddListener(() => {
            if (选择模式)
            {
                // 选择模式：选中卦，不消耗丹液
                选择卦象(捕获卦);
            }
            else
            {
                // 原丹液消耗逻辑（可保留或移除）
                if (捕获卦.丹液数量 > 0)
                {
                    捕获卦.丹液数量--;
                    Debug.Log($"使用丹液，当前 {捕获卦.Name} 剩余丹液：{捕获卦.丹液数量}");
                    if (捕获卦.卦象效果 != null)
                        捕获卦.执行效果();
                    else
                        Debug.Log($"{捕获卦.Name} 尚未绑定任何效果");
                    刷新列表();
                }
                else
                {
                    Debug.Log($"{捕获卦.Name} 丹液已耗尽，无法再使用");
                }
            }
        });

        return 图标Obj;
    }

    /// <summary>
    /// 选择卦象：设置当前选中的卦，并高亮对应图标
    /// </summary>
    public void 选择卦象(GuaData 卦)
    {
        if (卦 == null)
        {
            Debug.LogWarning("选择卦象失败：传入的卦为空");
            return;
        }

        // 如果选中相同，取消选择
        if (当前选中的卦 == 卦)
        {
            取消选择();
            return;
        }

        当前选中的卦 = 卦;

        // 查找对应的图标并高亮
        foreach (var go in 已生成图标)
        {
            if (go.name.Contains(卦.Name))
            {
                更新高亮(go);
                break;
            }
        }

        Debug.Log($"已选中卦象：{卦.Name}");
    }

    /// <summary>
    /// 取消选择
    /// </summary>
    public void 取消选择()
    {
        当前选中的卦 = null;
        if (当前高亮图标 != null)
        {
            Image img = 当前高亮图标.GetComponent<Image>();
            if (img != null)
                img.color = new Color(0.9f, 0.9f, 0.9f, 1f); // 恢复默认背景
            当前高亮图标 = null;
        }
        Debug.Log("已取消选中");
    }

    /// <summary>
    /// 获取当前选中的卦
    /// </summary>
    public GuaData 获取当前选中的卦()
    {
        return 当前选中的卦;
    }

    private void 更新高亮(GameObject 图标)
    {
        // 清除旧高亮
        if (当前高亮图标 != null)
        {
            Image oldImg = 当前高亮图标.GetComponent<Image>();
            if (oldImg != null)
                oldImg.color = new Color(0.9f, 0.9f, 0.9f, 1f);
        }

        // 设置新高亮
        Image img = 图标.GetComponent<Image>();
        if (img != null)
            img.color = 选中颜色;
        当前高亮图标 = 图标;
    }

    // 公共静态方法，方便外部获取选中卦（静态访问）
    public static GuaData 获取选中卦()
    {
        // 可以通过 FindObjectOfType 获取实例，但这里提供静态方法访问实例字段
        // 更佳做法：在实例中存储静态引用，或使用单例。为了简便，这里提供实例方法。
        // 外部可通过 FindObjectOfType<丹液列表管理器>().获取当前选中的卦()
        return 当前选中的卦;
    }
}

/// <summary>
/// 五行属性条点击脚本：挂载到每个五行进度条上，点击时从丹液列表获取选中的卦并添加到该元素
/// </summary>
