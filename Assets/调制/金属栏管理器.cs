using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 金属栏管理器：加载并显示所有金属图标（不使用 Resources）
/// </summary>
public class 金属栏管理器 : MonoBehaviour
{
    [Header("金属数据列表（可手动拖拽）")]
    [Tooltip("如果不填，则使用编辑器自动加载功能填充")]
    public 金属爻位数据[] 手动金属列表;

    [Header("UI 设置")]
    [Tooltip("每个金属图标预制体（必须包含 Image 和 Button 组件）")]
    public GameObject 金属图标预制体;

    [Tooltip("如果没有预制体，是否自动创建基本图标（仅 Image + Button）")]
    public bool 自动创建简单图标 = true;

    private List<GameObject> 生成图标列表 = new List<GameObject>();

    void Start()
    {
        生成所有金属图标();
    }

    public void 生成所有金属图标()
    {
        foreach (Transform child in transform)
            Destroy(child.gameObject);
        生成图标列表.Clear();

        金属爻位数据[] 所有金属 = 获取金属数据列表();
        if (所有金属 == null || 所有金属.Length == 0)
        {
            Debug.LogWarning("未找到任何金属爻位数据，请检查手动列表或运行自动加载");
            return;
        }

        foreach (var 金属 in 所有金属)
        {
            GameObject 图标Obj = 创建单个金属图标(金属);
            if (图标Obj != null)
            {
                图标Obj.transform.SetParent(transform, false);
                生成图标列表.Add(图标Obj);
            }
        }

        Debug.Log($"已生成 {生成图标列表.Count} 个金属图标");
    }

    private 金属爻位数据[] 获取金属数据列表()
    {
        if (手动金属列表 != null && 手动金属列表.Length > 0)
            return 手动金属列表;

        Debug.LogWarning("手动金属列表为空，请使用 Inspector 中的 '自动加载所有金属数据' 功能填充，或手动拖拽。");
        return new 金属爻位数据[0];
    }

    private GameObject 创建单个金属图标(金属爻位数据 金属)
    {
        GameObject 图标Obj;

        if (金属图标预制体 != null)
        {
            图标Obj = Instantiate(金属图标预制体);
        }
        else if (自动创建简单图标)
        {
            图标Obj = new GameObject(金属.金属名称 + "_图标");
            RectTransform rect = 图标Obj.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(80, 80);
            Image img = 图标Obj.AddComponent<Image>();
            img.sprite = 金属.金属图标;
            img.preserveAspect = true;
            Button btn = 图标Obj.AddComponent<Button>();
            ColorBlock colors = btn.colors;
            colors.highlightedColor = new Color(0.8f, 0.8f, 0.8f);
            btn.colors = colors;
        }
        else
        {
            Debug.LogError("没有预制体且不允许自动创建，无法生成图标");
            return null;
        }

        图标Obj.name = 金属.金属名称 + "_图标";

        Image imageComp = 图标Obj.GetComponent<Image>();
        if (imageComp != null && 金属.金属图标 != null)
            imageComp.sprite = 金属.金属图标;

        Button buttonComp = 图标Obj.GetComponent<Button>();
        if (buttonComp != null)
        {
            金属爻位数据 捕获金属 = 金属;
            // ★ 关键改动：点击时调用 加入金属，实现叠加效果
            buttonComp.onClick.AddListener(() => 点击金属(捕获金属));
        }
        else
        {
            Debug.LogWarning($"金属 {金属.金属名称} 的图标没有 Button 组件");
        }

        return 图标Obj;
    }

    // ★ 修改后的点击处理
    private void 点击金属(金属爻位数据 金属)
    {
        if (金属 == null) return;
        调制管理.加入金属(金属);   // 叠加运算，而非覆盖
        Debug.Log($"已叠加金属：{金属.金属名称}");
    }

#if UNITY_EDITOR
    [ContextMenu("自动加载所有金属数据")]
    private void 自动加载金属数据()
    {
        string 路径 = "Assets/调制/金属数据";
        string[] guids = AssetDatabase.FindAssets("t:金属爻位数据", new[] { 路径 });
        List<金属爻位数据> 列表 = new List<金属爻位数据>();
        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            金属爻位数据 数据 = AssetDatabase.LoadAssetAtPath<金属爻位数据>(assetPath);
            if (数据 != null)
                列表.Add(数据);
        }
        手动金属列表 = 列表.ToArray();
        EditorUtility.SetDirty(this);
        Debug.Log($"已自动加载 {手动金属列表.Length} 个金属数据，请保存场景以持久化。");
    }
#endif
}