using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.IO;
using System.Text;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 挂载在每个宫位上的丹药容器。
/// - 自动生成透明 Image 作为拖拽射线区域。
/// - 从排盘输入读取天地盘，检索格局名。
/// - 持续炼制；每炼制一颗：扣除配方材料（卦象+药材），添加丹药并累加总价值。
/// - 可选「自动补充材料」：材料不足时自动从市场购买（扣钱+补材料同时发生）。
/// 数据一律直接读写 CSV（只改数值，不增删条目）。
/// </summary>
public class 丹药容器 : MonoBehaviour
{
    [Header("宫位索引")]
    [Range(0, 8)] public int 宫位索引 = 0;

    [Header("手动创建并挂载的 UI")]
    public Image 图标显示;
    public TextMeshProUGUI 丹药名文本;
    public TextMeshProUGUI 格局文本;
    public TextMeshProUGUI 炼制进度文本;

    [Header("自动补充材料")]
    public bool 自动补充材料 = false;

    [Header("仓储 CSV（直接读写）")]
    public TextAsset 仓储CSV;

    [Header("卦象配方表 CSV（自动补充算卦象成本用）")]
    public TextAsset 卦象配方表CSV;

    [Header("透明射线区域大小")]
    public Vector2 射线区域大小 = new Vector2(120f, 120f);

    public string 天盘干 = "";
    public string 地盘干 = "";

    private 配方数据 _当前丹药;
    public 配方数据 当前丹药 => _当前丹药;
    public bool 有丹药 => _当前丹药 != null;

    private QimenInputController _排盘输入;
    private float _剩余时间 = 0f;

    void Awake()
    {
        确保射线区域();
        _排盘输入 = FindObjectOfType<QimenInputController>();
    }

    void OnEnable()
    {
        QimenInputController.OnPanUpdated += 读取最新排盘;
        if (_排盘输入 == null) _排盘输入 = FindObjectOfType<QimenInputController>();
        if (_排盘输入 != null && _排盘输入.CurrentPan != null)
            从排盘结果读取(_排盘输入.CurrentPan);
    }

    void OnDisable()
    {
        QimenInputController.OnPanUpdated -= 读取最新排盘;
    }

    void Start()
    {
        刷新格局();
        刷新显示();
    }

    void Update()
    {
        更新炼制();
    }

    private void 读取最新排盘()
    {
        if (_排盘输入 == null) _排盘输入 = FindObjectOfType<QimenInputController>();
        if (_排盘输入 != null && _排盘输入.CurrentPan != null)
            从排盘结果读取(_排盘输入.CurrentPan);
    }

    private void 确保射线区域()
    {
        Graphic g = GetComponent<Graphic>();
        if (g != null) { g.raycastTarget = true; return; }
        Image img = gameObject.AddComponent<Image>();
        img.color = new Color(1f, 1f, 1f, 0f);
        img.raycastTarget = true;
        var rect = GetComponent<RectTransform>();
        if (rect != null) rect.sizeDelta = 射线区域大小;
    }

    public void 设置天地盘(string 天盘, string 地盘)
    {
        天盘干 = 天盘; 地盘干 = 地盘; 刷新格局();
    }

    public void 从排盘结果读取(QimenDunjia.QimenFullPanResult 结果)
    {
        if (结果 == null || 结果.Palaces == null || 结果.Palaces.Count <= 宫位索引) return;
        var 宫 = 结果.Palaces[宫位索引];
        天盘干 = 宫.SkyStem ?? ""; 地盘干 = 宫.EarthStem ?? "";
        刷新格局();
    }

    public void 刷新格局()
    {
        if (格局文本 == null) return;
        if (string.IsNullOrEmpty(天盘干) || string.IsNullOrEmpty(地盘干)) { 格局文本.text = ""; return; }
        var 格局 = 格局表.检索(天盘干, 地盘干);
        if (格局.HasValue) { 格局文本.text = 格局.Value.格局名; 格局文本.color = 格局.Value.吉凶 ? Color.green : Color.red; }
        else { 格局文本.text = $"{天盘干}{地盘干}"; 格局文本.color = Color.white; }
    }

    public bool 加入丹药(配方数据 配方)
    {
        if (配方 == null) return false;

        bool 替换 = _当前丹药 != null;
        _当前丹药 = 配方;

        开始炼制();
        刷新显示();

        if (替换)
            Debug.Log($"宫位 {宫位索引}：丹药已替换为「{配方.获取显示名称()}」。");
        else
            Debug.Log($"丹药「{配方.获取显示名称()}」已放入宫位 {宫位索引}。");

        return true;
    }

    public bool 取出丹药()
    {
        if (_当前丹药 == null) return false;
        _当前丹药 = null;
        _剩余时间 = 0f;
        刷新显示();
        return true;
    }

    private void 开始炼制() { if (_当前丹药 != null) _剩余时间 = _当前丹药.炼制时间; }

    private void 更新炼制()
    {
        if (_当前丹药 == null) return;
        if (_剩余时间 > 0f)
        {
            _剩余时间 -= Time.deltaTime;
            if (_剩余时间 <= 0f) { 完成炼制(); 开始炼制(); }
        }
        else { 完成炼制(); 开始炼制(); }
        更新炼制进度显示();
    }

    // ==================== 炼制完成：扣材料 + 产出 ====================

    private void 完成炼制()
    {
        if (_当前丹药 == null) return;

        // 1. 先尝试直接扣除材料
        if (!尝试扣除材料())
        {
            // 2. 材料不足，尝试自动补充（扣钱 + 补材料）
            if (!自动补充材料 || !尝试自动补充())
            {
                Debug.LogWarning("材料不足，暂停炼制。");
                return;
            }

            // 3. 补充后再扣一次材料
            if (!尝试扣除材料())
            {
                Debug.LogWarning("自动补充后材料仍不足，暂停炼制。");
                return;
            }
        }

        // 4. 产出丹药
        string 丹药名 = _当前丹药.获取显示名称();
        增加CSV数值(丹药名, "丹药", 1, _当前丹药.基础价值);

        Debug.Log($"宫位 {宫位索引}：丹药「{丹药名}」炼制完成一颗！");
    }

    // ==================== 材料扣除 ====================

    private bool 尝试扣除材料()
    {
        if (_当前丹药.所需卦象 != null)
            foreach (var 条目 in _当前丹药.所需卦象)
                if (!string.IsNullOrEmpty(条目.卦名) && 获取CSV数值(条目.卦名, "卦象") < 条目.数量)
                    return false;

        if (_当前丹药.所需药材 != null)
            foreach (var 条目 in _当前丹药.所需药材)
                if (条目.药材 != null && 获取CSV数值(条目.药材.药材名称, "药材") < 条目.数量)
                    return false;

        if (_当前丹药.所需卦象 != null)
            foreach (var 条目 in _当前丹药.所需卦象)
                if (!string.IsNullOrEmpty(条目.卦名))
                    改CSV数值(条目.卦名, "卦象", -条目.数量);

        if (_当前丹药.所需药材 != null)
            foreach (var 条目 in _当前丹药.所需药材)
                if (条目.药材 != null)
                    改CSV数值(条目.药材.药材名称, "药材", -条目.数量);

        return true;
    }

    // ==================== 自动补充 ====================

    private bool 尝试自动补充()
    {
        int 总花费 = 0;

        var 药材补货 = new List<(string 名称, int 缺)>();
        if (_当前丹药.所需药材 != null)
        {
            foreach (var 条目 in _当前丹药.所需药材)
            {
                if (条目.药材 == null) continue;
                int 现有 = 获取CSV数值(条目.药材.药材名称, "药材");
                int 缺 = 条目.数量 - 现有;
                if (缺 <= 0) continue;

                int 单价 = 计算药材价格(条目.药材);
                总花费 += 缺 * 单价;
                药材补货.Add((条目.药材.药材名称, 缺));

                Debug.Log($"需补药材 {条目.药材.药材名称}：缺 {缺}，单价 {单价}");
            }
        }

        var 卦象补货 = new List<(string 名称, int 缺)>();
        if (_当前丹药.所需卦象 != null)
        {
            foreach (var 条目 in _当前丹药.所需卦象)
            {
                if (string.IsNullOrEmpty(条目.卦名)) continue;
                int 现有 = 获取CSV数值(条目.卦名, "卦象");
                int 缺 = 条目.数量 - 现有;
                if (缺 <= 0) continue;

                int 卦成本 = 查找最便宜卦象配方(条目.卦名);
                if (卦成本 < 0)
                {
                    Debug.LogWarning($"卦象 {条目.卦名} 无配方可购买，无法补货");
                    return false;
                }

                总花费 += 缺 * 卦成本;
                卦象补货.Add((条目.卦名, 缺));

                Debug.Log($"需补卦象 {条目.卦名}：缺 {缺}，单价 {卦成本}");
            }
        }

        int 现有钱 = 获取CSV数值("钱", "资源");
        if (现有钱 < 总花费)
        {
            Debug.LogWarning($"自动补充钱不足（需 {总花费}，有 {现有钱}）");
            return false;
        }

        改CSV数值("钱", "资源", -总花费);

        foreach (var p in 药材补货)
            改CSV数值(p.名称, "药材", p.缺);

        foreach (var p in 卦象补货)
            改CSV数值(p.名称, "卦象", p.缺);

        Debug.Log($"自动补充完成：花费 {总花费} 钱（剩余 {现有钱 - 总花费}），已补入材料。");
        return true;
    }

    private int 计算药材价格(药材数据 药材)
    {
        var 调整器 = 月令日辰价格调整器.实例;
        if (调整器 != null)
            return Mathf.RoundToInt(调整器.获取最终价格(药材.五行属性, 药材.基础价格));
        return 药材.基础价格;
    }

    private int 查找最便宜卦象配方(string 卦象名)
    {
        int 最便宜 = -1;
        if (卦象配方表CSV == null) return -1;

        foreach (var line in 卦象配方表CSV.text.Split('\n'))
        {
            string l = line.TrimEnd('\r').Trim();
            if (string.IsNullOrEmpty(l)) continue;
            string[] 列 = l.Split(',');
            if (列.Length < 2) continue;
            if (列[0].Trim() != 卦象名) continue;

            int 价 = 0;
            for (int i = 1; i < 列.Length; i++)
            {
                string 金属名 = 列[i].Trim();
                if (string.IsNullOrEmpty(金属名)) continue;
                价 += 计算金属价格(金属名);
            }
            if (最便宜 < 0 || 价 < 最便宜) 最便宜 = 价;
        }
        return 最便宜;
    }

    private int 计算金属价格(string 金属名)
    {
        金属爻位数据 金属 = 查找金属(金属名);
        if (金属 == null) return 0;
        var 调整器 = 月令日辰价格调整器.实例;
        return 调整器 != null
            ? Mathf.RoundToInt(调整器.获取最终价格(金属.五行属性, 金属.基础价格))
            : 金属.基础价格;
    }

    private 金属爻位数据 查找金属(string 金属名)
    {
        foreach (var m in Resources.FindObjectsOfTypeAll<金属爻位数据>())
            if (m.金属名称 == 金属名) return m;
        return null;
    }

    // ==================== CSV 直接读写 ====================

    private int 获取CSV数值(string 名称, string 类型)
    {
#if UNITY_EDITOR
        string[] 行 = 读取CSV行();
        foreach (var line in 行)
        {
            string[] 列 = line.TrimEnd('\r').Split(',');
            if (列.Length >= 3 && 列[0].Trim() == 名称 && 列[1].Trim() == 类型)
                return int.TryParse(列[2].Trim(), out int v) ? v : 0;
        }
#endif
        return 0;
    }

    private void 改CSV数值(string 名称, string 类型, int 增量)
    {
#if UNITY_EDITOR
        if (仓储CSV == null) return;
        string 路径 = 获取CSV路径();
        if (string.IsNullOrEmpty(路径) || !File.Exists(路径)) return;

        string[] 行 = File.ReadAllText(路径, Encoding.UTF8).Split('\n');
        var sb = new StringBuilder();
        foreach (var line in 行)
        {
            string trimmed = line.TrimEnd('\r');
            if (string.IsNullOrWhiteSpace(trimmed)) continue;
            string[] 列 = trimmed.Split(',');
            string 名 = 列[0].Trim();
            string 类 = 列[1].Trim();

            if (名 == 名称 && 类 == 类型)
            {
                int 数量 = 列.Length > 2 && int.TryParse(列[2].Trim(), out int q) ? q : 0;
                数量 += 增量;
                if (数量 < 0) 数量 = 0;
                string 解锁 = 列.Length > 3 ? 列[3].Trim() : "0";
                if (类 == "丹药")
                    sb.AppendLine($"{名},{类},{数量},{解锁},{(列.Length > 4 ? 列[4].Trim() : "0")}");
                else
                    sb.AppendLine($"{名},{类},{数量},{解锁}");
            }
            else
            {
                sb.AppendLine(trimmed);
            }
        }
        File.WriteAllText(路径, sb.ToString(), new UTF8Encoding(true));
        AssetDatabase.Refresh();
#endif
    }

    private void 增加CSV数值(string 名称, string 类型, int 数量增量, int 价值增量)
    {
#if UNITY_EDITOR
        if (仓储CSV == null) return;
        string 路径 = 获取CSV路径();
        if (string.IsNullOrEmpty(路径) || !File.Exists(路径)) return;

        string[] 行 = File.ReadAllText(路径, Encoding.UTF8).Split('\n');
        var sb = new StringBuilder();
        bool 已处理 = false;
        foreach (var line in 行)
        {
            string trimmed = line.TrimEnd('\r');
            if (string.IsNullOrWhiteSpace(trimmed)) continue;
            string[] 列 = trimmed.Split(',');
            string 名 = 列[0].Trim();
            string 类 = 列[1].Trim();

            if (名 == 名称 && 类 == 类型)
            {
                int 数量 = 列.Length > 2 && int.TryParse(列[2].Trim(), out int q) ? q : 0;
                int 价值 = 列.Length > 4 && int.TryParse(列[4].Trim(), out int v) ? v : 0;
                数量 += 数量增量;
                价值 += 价值增量;
                string 解锁 = 列.Length > 3 ? 列[3].Trim() : "1";
                sb.AppendLine($"{名},{类},{数量},{解锁},{价值}");
                已处理 = true;
            }
            else
            {
                sb.AppendLine(trimmed);
            }
        }
        if (!已处理)
        {
            Debug.LogWarning($"丹药「{名称}」在仓储 CSV 中不存在，无法输出（只动数值不增条目）。");
        }
        File.WriteAllText(路径, sb.ToString(), new UTF8Encoding(true));
        AssetDatabase.Refresh();
#endif
    }

    private string[] 读取CSV行()
    {
#if UNITY_EDITOR
        if (仓储CSV == null) return new string[0];
        string 路径 = 获取CSV路径();
        if (!string.IsNullOrEmpty(路径) && File.Exists(路径))
            return File.ReadAllText(路径, Encoding.UTF8).Split('\n');
#endif
        return new string[0];
    }

    private string 获取CSV路径()
    {
#if UNITY_EDITOR
        if (仓储CSV == null) return null;
        string 相对 = AssetDatabase.GetAssetPath(仓储CSV);
        if (!string.IsNullOrEmpty(相对))
            return Path.Combine(Application.dataPath, "..", 相对);
#endif
        return null;
    }

    private void 更新炼制进度显示()
    {
        if (炼制进度文本 == null) return;
        if (_当前丹药 != null && _剩余时间 > 0f)
            炼制进度文本.text = $"炼制中…{Mathf.CeilToInt(_剩余时间)}s";
        else if (_当前丹药 != null)
            炼制进度文本.text = "炼制中…";
        else
            炼制进度文本.text = "";
    }

    private void 刷新显示()
    {
        if (图标显示 != null)
        {
            if (_当前丹药 != null)
            {
                Sprite s = _当前丹药.获取显示图标();
                if (s != null) { 图标显示.sprite = s; 图标显示.enabled = true; }
                else 图标显示.enabled = false;
            }
            else { 图标显示.sprite = null; 图标显示.enabled = false; }
        }
        if (丹药名文本 != null)
            丹药名文本.text = _当前丹药 != null ? _当前丹药.获取显示名称() : "";
        更新炼制进度显示();
    }
}