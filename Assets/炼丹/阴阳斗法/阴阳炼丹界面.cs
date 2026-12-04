using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 炼丹场景主控：目标丹图、关卡流程、药材拖拽与落药反馈。
/// </summary>
public class 阴阳炼丹界面 : MonoBehaviour
{
    public 阴阳棋盘 棋盘;

    [Tooltip("拖拽与落药的视觉表现，留空自动查找")]
    public 丹炉特效 特效;

    public List<阴阳关卡数据> 关卡列表 = new List<阴阳关卡数据>();
    public List<阴阳药材卡> 药材卡列表 = new List<阴阳药材卡>();

    public RectTransform 目标宫格容器;
    public List<Image> 目标格图片 = new List<Image>();
    public List<Text> 目标格文字 = new List<Text>();

    public Text 关卡标题;
    public Text 副标题;
    public Text 状态文字;

    public GameObject 通关面板;
    public Button 下一关按钮;
    public Button 重置按钮;
    public Button 撤销按钮;
    public Button 返回按钮;

    public Font 字体;
    public string 返回场景路径 = "Assets/using UnityEngine;.unity";

    public int 当前关卡 { get; private set; }

    string 成丹说明 = "成丹！阴阳相济，九转丹成。";

    public Text 订单文本;
    public Button 炼丹按钮;
    public Button 回市场按钮;
    丹药数据 当前丹药;
    阴阳关卡数据 当前关卡数据;
    bool 已炼制;

    GameObject 幽灵;
    public RectTransform 幽灵框; // 供特效做吸附缩放与拖尾排序
    readonly List<Image> 幽灵格 = new List<Image>();
    阴阳药材图案 当前药材;
    int 悬停格 = -1;
    bool 拖拽进行中;

    void Start()
    {
        if (棋盘 == null) 棋盘 = FindObjectOfType<阴阳棋盘>();
        if (棋盘 != null)
        {
            棋盘.状态变化 += 刷新状态;
            棋盘.通关 += 处理通关;
        }

        if (特效 == null) 特效 = FindObjectOfType<丹炉特效>();

        连接按钮(重置按钮, 重置关卡);
        连接按钮(撤销按钮, 撤销一步);
        连接按钮(下一关按钮, 返回主界面);
        连接按钮(返回按钮, 返回主界面);
        连接按钮(炼丹按钮, 炼制);
        连接按钮(回市场按钮, 回市场);
        if (回市场按钮 != null) 回市场按钮.gameObject.SetActive(false);
        已炼制 = false;
        if (炼丹按钮 != null) 炼丹按钮.interactable = false;

        构建目标格();

        if (药材卡列表 != null)
        {
            for (int i = 0; i < 药材卡列表.Count; i++)
            {
                阴阳药材卡 卡 = 药材卡列表[i];
                if (卡 == null) continue;
                卡.界面 = this;
                卡.字体 = 字体;
                卡.构建();
            }
        }

        if (通关面板 != null) 通关面板.SetActive(false);

        订单服务.确保加载();
        当前丹药 = 订单服务.当前丹药;
        if (当前丹药 == null && 订单服务.全部丹药 != null && 订单服务.全部丹药.Length > 0)
            当前丹药 = 订单服务.全部丹药[0];

        载入丹药(当前丹药);
        更新订单文本();
    }

    void 连接按钮(Button 按钮, UnityEngine.Events.UnityAction 动作)
    {
        if (按钮 == null) return;
        按钮.onClick.RemoveAllListeners();
        按钮.onClick.AddListener(动作);
    }

    /// <summary>生成目标丹图的 9 个格子（若已存在则重建）。</summary>
    public void 构建目标格()
    {
        if (目标宫格容器 == null) return;

        目标格图片.Clear();
        目标格文字.Clear();

        for (int i = 目标宫格容器.childCount - 1; i >= 0; i--)
        {
            GameObject 旧 = 目标宫格容器.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(旧);
            else DestroyImmediate(旧);
        }

        for (int i = 0; i < 9; i++)
        {
            GameObject 格 = new GameObject("目标格" + i, typeof(RectTransform), typeof(Image));
            格.transform.SetParent(目标宫格容器, false);
            Image 图 = 格.GetComponent<Image>();
            图.color = 阴阳工具.主色(阴阳属性.阴);
            图.raycastTarget = false;

            GameObject 字物 = new GameObject("字", typeof(RectTransform), typeof(Text));
            字物.transform.SetParent(格.transform, false);
            Text 字 = 字物.GetComponent<Text>();
            字.font = 字体;
            字.fontSize = 40;
            字.alignment = TextAnchor.MiddleCenter;
            字.raycastTarget = false;
            RectTransform 字框 = 字物.GetComponent<RectTransform>();
            字框.anchorMin = Vector2.zero;
            字框.anchorMax = Vector2.one;
            字框.offsetMin = Vector2.zero;
            字框.offsetMax = Vector2.zero;

            目标格图片.Add(图);
            目标格文字.Add(字);
        }
    }

    public void 载入丹药(丹药数据 丹)
    {
        if (丹 == null)
        {
            载入关卡(new 阴阳关卡数据 { 名称 = "自由炼丹", 初始九宫 = new int[9], 目标九宫 = new int[9] });
            return;
        }

        载入关卡(new 阴阳关卡数据 { 名称 = 丹.丹药名称, 初始九宫 = new int[9], 目标九宫 = 丹.目标九宫 });
    }

    public void 载入关卡(阴阳关卡数据 关)
    {
        if (关 == null) return;

        当前关卡数据 = 关;
        已炼制 = false;
        if (炼丹按钮 != null) 炼丹按钮.interactable = false;
        if (回市场按钮 != null) 回市场按钮.gameObject.SetActive(false);

        if (棋盘 != null) 棋盘.载入关卡(关, 0);
        if (关卡标题 != null) 关卡标题.text = 关.名称;
        if (副标题 != null) 副标题.text = 当前丹药 != null ? "丹药：" + 当前丹药.丹药名称 : "自由炼丹";
        if (通关面板 != null) 通关面板.SetActive(false);

        刷新目标(关);
        刷新状态();
    }

    void 刷新目标(阴阳关卡数据 关)
    {
        for (int i = 0; i < 9 && i < 目标格图片.Count; i++)
        {
            阴阳属性 值 = 关.目标(i);
            目标格图片[i].color = 阴阳工具.主色(值);
            if (i < 目标格文字.Count && 目标格文字[i] != null)
            {
                目标格文字[i].text = 阴阳工具.名称(值);
                目标格文字[i].color = 阴阳工具.字色(值);
            }
        }
    }

    void 刷新状态()
    {
        if (状态文字 == null || 棋盘 == null) return;

        if (棋盘.已通关)
        {
            状态文字.text = 成丹说明;
            return;
        }

        string 名 = 当前关卡数据 != null ? 当前关卡数据.名称 : "炼丹";
        状态文字.text = 名 + " · 步数 " + 棋盘.步数 +
                        " · 空格可被赋属性（同属性相叠则反转，异属性不变）";
    }

    void 处理通关()
    {
        成丹说明 = "丹图已成 · 点「炼丹」完成炼制";
        if (状态文字 != null) 状态文字.text = 成丹说明;
        if (炼丹按钮 != null) 炼丹按钮.interactable = !已炼制;
        if (特效 != null) 特效.通关();
    }

    void 更新订单文本()
    {
        if (订单文本 == null) return;

        订单单 单 = 订单服务.当前订单;
        string 丹名 = 当前丹药 != null ? 当前丹药.丹药名称 : "（未选丹药）";
        string 所需 = 当前丹药 != null ? 当前丹药.药材文本() : "—";

        if (单 == null)
        {
            订单文本.text = "丹药：" + 丹名 + " · 所需药材：" + 所需;
            return;
        }

        订单文本.text = "订单：" + 单.名称 + " · 丹药：" + 丹名 +
                        " · 所需药材：" + 所需 + " · 奖励 " + 单.奖励 + " 钱";
    }

    /// <summary>点击「炼丹」：校验并消耗药材，产出丹药并入库。</summary>
    public void 炼制()
    {
        if (棋盘 == null || !棋盘.已通关) return;
        if (已炼制) return;

        if (当前丹药 == null)
        {
            if (状态文字 != null) 状态文字.text = "没有丹药数据，无法炼制。";
            return;
        }

        for (int i = 0; i < 当前丹药.所需药材.Count; i++)
        {
            var 条 = 当前丹药.所需药材[i];
            if (条 == null || 条.药材 == null || 条.数量 <= 0) continue;
            int 现有 = 游戏存档.获取数量(条.药材.药材名称, 游戏存档.药材类型);
            if (现有 < 条.数量)
            {
                if (状态文字 != null)
                    状态文字.text = "药材不足：「" + 条.药材.药材名称 + "」需要 " + 条.数量 + "，现有 " + 现有;
                return;
            }
        }

        for (int i = 0; i < 当前丹药.所需药材.Count; i++)
        {
            var 条 = 当前丹药.所需药材[i];
            if (条 == null || 条.药材 == null || 条.数量 <= 0) continue;
            游戏存档.移除(条.药材.药材名称, 游戏存档.药材类型, 条.数量);
        }

        游戏存档.添加(当前丹药.丹药名称, 游戏存档.丹药类型, 1, true, 0);

        已炼制 = true;
        if (炼丹按钮 != null) 炼丹按钮.interactable = false;
        if (回市场按钮 != null) 回市场按钮.gameObject.SetActive(true);

        成丹说明 = "炼制完成：「" + 当前丹药.丹药名称 + "」已入库 · 可回市场提交";
        if (状态文字 != null) 状态文字.text = 成丹说明;
    }

    public void 回市场()
    {
        订单服务.回市场();
    }

    public void 重置关卡()
    {
        if (棋盘 != null) 棋盘.重置();
    }

    public void 撤销一步()
    {
        if (棋盘 != null) 棋盘.撤销();
    }

    public void 下一关()
    {
        回市场();
    }

    public void 返回主界面()
    {
        int 索引 = SceneUtility.GetBuildIndexByScenePath(返回场景路径);
        if (索引 >= 0) SceneManager.LoadScene(索引);
        else Debug.LogError("主场景未加入 Build Settings：" + 返回场景路径);
    }

    // ---------- 拖拽 ----------

    public void 开始拖拽(阴阳药材卡 卡, PointerEventData 事件)
    {
        if (卡 == null || 棋盘 == null) return;
        if (通关面板 != null && 通关面板.activeSelf) return;

        当前药材 = 卡.药材;
        拖拽进行中 = true;
        创建幽灵(当前药材);
        移动幽灵(事件.position);
        悬停格 = 棋盘.悬停格(事件.position);
        预览();
        if (特效 != null) 特效.拖拽开始(当前药材, 事件.position);
    }

    public void 拖拽中(PointerEventData 事件)
    {
        if (!拖拽进行中 || 棋盘 == null) return;
        悬停格 = 棋盘.悬停格(事件.position);
        移动幽灵(事件.position);
        预览();
        if (特效 != null) 特效.拖拽移动(事件.position, 悬停格 >= 0);
    }

    public void 结束拖拽(PointerEventData 事件)
    {
        if (!拖拽进行中) return;
        拖拽进行中 = false;

        int 格 = 棋盘 != null ? 棋盘.悬停格(事件.position) : -1;

        if (幽灵 != null) 幽灵.SetActive(false);
        if (棋盘 != null) 棋盘.清除预测();

        if (当前药材 != null && 棋盘 != null && 格 >= 0)
        {
            int[] 反转 = 棋盘.预测变化(当前药材);
            bool 成功 = 棋盘.落药(当前药材);
            if (特效 != null) 特效.落药(反转, 成功, 当前药材);

            if (棋盘.已通关)
            {
                if (状态文字 != null) 状态文字.text = 成丹说明;
            }
            else if (成功)
            {
                if (状态文字 != null)
                    状态文字.text = "药材化入九宫 · 变化 " + 反转.Length + " 格 · 共 " + 棋盘.步数 + " 步";
            }
            else if (状态文字 != null)
            {
                状态文字.text = "此药与丹面已无相叠之处，未见变化。";
            }
        }
        else if (状态文字 != null)
        {
            状态文字.text = "药材需落在丹炉九宫之上。";
        }

        当前药材 = null;
        悬停格 = -1;
        if (特效 != null) 特效.拖拽结束();
    }

    void 预览()
    {
        if (棋盘 == null || 当前药材 == null) return;

        if (悬停格 < 0)
        {
            棋盘.清除预测();
            if (幽灵 != null) 幽灵.SetActive(true);
            if (状态文字 != null) 状态文字.text = "把药材拖到丹炉九宫之上";
            return;
        }

        if (幽灵 != null) 幽灵.SetActive(false);
        int[] 反转 = 棋盘.预测变化(当前药材);
        棋盘.显示预测(当前药材);
        if (状态文字 != null)
            状态文字.text = "松手即作用于全矩阵 · 将变化 " + 反转.Length + " 格";
    }

    void 创建幽灵(阴阳药材图案 药材)
    {
        Canvas 画布 = GetComponentInParent<Canvas>();
        Transform 父 = 画布 != null ? 画布.rootCanvas.transform : transform;

        if (幽灵 == null)
        {
            幽灵 = new GameObject("药材幽灵", typeof(RectTransform), typeof(Image));
            幽灵.transform.SetParent(父, false);

            Image 底 = 幽灵.GetComponent<Image>();
            底.color = new Color(0.05f, 0.06f, 0.09f, 0.94f);
            底.raycastTarget = false;

            RectTransform 框 = 幽灵.GetComponent<RectTransform>();
            框.anchorMin = new Vector2(0.5f, 0.5f);
            框.anchorMax = new Vector2(0.5f, 0.5f);
            框.pivot = new Vector2(0.5f, 0.5f);
            框.sizeDelta = new Vector2(160f, 160f);
            幽灵框 = 框;

            CanvasGroup 组 = 幽灵.AddComponent<CanvasGroup>();
            组.blocksRaycasts = false;
            组.interactable = false;

            幽灵格.Clear();
            for (int i = 0; i < 9; i++)
            {
                GameObject 格 = new GameObject("幽灵格" + i, typeof(RectTransform), typeof(Image));
                格.transform.SetParent(幽灵.transform, false);
                Image 图 = 格.GetComponent<Image>();
                图.raycastTarget = false;

                RectTransform 格框 = 格.GetComponent<RectTransform>();
                格框.anchorMin = new Vector2(0.5f, 0.5f);
                格框.anchorMax = new Vector2(0.5f, 0.5f);
                格框.pivot = new Vector2(0.5f, 0.5f);
                格框.sizeDelta = new Vector2(48f, 48f);
                格框.anchoredPosition = new Vector2((i % 3 - 1) * 52f, (1 - i / 3) * 52f);

                幽灵格.Add(图);
            }
        }

        幽灵.SetActive(true);
        幽灵.transform.SetAsLastSibling();

        for (int i = 0; i < 9 && i < 幽灵格.Count; i++)
        {
            幽灵格[i].color = 阴阳工具.主色(药材.取(i));
        }
    }

    void 移动幽灵(Vector2 屏幕点)
    {
        if (幽灵 == null) return;

        Canvas 画布 = GetComponentInParent<Canvas>();
        RectTransform 画布框 = 画布 != null ? 画布.rootCanvas.transform as RectTransform : null;

        if (画布框 == null)
        {
            幽灵.transform.position = 屏幕点;
            return;
        }

        Vector2 局部;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(画布框, 屏幕点, null, out 局部))
        {
            幽灵.GetComponent<RectTransform>().localPosition = 局部;
        }
    }
}
