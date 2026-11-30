using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 九宫丹炉：3×3×1 的长方体阵列，每格可为空、阴、阳。
/// 整块药材落入时逐格作用：空格被赋予药材属性；与药材同属性者反转；异属性不变。
/// </summary>
[DisallowMultipleComponent]
public class 阴阳棋盘 : MonoBehaviour
{
    public 阴阳格子[] 格子 = new 阴阳格子[9];
    public Material 空材质;
    public Material 阴材质;
    public Material 阳材质;

    [Tooltip("预测会发生变化格子的高亮色")]
    public Color 变化高亮色 = new Color(0.45f, 0.95f, 0.85f, 1f);
    public float 高亮强度 = 0.85f;

    /// <summary>盘面或通关状态发生变化。</summary>
    public event Action 状态变化;
    /// <summary>盘面恰好等于目标。</summary>
    public event Action 通关;

    readonly 阴阳属性[] 状态 = new 阴阳属性[9];
    readonly 阴阳属性[] 初始状态 = new 阴阳属性[9];
    readonly 阴阳属性[] 目标状态 = new 阴阳属性[9];
    readonly Stack<阴阳属性[]> 历史 = new Stack<阴阳属性[]>();

    public bool 已通关 { get; private set; }
    public int 步数 { get; private set; }
    public int 当前关序号 { get; private set; }

    public 阴阳属性 读格(int 序)
    {
        if (序 < 0 || 序 > 8) return 阴阳属性.空;
        return 状态[序];
    }

    public 阴阳属性 目标格(int 序)
    {
        if (序 < 0 || 序 > 8) return 阴阳属性.空;
        return 目标状态[序];
    }

    public void 载入关卡(阴阳关卡数据 关卡, int 关序号)
    {
        当前关序号 = 关序号;
        for (int i = 0; i < 9; i++)
        {
            初始状态[i] = 关卡 != null ? 关卡.初始(i) : 阴阳属性.空;
            目标状态[i] = 关卡 != null ? 关卡.目标(i) : 阴阳属性.空;
            状态[i] = 初始状态[i];
        }
        历史.Clear();
        步数 = 0;
        已通关 = false;
        刷新();
        状态变化?.Invoke();
    }

    public void 重置()
    {
        for (int i = 0; i < 9; i++) 状态[i] = 初始状态[i];
        历史.Clear();
        步数 = 0;
        已通关 = false;
        刷新();
        状态变化?.Invoke();
    }

    public void 撤销()
    {
        if (历史.Count == 0) return;
        阴阳属性[] 上一步 = 历史.Pop();
        for (int i = 0; i < 9; i++) 状态[i] = 上一步[i];
        步数 = Mathf.Max(0, 步数 - 1);
        已通关 = false;
        刷新();
        状态变化?.Invoke();
    }

    /// <summary>整块药材落入时会发生变化的格子序号（空格被赋予、同属性反转）。</summary>
    public int[] 预测变化(阴阳药材图案 药材)
    {
        List<int> 结果 = new List<int>();
        if (药材 == null) return 结果.ToArray();

        for (int i = 0; i < 9; i++)
        {
            阴阳属性 药 = 药材.取(i);
            if (药 == 阴阳属性.空) continue;
            if (状态[i] == 阴阳属性.空 || 状态[i] == 药) 结果.Add(i);
        }
        return 结果.ToArray();
    }

    /// <summary>拖拽时高亮将要变化的格子。</summary>
    public void 显示预测(阴阳药材图案 药材)
    {
        刷新(预测变化(药材));
    }

    public void 清除预测()
    {
        刷新();
    }

    /// <summary>落药：药材整块作用于九宫，返回是否真的改变了盘面。</summary>
    public bool 落药(阴阳药材图案 药材)
    {
        if (药材 == null || 已通关) return false;

        int[] 变化 = 预测变化(药材);
        if (变化.Length == 0) return false;

        阴阳属性[] 之前 = (阴阳属性[])状态.Clone();
        for (int i = 0; i < 变化.Length; i++)
        {
            int 位 = 变化[i];
            阴阳属性 药 = 药材.取(位);
            if (状态[位] == 阴阳属性.空) 状态[位] = 药;
            else 状态[位] = 阴阳工具.反转(状态[位]);
        }

        历史.Push(之前);
        步数++;
        刷新();

        if (判定通关())
        {
            已通关 = true;
            通关?.Invoke();
        }
        状态变化?.Invoke();
        return true;
    }

    bool 判定通关()
    {
        for (int i = 0; i < 9; i++)
        {
            if (状态[i] != 目标状态[i]) return false;
        }
        return true;
    }

    void 刷新()
    {
        刷新(null);
    }

    void 刷新(int[] 高亮格)
    {
        for (int i = 0; i < 9; i++)
        {
            if (格子 == null || i >= 格子.Length || 格子[i] == null) continue;

            bool 高亮 = false;
            if (高亮格 != null)
            {
                for (int k = 0; k < 高亮格.Length; k++)
                {
                    if (高亮格[k] == i)
                    {
                        高亮 = true;
                        break;
                    }
                }
            }

            Material 材质 = 空材质;
            if (状态[i] == 阴阳属性.阴) 材质 = 阴材质;
            else if (状态[i] == 阴阳属性.阳) 材质 = 阳材质;

            Color 光 = 高亮 ? 变化高亮色 * 高亮强度 : Color.black;
            格子[i].显示(状态[i], 材质, 光);
        }
    }

    /// <summary>屏幕上某点指向的丹格序号，未指到返回 -1。</summary>
    public int 悬停格(Vector2 屏幕点)
    {
        Camera 相机 = Camera.main;
        if (相机 == null) return -1;

        Ray 射线 = 相机.ScreenPointToRay(屏幕点);
        RaycastHit 命中;
        if (!Physics.Raycast(射线, out 命中, 300f)) return -1;

        阴阳格子 格 = 命中.collider.GetComponent<阴阳格子>();
        if (格 == null) 格 = 命中.collider.GetComponentInParent<阴阳格子>();
        return 格 != null ? 格.序号 : -1;
    }
}
