using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

/// <summary>
/// 数量调整器：管理一个整数数值，支持加减按钮和手动输入。
/// 数值变化时触发事件，供外部监听。
/// </summary>
public class 数量调整器 : MonoBehaviour
{
    [Header("UI 组件")]
    public Button 加按钮;
    public Button 减按钮;
    public TMP_InputField 数量输入框;

    [Header("参数")]
    public int 最小值 = 0;
    public int 最大值 = 999;
    public int 默认值 = 1;
    public int 步长 = 1;

    [Header("当前数值（只读）")]
    [SerializeField] private int _当前数值 = 1;

    // 数值变化事件
    public event Action<int> 数值变化事件;

    public int 当前数值
    {
        get => _当前数值;
        private set
        {
            int 新值 = Mathf.Clamp(value, 最小值, 最大值);
            if (_当前数值 != 新值)
            {
                _当前数值 = 新值;
                更新显示();
                数值变化事件?.Invoke(_当前数值);
            }
        }
    }

    void Awake()
    {
        // 绑定按钮事件
        if (加按钮 != null) 加按钮.onClick.AddListener(增加);
        if (减按钮 != null) 减按钮.onClick.AddListener(减少);

        // 绑定输入框事件
        if (数量输入框 != null)
        {
            数量输入框.onValueChanged.AddListener(输入框值变化);
            数量输入框.onValidateInput += 过滤输入;
        }

        // 初始化数值
        当前数值 = 默认值;
    }

    void OnDestroy()
    {
        // 移除事件监听（防止内存泄漏）
        if (加按钮 != null) 加按钮.onClick.RemoveListener(增加);
        if (减按钮 != null) 减按钮.onClick.RemoveListener(减少);
        if (数量输入框 != null)
        {
            数量输入框.onValueChanged.RemoveListener(输入框值变化);
            数量输入框.onValidateInput -= 过滤输入;
        }
    }

    public void 增加()
    {
        当前数值 += 步长;
    }

    public void 减少()
    {
        当前数值 -= 步长;
    }

    public void 设置数值(int 新值)
    {
        当前数值 = 新值;
    }

    private void 输入框值变化(string 文本)
    {
        // 如果输入为空，设为0或最小值
        if (string.IsNullOrEmpty(文本))
        {
            当前数值 = 最小值;
            return;
        }

        // 尝试解析
        if (int.TryParse(文本, out int 解析值))
        {
            当前数值 = 解析值;
        }
        else
        {
            // 如果解析失败，恢复为当前数值的显示
            更新显示();
        }
    }

    private char 过滤输入(string 文本, int 字符索引, char 待输入字符)
    {
        // 只允许数字和退格等控制字符
        if (!char.IsDigit(待输入字符) && 待输入字符 != '\b')
            return '\0'; // 阻止输入

        // 检查输入后是否会产生负数（若当前文本为空且输入负号，但此处不允许负号）
        // 由于我们只允许数字，所以不会输入负号
        return 待输入字符;
    }

    private void 更新显示()
    {
        if (数量输入框 != null)
        {
            // 避免触发 onValueChanged 循环
            数量输入框.onValueChanged.RemoveListener(输入框值变化);
            数量输入框.text = _当前数值.ToString();
            数量输入框.onValueChanged.AddListener(输入框值变化);
        }
    }
}