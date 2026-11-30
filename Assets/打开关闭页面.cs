using UnityEngine;
using UnityEngine.UI;

/// <summary>页面基类：打开/关闭按钮，实际切换交给 页面管理器。</summary>
public class UIPage : MonoBehaviour
{
    public Button openButton;
    public Button closeButton;

    [Tooltip("页面名（仅用于调试）")]
    public string 页面名;

    void Awake()
    {
        if (string.IsNullOrEmpty(页面名)) 页面名 = gameObject.name;

        if (openButton != null) openButton.onClick.AddListener(Open);
        if (closeButton != null) closeButton.onClick.AddListener(Close);

        // 注意：这里不再自动 Close()。
        // 页面在场景里默认是隐藏的，初始关闭由 页面管理器 统一处理。
        // 若在这里 Close()，首次打开时 Awake 会把刚激活的页面立刻关掉，表现为按钮“点不动”。
    }

    public void Open()
    {
        if (页面管理器.实例 != null) 页面管理器.实例.打开(this);
        else gameObject.SetActive(true);
    }

    public void Close()
    {
        if (页面管理器.实例 != null) 页面管理器.实例.关闭(this);
        else gameObject.SetActive(false);
    }
}
