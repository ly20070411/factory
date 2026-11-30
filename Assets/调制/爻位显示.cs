using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 根据指定的爻位值切换 Image 显示
/// 爻位值 0=阴爻, 1=阳爻, 2=无爻位
/// </summary>
public class 爻位显示 : MonoBehaviour
{
    // 爻位枚举
    public enum 爻位类型
    {
        初爻,
        二爻,
        三爻,
        四爻,
        五爻,
        上爻
    }

    [Header("监控的爻位")]
    public 爻位类型 爻位 = 爻位类型.初爻;

    [Header("图像资源")]
    public Sprite 阳爻图;
    public Sprite 阴爻图;
    public Sprite 无爻位图;   // 新增：值为2时显示的图片

    private Image 图像组件;
    private int 上次值 = -1;   // 用于检测变化，减少不必要的赋值

    void Start()
    {
        图像组件 = GetComponent<Image>();
        if (图像组件 == null)
        {
            Debug.LogError($"对象 {gameObject.name} 没有 Image 组件，脚本将禁用");
            enabled = false;
            return;
        }
        // 初始更新
        更新显示();
    }

    void Update()
    {
        // 获取当前爻位值
        int 当前值 = 获取当前爻值();
        // 只有变化时才更新，提高性能
        if (当前值 != 上次值)
        {
            上次值 = 当前值;
            更新显示(当前值);
        }
    }

    /// <summary>
    /// 根据枚举获取对应的静态变量值
    /// </summary>
    private int 获取当前爻值()
    {
        switch (爻位)
        {
            case 爻位类型.初爻: return 调制管理.初爻;
            case 爻位类型.二爻: return 调制管理.二爻;
            case 爻位类型.三爻: return 调制管理.三爻;
            case 爻位类型.四爻: return 调制管理.四爻;
            case 爻位类型.五爻: return 调制管理.五爻;
            case 爻位类型.上爻: return 调制管理.上爻;
            default: return 2; // 默认无爻位
        }
    }

    /// <summary>
    /// 根据指定的值刷新显示（内部调用）
    /// </summary>
    private void 更新显示(int 值)
    {
        switch (值)
        {
            case 0: // 阴爻
                图像组件.sprite = 阴爻图;
                图像组件.enabled = true;
                break;

            case 1: // 阳爻
                图像组件.sprite = 阳爻图;
                图像组件.enabled = true;
                break;

            case 2: // 无爻位
                if (无爻位图 != null)
                    图像组件.sprite = 无爻位图;
                else
                    Debug.LogWarning($"{gameObject.name} 未设置无爻位图，将隐藏图像");
                图像组件.enabled = true;   // 确保显示（即使 sprite 为 null，也会显示空白）
                break;

            default:
                图像组件.enabled = false;
                Debug.LogWarning($"未知爻值：{值}，已隐藏图像");
                break;
        }
    }

    // 可选的公共方法，用于外部强制刷新（比如值被修改后手动触发）
    public void 强制刷新()
    {
        上次值 = -1; // 强制触发更新
        更新显示();
    }

    private void 更新显示()
    {
        更新显示(获取当前爻值());
    }
}