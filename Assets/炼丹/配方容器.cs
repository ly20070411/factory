/*
 * 需求：挂载在炼丹页面的空物体上，用于存储当前选中的配方数据。
 */

using UnityEngine;

/// <summary>
/// 配方容器：挂载在炼丹页面空物体上，存储当前配方数据
/// </summary>
public class 配方容器 : MonoBehaviour
{
    public static 配方容器 实例 { get; private set; }

    [Header("当前存储的配方（只读）")]
    [SerializeField] private 配方数据 当前配方;

    void Awake()
    {
        if (实例 != null && 实例 != this)
        {
            Destroy(gameObject);
            return;
        }
        实例 = this;
    }

    /// <summary>
    /// 设置当前配方
    /// </summary>
    public void 设置当前配方(配方数据 配方)
    {
        当前配方 = 配方;
        Debug.Log($"配方容器已存储：{(配方 != null ? 配方.配方名称 : "null")}");
    }

    /// <summary>
    /// 获取当前配方（只读）
    /// </summary>
    public 配方数据 获取当前配方()
    {
        return 当前配方;
    }

    /// <summary>
    /// 清空当前配方
    /// </summary>
    public void 清空当前配方()
    {
        当前配方 = null;
        Debug.Log("配方容器已清空");
    }

    // 编辑器中显示当前配方名称
    private void OnValidate()
    {
        if (当前配方 != null)
            gameObject.name = $"配方容器-{当前配方.配方名称}";
        else
            gameObject.name = "配方容器-空";
    }
}