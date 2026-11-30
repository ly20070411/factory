using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 卦象效果配置：在Inspector中为每个卦象配置UnityEvent，运行时自动绑定到GuaData的卦象效果委托。
/// 可以像Button的OnClick一样拖拽任意对象的方法绑定。
/// </summary>
public class 卦象效果配置 : MonoBehaviour
{
    [System.Serializable]
    public class 卦象效果条目
    {
        public string 卦名;           // 如 "乾"
        public UnityEvent 效果事件;   // 可挂载任意方法（无参无返回值）
    }

    [Header("卦象效果配置列表（自动生成，可编辑）")]
    public List<卦象效果条目> 配置列表 = new List<卦象效果条目>();

    void Start()
    {
        应用配置();
    }

    /// <summary>
    /// 将配置中的UnityEvent绑定到卦象的委托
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
                // 将UnityEvent包装为Action，调用时触发事件
                卦.卦象效果 = () => 条目.效果事件.Invoke();
                //Debug.Log($"已绑定 {条目.卦名} 的效果事件");
            }
            else
            {
                Debug.LogWarning($"未找到卦象：{条目.卦名}");
            }
        }
    }

#if UNITY_EDITOR
    // 编辑器下自动填充所有卦象（默认事件为空），确保列表完整
    private void OnValidate()
    {
        if (配置列表.Count != 64)
        {
            填充所有卦象();
            EditorUtility.SetDirty(this);
        }
    }

    [ContextMenu("填充所有卦象")]
    private void 填充所有卦象()
    {
        var 所有卦 = GuaLibrary.GetAll();
        if (所有卦 == null || 所有卦.Count == 0)
        {
            Debug.LogWarning("卦象库未加载，请确保 GuaLibrary 已初始化");
            return;
        }

        // 保留已有的事件
        Dictionary<string, UnityEvent> 已有事件 = new Dictionary<string, UnityEvent>();
        foreach (var 条目 in 配置列表)
        {
            if (!string.IsNullOrEmpty(条目.卦名))
                已有事件[条目.卦名] = 条目.效果事件;
        }

        配置列表.Clear();
        foreach (var 卦 in 所有卦)
        {
            UnityEvent 已有 = null;
            已有事件.TryGetValue(卦.Name, out 已有);
            配置列表.Add(new 卦象效果条目
            {
                卦名 = 卦.Name,
                效果事件 = 已有 ?? new UnityEvent()
            });
        }
        Debug.Log($"已填充 {配置列表.Count} 个卦象，保留了已有的事件配置");
    }
#endif
}