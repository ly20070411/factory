using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System.Text;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 仓库调试操作（独立脚本，可绑按钮）：
/// - 清空仓库：所有条目数量、总价值归零。
/// - 填满仓库：所有条目数量设为填满目标数量。
/// - 钱变99999：仅把「钱」的数量设为 99999。
/// 直接读写 CSV，不经过仓储中间层，只改数值不增删条目。
/// </summary>
public class 仓库调试操作 : MonoBehaviour
{
    [Header("仓储 CSV（直接读写）")]
    public TextAsset 仓储CSV;

    [Header("填满目标数量")]
    public int 填满目标数量 = 999;

    [Header("钱目标数量")]
    public int 钱目标数量 = 99999;

    [Header("按钮（拖入 Button，启动自动绑定）")]
    public Button 清空按钮;
    public Button 填满按钮;
    public Button 钱变按钮;

    void Start()
    {
        绑定按钮();
    }

    private void 绑定按钮()
    {
        if (清空按钮 != null)
        {
            清空按钮.onClick.RemoveAllListeners();
            清空按钮.onClick.AddListener(清空仓库);
        }
        if (填满按钮 != null)
        {
            填满按钮.onClick.RemoveAllListeners();
            填满按钮.onClick.AddListener(填满仓库);
        }
        if (钱变按钮 != null)
        {
            钱变按钮.onClick.RemoveAllListeners();
            钱变按钮.onClick.AddListener(钱变99999);
        }
    }

    // ---------- 功能 ----------

    public void 清空仓库()
    {
        逐行改CSV((数量, 总价值) => (0, 0L));
        Debug.Log("仓库已清空（所有条目数量与总价值归零）");
    }

    public void 填满仓库()
    {
        逐行改CSV((数量, 总价值) => (填满目标数量, 总价值));
        Debug.Log($"仓库已填满（所有条目数量设为 {填满目标数量}）");
    }

    public void 钱变99999()
    {
        单条目改数值("钱", "资源", 钱目标数量);
        Debug.Log($"钱已设为 {钱目标数量}");
    }

    // ---------- CSV 读写 ----------

    private void 逐行改CSV(System.Func<int, long, (int 数量, long 总价值)> 变换)
    {
#if UNITY_EDITOR
        if (仓储CSV == null) { Debug.LogError("未挂载仓储 CSV！"); return; }
        string 路径 = 获取CSV路径();
        if (string.IsNullOrEmpty(路径) || !File.Exists(路径)) return;

        string[] 行 = File.ReadAllText(路径, Encoding.UTF8).Split('\n');
        var sb = new StringBuilder();

        foreach (var line in 行)
        {
            string trimmed = line.TrimEnd('\r');
            if (string.IsNullOrWhiteSpace(trimmed)) continue;

            string[] 列 = trimmed.Split(',');
            string 名称 = 列[0].Trim();
            string 类型 = 列[1].Trim();
            int 数量 = 列.Length > 2 && int.TryParse(列[2].Trim(), out int q) ? q : 0;
            string 解锁 = 列.Length > 3 ? 列[3].Trim() : "0";
            long 总价值 = 列.Length > 4 && long.TryParse(列[4].Trim(), out long v) ? v : 0;

            var (新数量, 新总价值) = 变换(数量, 总价值);

            if (类型 == "丹药")
                sb.AppendLine($"{名称},{类型},{新数量},{解锁},{新总价值}");
            else
                sb.AppendLine($"{名称},{类型},{新数量},{解锁}");
        }

        File.WriteAllText(路径, sb.ToString(), new UTF8Encoding(true));
        AssetDatabase.Refresh();
#else
        Debug.LogWarning("仓库调试操作仅编辑器下可用。");
#endif
    }

    private void 单条目改数值(string 名称, string 类型, int 新数量)
    {
#if UNITY_EDITOR
        if (仓储CSV == null) { Debug.LogError("未挂载仓储 CSV！"); return; }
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
            string 解锁 = 列.Length > 3 ? 列[3].Trim() : "0";

            if (名 == 名称 && 类 == 类型)
                sb.AppendLine($"{名},{类},{新数量},{解锁}");
            else
                sb.AppendLine(trimmed);
        }

        File.WriteAllText(路径, sb.ToString(), new UTF8Encoding(true));
        AssetDatabase.Refresh();
#else
        Debug.LogWarning("仓库调试操作仅编辑器下可用。");
#endif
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

    // 编辑器菜单
    [ContextMenu("清空仓库")]
    private void 编辑器清空() => 清空仓库();

    [ContextMenu("填满仓库")]
    private void 编辑器填满() => 填满仓库();

    [ContextMenu("钱变99999")]
    private void 编辑器钱变() => 钱变99999();
}