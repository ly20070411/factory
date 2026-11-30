/*
 * 需求：专门承载“未济卦”的数值转换方法，供五行变化量管理调用。
 * 挂载在炼丹页面或其他常驻物体上。
 */

using UnityEngine;

public class 未济卦效果 : MonoBehaviour
{
    // 单例简化查找
    public static 未济卦效果 实例 { get; private set; }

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
    /// 未济卦的转换方法：正值归零，负值不变。
    /// </summary>
    public int 转换(int 输入值)
    {
        return 输入值 > 0 ? 0 : 输入值;
    }
}