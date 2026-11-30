using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using System.Text;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 物品出售管理器：直接读写 CSV 完成出售。
/// 规则：只改数值（数量、总价值、钱），不增删行。
/// 售出：该丹药数量→0，总价值→0，钱数量→+售出所得。
/// </summary>
public class 物品出售管理器 : MonoBehaviour
{
    [Header("当前选中丹药的显示 UI")]
    public Image 选中图标;
    public TextMeshProUGUI 选中名称;
    public TextMeshProUGUI 选中数量;
    public TextMeshProUGUI 选中总价值;
    public TextMeshProUGUI 选中提示;

    [Header("出售按钮")]
    public Button 出售按钮;

    [Header("出售设置")]
    public int 价值换钱倍率 = 1;

    [Header("CSV 文件（直接读写，拖入仓储链表.csv）")]
    public TextAsset 数据文件;

    private 配方数据 _选中配方;
    private string _选中丹药名;

    private static 物品出售管理器 _实例;
    public static 物品出售管理器 实例
    {
        get
        {
            if (_实例 == null)
                _实例 = FindObjectOfType<物品出售管理器>();
            return _实例;
        }
    }

    void Awake() => _实例 = this;

    void Start()
    {
        if (出售按钮 != null)
        {
            出售按钮.onClick.RemoveAllListeners();
            出售按钮.onClick.AddListener(售出选中丹药);
        }
        刷新选中显示();
    }

    public static void 选中丹药(配方数据 配方)
    {
        if (实例 == null || 配方 == null) return;
        实例._选中配方 = 配方;
        实例._选中丹药名 = 配方.获取显示名称();
        实例.刷新选中显示();
    }

    private void 刷新选中显示()
    {
        bool 有选中 = _选中配方 != null;

        if (选中图标 != null)
        {
            if (有选中)
            {
                Sprite 图标 = _选中配方.获取显示图标();
                if (图标 != null)
                {
                    选中图标.sprite = 图标;
                    选中图标.enabled = true;
                }
                else
                {
                    选中图标.enabled = false;
                }
            }
            else
            {
                选中图标.sprite = null;
                选中图标.enabled = false;
            }
        }

        if (选中名称 != null)
            选中名称.text = 有选中 ? _选中配方.获取显示名称() : "";

        int 数量 = 0;
        long 总价值 = 0;

        if (有选中)
            读取丹药数据(_选中丹药名, out 数量, out 总价值);

        if (选中数量 != null) 选中数量.text = 有选中 ? $"数量：{数量}" : "";
        if (选中总价值 != null) 选中总价值.text = 有选中 ? $"总价值：{总价值}" : "";
        if (选中提示 != null) 选中提示.text = 有选中 ? "" : "请先选择要出售的丹药";
    }

    public void 售出选中丹药()
    {
        if (_选中配方 == null)
        {
            Debug.LogWarning("未选中丹药，无法售出。");
            return;
        }

        string 丹药名 = _选中丹药名;

#if UNITY_EDITOR
        string 路径 = 获取CSV路径();
        if (string.IsNullOrEmpty(路径) || !File.Exists(路径))
        {
            Debug.LogError($"找不到 CSV：{路径}");
            return;
        }

        string 全文 = File.ReadAllText(路径, Encoding.UTF8);
        string[] 行 = 全文.Split('\n');

        int 数量 = 0;
        long 总价值 = 0;
        bool 找到 = false;

        // 第一遍：读该丹药的数量与总价值
        foreach (string line in 行)
        {
            var p = line.TrimEnd('\r').Split(',');
            if (p.Length >= 5 && p[0].Trim() == 丹药名 && p[1].Trim() == "丹药")
            {
                数量 = int.TryParse(p[2].Trim(), out int q) ? q : 0;
                总价值 = long.TryParse(p[4].Trim(), out long v) ? v : 0;
                找到 = true;
                break;
            }
        }

        if (!找到 || 数量 <= 0 || 总价值 <= 0)
        {
            Debug.LogWarning($"丹药「{丹药名}」无可售内容。");
            return;
        }

        long 售出所得 = 总价值 * 价值换钱倍率;

        // 第二遍：改数值，只动数量/总价值/钱，不增删行
        var sb = new StringBuilder();
        foreach (string line in 行)
        {
            string trimmed = line.TrimEnd('\r');
            if (string.IsNullOrWhiteSpace(trimmed)) continue;

            string[] p = trimmed.Split(',');
            string 名称 = p[0].Trim();
            string 类型 = p[1].Trim();
            string 解锁 = p.Length > 3 ? p[3].Trim() : "0";

            if (名称 == 丹药名 && 类型 == "丹药")
            {
                // 丹药行：数量→0，总价值→0
                sb.AppendLine($"{名称},{类型},0,{解锁},0");
            }
            else if (名称 == "钱" && 类型 == "资源")
            {
                // 钱行：数量 += 售出所得
                int 现有钱 = p.Length > 2 && int.TryParse(p[2].Trim(), out int m) ? m : 0;
                int 新钱 = 现有钱 + (int)售出所得;
                sb.AppendLine($"{名称},{类型},{新钱},{解锁}");
            }
            else
            {
                sb.AppendLine(trimmed);
            }
        }

        File.WriteAllText(路径, sb.ToString(), new UTF8Encoding(true));
        AssetDatabase.Refresh();

        Debug.Log($"售出「{丹药名}」x{数量}，总价值 {总价值}，获得 {售出所得} 钱。");
#else
        Debug.LogWarning("出售功能仅编辑器下可用。");
#endif

        刷新选中显示();

        var 种类管理器 = FindObjectOfType<种类显示管理器>();
        if (种类管理器 != null)
            种类管理器.刷新显示();
    }

    private void 读取丹药数据(string 丹药名, out int 数量, out long 总价值)
    {
        数量 = 0;
        总价值 = 0;

#if UNITY_EDITOR
        string 路径 = 获取CSV路径();
        if (string.IsNullOrEmpty(路径) || !File.Exists(路径)) return;

        string 全文 = File.ReadAllText(路径, Encoding.UTF8);
        foreach (string line in 全文.Split('\n'))
        {
            var p = line.TrimEnd('\r').Split(',');
            if (p.Length >= 5 && p[0].Trim() == 丹药名 && p[1].Trim() == "丹药")
            {
                数量 = int.TryParse(p[2].Trim(), out int q) ? q : 0;
                总价值 = long.TryParse(p[4].Trim(), out long v) ? v : 0;
                return;
            }
        }
#endif
    }

    private string 获取CSV路径()
    {
#if UNITY_EDITOR
        if (数据文件 == null)
        {
            // 回退：尝试从仓储链表管理器拿
            var 仓储 = FindObjectOfType<仓储链表管理器>();
            if (仓储 != null) 数据文件 = 仓储.数据文件;
        }

        if (数据文件 == null) return null;

        string 相对 = AssetDatabase.GetAssetPath(数据文件);
        if (!string.IsNullOrEmpty(相对))
            return Path.Combine(Application.dataPath, "..", 相对);
#endif
        return null;
    }

    public void 清空选中()
    {
        _选中配方 = null;
        _选中丹药名 = "";
        刷新选中显示();
    }
}