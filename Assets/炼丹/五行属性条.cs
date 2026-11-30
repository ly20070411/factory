/*
 * 需求：挂载在五行属性的 Slider 上，管理单个五行属性的值。
 * 值范围 0~11，采用模11循环（即 11+1 → 0，0-1 → 11）。
 * 自动更新 Slider 进度（0~11 映射到 0~1）。
 * 提供加减方法和属性访问。
 */

using UnityEngine;
using UnityEngine.UI;

public class 五行属性条 : MonoBehaviour
{
    [Header("五行类型（仅用于标识）")]
    public string 属性名称 = "木";   // 可自定义，也可用枚举

    [Header("当前值（自动循环 0~11）")]
    [SerializeField] private int _当前值 = 0;

    private Slider slider;

    public int 当前值
    {
        get => _当前值;
        set
        {
            _当前值 = 模11(value);
            更新显示();
        }
    }

    void Start()
    {
        slider = GetComponent<Slider>();
        if (slider == null)
        {
            Debug.LogError("五行属性条必须挂载在 Slider 组件上");
            return;
        }

        // 设置 Slider 范围 0~1，用于表示进度
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;

        // 初始化显示
        当前值 = _当前值;   // 触发更新
    }

    /// <summary>
    /// 增加指定数值（可为负），自动循环
    /// </summary>
    public void 增加(int delta)
    {
        当前值 += delta;
    }

    /// <summary>
    /// 将数值限制在 0~11 循环
    /// </summary>
    private int 模11(int 值)
    {
        int 结果 = 值 % 12;
        if (结果 < 0) 结果 += 12;
        return 结果;
    }

    /// <summary>
    /// 更新 Slider 的显示
    /// </summary>
    private void 更新显示()
    {
        if (slider != null)
        {
            float 进度 = _当前值 / 11f;
            slider.value = Mathf.Clamp01(进度);
        }
    }

    // 可选：在 Inspector 中修改值时自动刷新
    private void OnValidate()
    {
        if (Application.isPlaying && slider != null)
            更新显示();
    }
}