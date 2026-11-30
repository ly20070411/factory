/*
 * 需求：挂载在五行属性条（Slider）上，点击时将丹液列表中选中的卦自动添加到该属性条对应位置。
 * 规则：根据卦象的 三才 属性（天 → 天卦，地 → 地卦，其他忽略）。
 * 需要同时挂载 五行变化量管理 组件。
 * 使用 IPointerClickHandler 避免与 Slider 组件冲突。
 */

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class 属性条点击加入卦象 : MonoBehaviour, IPointerClickHandler
{
    private 五行变化量管理 五行管理;

    void Start()
    {
        五行管理 = GetComponent<五行变化量管理>();
        if (五行管理 == null)
        {
            Debug.LogError("属性条点击加入卦象需要与 五行变化量管理 挂载在同一物体上");
            return;
        }

        Image img = GetComponent<Image>();
        if (img != null)
            img.raycastTarget = true;
        else
            Debug.LogWarning("Slider 上没有 Image 组件，点击可能无法生效");
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        点击处理();
    }

    private void 点击处理()
    {
        GuaData 选中卦 = 丹液列表管理器.当前选中的卦;
        if (选中卦 == null)
        {
            Debug.Log("请先在丹液列表中选择一个卦象");
            return;
        }

        // 根据三才属性决定写入天卦或地卦
        switch (选中卦.三才)
        {
            case 三才类型.天:
                五行管理.天卦 = 选中卦.Name;
                // ★ 设置后立即尝试绑定处理方法
                五行管理.尝试绑定天卦方法();
                Debug.Log($"已设置 {五行管理.属性类型} 的天卦为：{选中卦.Name}");
                break;

            case 三才类型.地:
                五行管理.地卦 = 选中卦.Name;
                Debug.Log($"已设置 {五行管理.属性类型} 的地卦为：{选中卦.Name}");
                // 地卦暂无默认效果，可根据需要扩展
                break;

            default:
                Debug.Log($"卦象 {选中卦.Name} 的三才为 {选中卦.三才}（仅天、地可配置），未添加");
                break;
        }
    }
}