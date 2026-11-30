/*
 * 需求：挂载在五行属性的 Slider 上，管理该属性的当前值（0~11循环）。
 * 接收药材列表直接传入的药材数据，根据本属性类型提取对应的五行值。
 * 然后经过卦象处理链：地卦方法 → 天卦方法 → 最终增量，再累加到当前值。
 * 若地卦或天卦为空，则跳过对应环节。
 * 
 * 清理：Start 时自动清空天卦和地卦，确保每次打开页面都从空状态开始。
 */

using UnityEngine;
using UnityEngine.UI;
using System;

public class 五行变化量管理 : MonoBehaviour
{
    public enum 五行类型 { 木, 火, 土, 水, 金 }
    [Header("属性类型")]
    public 五行类型 属性类型 = 五行类型.木;

    [Header("当前值（自动循环 0~11）")]
    [SerializeField] private int _当前值 = 0;

    [Header("储存的卦象（用于条件判断）")]
    public string 地卦;   // 卦名，如 "坤"
    public string 天卦;   // 卦名，如 "乾"

    [Header("卦象处理方法（外部赋值优先）")]
    [NonSerialized] public Func<int, int> 地卦处理方法;
    [NonSerialized] public Func<int, int> 天卦处理方法;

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
        // 每次打开页面时清除卦象配置（避免预制体残留）
        地卦 = "";
        天卦 = "";

        slider = GetComponent<Slider>();
        if (slider == null)
        {
            Debug.LogError("五行变化量管理必须挂载在 Slider 组件上");
            return;
        }

        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        当前值 = _当前值;

        // Start 时绑定（但此时卦象已被清空，不会执行）
        尝试绑定天卦方法();
    }

    /// <summary>
    /// 尝试为天卦绑定处理方法（支持“未济”等）
    /// </summary>
    public void 尝试绑定天卦方法()
    {
        if (!string.IsNullOrEmpty(天卦) && 天卦处理方法 == null)
        {
            if (天卦 == "未济")
            {
                if (未济卦效果.实例 != null)
                {
                    天卦处理方法 = 未济卦效果.实例.转换;
                    Debug.Log($"[{属性类型}] 已绑定天卦“未济”转换方法");
                }
                else
                {
                    Debug.LogWarning($"未找到未济卦效果组件，天卦“未济”将无效");
                }
            }
            // 可扩展其他卦象
        }
    }

    public void 增加(int delta)
    {
        当前值 += delta;
    }

    private int 模11(int 值)
    {
        int 结果 = 值 % 12;
        if (结果 < 0) 结果 += 12;
        return 结果;
    }

    private void 更新显示()
    {
        if (slider != null)
        {
            float 进度 = _当前值 / 11f;
            slider.value = Mathf.Clamp01(进度);
        }
    }

    // ----- 直接调用的处理方法 -----
    public void 处理药材(药材数据 药材)
    {
        if (药材 == null) return;

        int 原始增量 = 0;
        switch (属性类型)
        {
            case 五行类型.木: 原始增量 = 药材.木; break;
            case 五行类型.火: 原始增量 = 药材.火; break;
            case 五行类型.土: 原始增量 = 药材.土; break;
            case 五行类型.水: 原始增量 = 药材.水; break;
            case 五行类型.金: 原始增量 = 药材.金; break;
        }
        if (原始增量 == 0) return;

        int 中间量 = 原始增量;
        if (!string.IsNullOrEmpty(地卦) && 地卦处理方法 != null)
        {
            中间量 = 地卦处理方法(原始增量);
            Debug.Log($"[{属性类型}] 地卦({地卦})处理：{原始增量} → {中间量}");
        }

        int 最终增量 = 中间量;
        if (!string.IsNullOrEmpty(天卦) && 天卦处理方法 != null)
        {
            最终增量 = 天卦处理方法(中间量);
            Debug.Log($"[{属性类型}] 天卦({天卦})处理：{中间量} → {最终增量}");
        }

        增加(最终增量);
        Debug.Log($"[{属性类型}] 最终增量 {最终增量}，当前值 {当前值}");
    }

    private void OnDestroy()
    {
        地卦 = "";
        天卦 = "";
    }

    private void OnValidate()
    {
        if (Application.isPlaying && slider != null)
            更新显示();
    }
}