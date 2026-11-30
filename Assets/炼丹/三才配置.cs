using UnityEngine;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 三才配置：在 Inspector 中自动列出所有卦象，可手动设置三才类型
/// </summary>
public class 三才配置 : MonoBehaviour
{
    [System.Serializable]
    public class 卦象三才条目
    {
        public string 卦名;           // 如 "乾"
        public 三才类型 三才 = 三才类型.无;
    }

    [Header("卦象三才配置列表（自动生成，无需手动添加）")]
    public List<卦象三才条目> 配置列表 = new List<卦象三才条目>();

    void Awake()
    {
        应用配置();
    }

    /// <summary>
    /// 将配置列表中的三才值应用到卦象数据
    /// </summary>
    [ContextMenu("应用配置")]
    public void 应用配置()
    {
        foreach (var 条目 in 配置列表)
        {
            if (string.IsNullOrEmpty(条目.卦名)) continue;
            GuaData 卦 = GuaLibrary.GetByName(条目.卦名);
            if (卦 != null)
            {
                卦.三才 = 条目.三才;
                //Debug.Log($"设置 {条目.卦名} 的三才为 {条目.三才}");
            }
            else
            {
                Debug.LogWarning($"未找到卦象：{条目.卦名}");
            }
        }
    }

#if UNITY_EDITOR
    // 在编辑器模式下，当脚本被添加或修改时自动填充列表
    private void OnValidate()
    {
        // 如果列表为空或数量不为64（确保所有卦象完整），则自动填充
        if (配置列表.Count != 64)
        {
            填充所有卦象();
            EditorUtility.SetDirty(this);
        }
    }
#endif

    /// <summary>
    /// 填充所有卦象（默认三才为“无”），保留已有条目的三才设置
    /// </summary>
    [ContextMenu("填充所有卦象")]
    private void 填充所有卦象()
    {
        // 获取所有卦象
        var 所有卦 = GuaLibrary.GetAll();
        if (所有卦 == null || 所有卦.Count == 0)
        {
            Debug.LogWarning("卦象库未加载，请确保 GuaLibrary 已初始化");
            return;
        }

        // 创建一个字典，快速查找现有配置
        Dictionary<string, 三才类型> 已有配置 = new Dictionary<string, 三才类型>();
        foreach (var 条目 in 配置列表)
        {
            if (!string.IsNullOrEmpty(条目.卦名))
                已有配置[条目.卦名] = 条目.三才;
        }

        // 重新生成列表（确保所有卦象都存在）
        配置列表.Clear();
        foreach (var 卦 in 所有卦)
        {
            三才类型 已有三才 = 三才类型.无;
            已有配置.TryGetValue(卦.Name, out 已有三才);
            配置列表.Add(new 卦象三才条目 { 卦名 = 卦.Name, 三才 = 已有三才 });
        }

        Debug.Log($"已填充 {配置列表.Count} 个卦象，默认三才为“无”，保留了之前的设置");
    }

    // 可选：手动重置所有三才为“无”
    [ContextMenu("重置所有三才为“无”")]
    private void 重置所有三才()
    {
        foreach (var 条目 in 配置列表)
        {
            条目.三才 = 三才类型.无;
        }
        Debug.Log("所有卦象三才已重置为“无”");
    }
}