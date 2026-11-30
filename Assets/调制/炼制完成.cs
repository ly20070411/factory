using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System.Text;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class 炼制完成 : MonoBehaviour
{
    [Header("显示结果的文本（可选）")]
    public Text 结果文本;

    [Header("卦象配方表 CSV（手动创建并挂载）")]
    public TextAsset 卦象配方表;

    private Button 按钮;

    void Start()
    {
        按钮 = GetComponent<Button>();
        if (按钮 != null)
            按钮.onClick.AddListener(炼制);
        else
            Debug.LogError("炼制完成脚本需要挂载在 Button 上");
    }

    public void 炼制()
    {
        int[] 爻位 = new int[]
        {
            调制管理.初爻, 调制管理.二爻, 调制管理.三爻,
            调制管理.四爻, 调制管理.五爻, 调制管理.上爻
        };

        foreach (int val in 爻位)
        {
            if (val == 2)
            {
                Debug.LogWarning("六爻未全，无法炼制");
                if (结果文本 != null) 结果文本.text = "炼制失败：六爻未全";
                return;
            }
        }

        string binary = "";
        foreach (int v in 爻位) binary += v.ToString();

        GuaData 匹配卦 = null;
        foreach (var gua in GuaLibrary.GetAll())
        {
            if (gua.Binary == binary)
            {
                匹配卦 = gua;
                break;
            }
        }

        if (匹配卦 == null)
        {
            Debug.LogWarning($"未找到匹配卦象：{binary}");
            if (结果文本 != null) 结果文本.text = "炼制失败：无匹配卦象";
            return;
        }

        var 金属记录 = 调制管理.获取金属记录();

        写入卦象配方表(匹配卦.Name, 金属记录);

        Debug.Log($"炼制成功：{匹配卦.Name}（{binary}）");
        if (结果文本 != null) 结果文本.text = $"炼制成功：{匹配卦.Name}";

        调制管理.初爻 = 2;
        调制管理.二爻 = 2;
        调制管理.三爻 = 2;
        调制管理.四爻 = 2;
        调制管理.五爻 = 2;
        调制管理.上爻 = 2;
        调制管理.清空金属记录();

        // 只刷新相应卦象的下拉
        if (卦象配方总表.实例 != null)
            卦象配方总表.实例.刷新单个卦象(匹配卦.Name);
    }

    private void 写入卦象配方表(string 卦象名, IReadOnlyList<string> 金属记录)
    {
#if UNITY_EDITOR
        if (卦象配方表 == null)
        {
            Debug.LogError("未挂载「卦象配方表」CSV 文件！");
            return;
        }

        string 路径 = 获取CSV路径();
        if (string.IsNullOrEmpty(路径))
        {
            Debug.LogError("无法获取卦象配方表 CSV 路径！");
            return;
        }

        string 行内容 = 卦象名;
        foreach (var 金属 in 金属记录)
            行内容 += "," + 金属;

        string 现有 = File.Exists(路径) ? File.ReadAllText(路径, Encoding.UTF8) : "";
        if (!string.IsNullOrEmpty(现有) && !现有.EndsWith("\n"))
            现有 += "\n";

        现有 += 行内容 + "\n";

        File.WriteAllText(路径, 现有, new UTF8Encoding(true));
        AssetDatabase.Refresh();

        Debug.Log($"已写入卦象配方表：{行内容}");
#else
        Debug.LogWarning("卦象配方表写入仅编辑器下可用。");
#endif
    }

    private string 获取CSV路径()
    {
#if UNITY_EDITOR
        string 相对 = AssetDatabase.GetAssetPath(卦象配方表);
        if (!string.IsNullOrEmpty(相对))
            return Path.Combine(Application.dataPath, "..", 相对);
#endif
        return null;
    }
}