using UnityEngine;
using TMPro;

/// <summary>
/// 奇门遁甲排盘结果展示（检查器下拉选择宫位，自动响应数据更新）
/// 从 QimenInputController 直接获取排盘数据
/// 支持手动刷新（Refresh）和事件自动更新
/// </summary>
public class QimenDisplayController : MonoBehaviour
{
    public enum Palace
    {
        坎一 = 0,
        坤二 = 1,
        震三 = 2,
        巽四 = 3,
        中五 = 4,
        乾六 = 5,
        兑七 = 6,
        艮八 = 7,
        离九 = 8
    }

    [Header("数据源（自动查找场景中的 QimenInputController）")]
    [SerializeField] private QimenInputController inputController;

    [Header("宫位选择（检查器下拉）")]
    [SerializeField] private Palace selectedPalace = Palace.坎一;

    [Header("显示文本框（拖拽绑定）")]
    public TextMeshProUGUI palaceNameText;
    public TextMeshProUGUI baGuaText;
    public TextMeshProUGUI diZhiText;
    public TextMeshProUGUI earthStemText;
    public TextMeshProUGUI skyStemText;
    public TextMeshProUGUI starText;
    public TextMeshProUGUI doorText;
    public TextMeshProUGUI godText;
    public TextMeshProUGUI jiGongInfoText;

    private void Awake()
    {
        if (inputController == null)
            inputController = FindObjectOfType<QimenInputController>();
    }

    private void OnEnable()
    {
        // 订阅数据更新事件
        if (inputController != null)
            QimenInputController.OnPanUpdated += OnPanUpdated;

        // 立即刷新一次
        UpdateDisplay((int)selectedPalace);
    }

    private void OnDisable()
    {
        QimenInputController.OnPanUpdated -= OnPanUpdated;
    }

    private void OnPanUpdated()
    {
        // 数据更新事件回调
        UpdateDisplay((int)selectedPalace);
    }

    // 在编辑器中改变枚举值时实时刷新（仅编辑模式）
    private void OnValidate()
    {
        if (Application.isPlaying) return;
        UpdateDisplay((int)selectedPalace);
    }

    /// <summary>
    /// 公开刷新方法，供外部调用（如 InputController 主动调用）
    /// </summary>
    public void Refresh()
    {
        UpdateDisplay((int)selectedPalace);
    }

    public void UpdateDisplay(int palaceIndex)
    {
        // 如果 inputController 为空，再次尝试查找
        if (inputController == null)
            inputController = FindObjectOfType<QimenInputController>();

        var pan = inputController != null ? inputController.CurrentPan : null;
        if (pan == null || pan.Palaces == null || pan.Palaces.Count == 0)
        {
            SetAllTexts("无");
            return;
        }

        if (palaceIndex < 0 || palaceIndex >= pan.Palaces.Count) return;

        var info = pan.Palaces[palaceIndex];

        if (palaceNameText) palaceNameText.text = info.Name;
        if (baGuaText) baGuaText.text = info.BaGua;
        if (diZhiText) diZhiText.text = info.DiZhi;
        if (earthStemText) earthStemText.text = info.EarthStem;
        if (skyStemText) skyStemText.text = info.SkyStem;
        if (starText) starText.text = info.Star;
        if (doorText) doorText.text = info.Door;
        if (godText) godText.text = info.God;

        if (jiGongInfoText != null)
        {
            if (palaceIndex == 4)
            {
                var kunInfo = pan.Palaces[1];
                jiGongInfoText.text = $"【中五寄坤】\n坤二宫：地盘[{kunInfo.EarthStem}] 天盘[{kunInfo.SkyStem}] 星[{kunInfo.Star}] 门[{kunInfo.Door}] 神[{kunInfo.God}]";
            }
            else
            {
                jiGongInfoText.text = "";
            }
        }
    }

    private void SetAllTexts(string msg)
    {
        if (palaceNameText) palaceNameText.text = msg;
        if (baGuaText) baGuaText.text = msg;
        if (diZhiText) diZhiText.text = msg;
        if (earthStemText) earthStemText.text = msg;
        if (skyStemText) skyStemText.text = msg;
        if (starText) starText.text = msg;
        if (doorText) doorText.text = msg;
        if (godText) godText.text = msg;
        if (jiGongInfoText) jiGongInfoText.text = "";
    }
}