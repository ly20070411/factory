using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 页面管理器：同一时间只显示一个页面；默认页面为「菜单页面」，关闭子页面会回到菜单。
/// 支持 ESC 关闭当前页。
/// </summary>
public class 页面管理器 : MonoBehaviour
{
    public static 页面管理器 实例 { get; private set; }

    /// <summary>场景加载后要自动打开的页面名（例如炼丹后回市场）。</summary>
    public static string 启动后打开页面;

    public List<UIPage> 页面列表 = new List<UIPage>();
    public UIPage 当前页面;
    public UIPage 默认页面;
    public bool 允许ESC关闭 = true;

    void Awake()
    {
        实例 = this;
        收集页面();
        关闭全部();
        if (默认页面 != null) 打开(默认页面);

        if (!string.IsNullOrEmpty(启动后打开页面))
        {
            UIPage 页 = 按名查找(启动后打开页面);
            if (页 != null) 打开(页);
            启动后打开页面 = null;
        }
    }

    UIPage 按名查找(string 名)
    {
        for (int i = 0; i < 页面列表.Count; i++)
        {
            UIPage 页 = 页面列表[i];
            if (页 == null) continue;
            if (页.页面名 == 名 || 页.gameObject.name == 名) return 页;
        }
        return null;
    }

    void OnDestroy()
    {
        if (实例 == this) 实例 = null;
    }

    public void 收集页面()
    {
        页面列表.Clear();
        UIPage[] 所有 = GetComponentsInChildren<UIPage>(true);
        for (int i = 0; i < 所有.Length; i++)
        {
            if (所有[i] != null) 页面列表.Add(所有[i]);
        }
    }

    public void 打开(UIPage 目标)
    {
        if (目标 == null) return;
        if (当前页面 == 目标 && 目标.gameObject.activeSelf) return;

        for (int i = 0; i < 页面列表.Count; i++)
        {
            UIPage 页 = 页面列表[i];
            if (页 != null && 页 != 目标) 页.gameObject.SetActive(false);
        }

        目标.gameObject.SetActive(true);
        当前页面 = 目标;
    }

    public void 关闭(UIPage 目标)
    {
        if (目标 == null) return;
        if (默认页面 != null && 目标 == 默认页面) return; // 菜单常驻，不关闭

        目标.gameObject.SetActive(false);
        if (当前页面 == 目标) 当前页面 = null;

        if (默认页面 != null) 打开(默认页面);
    }

    public void 关闭全部()
    {
        for (int i = 0; i < 页面列表.Count; i++)
        {
            UIPage 页 = 页面列表[i];
            if (页 != null && 页 != 默认页面) 页.gameObject.SetActive(false);
        }

        当前页面 = null;
        if (默认页面 != null)
        {
            默认页面.gameObject.SetActive(true);
            当前页面 = 默认页面;
        }
    }

    void Update()
    {
        if (!允许ESC关闭) return;
        if (当前页面 == null) return;
        if (默认页面 != null && 当前页面 == 默认页面) return;

        if (Input.GetKeyDown(KeyCode.Escape)) 关闭(当前页面);
    }
}
