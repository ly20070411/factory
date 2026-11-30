using UnityEditor;
using UnityEngine;

/// <summary>数据资产列表 + 右侧嵌入 Inspector 的通用编辑器窗口。</summary>
public abstract class 数据列表窗口<T> : EditorWindow where T : ScriptableObject
{
    Vector2 左滚动;
    T 选中;
    Editor 嵌入;
    string[] 名称 = new string[0];
    string[] 路径 = new string[0];

    protected abstract string 文件夹 { get; }
    protected abstract string 类型名 { get; }
    protected abstract string 新建名 { get; }

    void OnEnable() { 刷新(); }
    void OnFocus() { 刷新(); }

    public void 刷新()
    {
        string[] guids = AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { 文件夹 });
        名称 = new string[guids.Length];
        路径 = new string[guids.Length];

        for (int i = 0; i < guids.Length; i++)
        {
            路径[i] = AssetDatabase.GUIDToAssetPath(guids[i]);
            名称[i] = System.IO.Path.GetFileNameWithoutExtension(路径[i]);
        }
    }

    void 选择(string 资产路径)
    {
        选中 = AssetDatabase.LoadAssetAtPath<T>(资产路径);
        重建嵌入();
        Repaint();
    }

    void 重建嵌入()
    {
        if (嵌入 != null) DestroyImmediate(嵌入);
        嵌入 = 选中 != null ? Editor.CreateEditor(选中) : null;
    }

    void 新建()
    {
        确保文件夹(文件夹);
        string 资产路径 = AssetDatabase.GenerateUniqueAssetPath(文件夹 + "/" + 新建名 + ".asset");
        T 资产 = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(资产, 资产路径);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        刷新();
        选择(资产路径);
    }

    void 删除()
    {
        if (选中 == null) return;
        string 资产路径 = AssetDatabase.GetAssetPath(选中);
        if (!EditorUtility.DisplayDialog("删除 " + 类型名, "确定删除 " + 资产路径 + " 吗？", "删除", "取消")) return;
        AssetDatabase.DeleteAsset(资产路径);
        选中 = null;
        if (嵌入 != null) { DestroyImmediate(嵌入); 嵌入 = null; }
        刷新();
    }

    void OnGUI()
    {
        EditorGUILayout.BeginHorizontal();

        EditorGUILayout.BeginVertical(GUILayout.Width(280));
        EditorGUILayout.LabelField(类型名 + "（" + 路径.Length + "）", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("＋ 新建")) 新建();
        if (GUILayout.Button("刷新")) 刷新();
        if (GUILayout.Button("删除", GUILayout.Width(64))) 删除();
        EditorGUILayout.EndHorizontal();

        左滚动 = EditorGUILayout.BeginScrollView(左滚动, GUILayout.ExpandHeight(true));
        string 当前路径 = 选中 != null ? AssetDatabase.GetAssetPath(选中) : "";

        for (int i = 0; i < 路径.Length; i++)
        {
            Color 旧 = GUI.backgroundColor;
            if (路径[i] == 当前路径) GUI.backgroundColor = new Color(0.45f, 0.75f, 1f);

            if (GUILayout.Button(名称[i], GUILayout.Height(26))) 选择(路径[i]);

            GUI.backgroundColor = 旧;
        }
        EditorGUILayout.EndScrollView();
        EditorGUILayout.EndVertical();

        EditorGUILayout.BeginVertical(GUILayout.ExpandWidth(true));
        if (选中 == null)
        {
            EditorGUILayout.HelpBox("从左侧选择" + 类型名 + "，或点「＋ 新建」。", MessageType.Info);
        }
        else
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(AssetDatabase.GetAssetPath(选中), EditorStyles.miniLabel);
            if (GUILayout.Button("在 Project 中定位", GUILayout.Width(130)))
                EditorGUIUtility.PingObject(选中);
            EditorGUILayout.EndHorizontal();

            右滚动 = EditorGUILayout.BeginScrollView(右滚动);
            嵌入.OnInspectorGUI();
            EditorGUILayout.EndScrollView();
        }
        EditorGUILayout.EndVertical();

        EditorGUILayout.EndHorizontal();
    }

    Vector2 右滚动;

    static void 确保文件夹(string 路径)
    {
        if (AssetDatabase.IsValidFolder(路径)) return;
        string 父 = System.IO.Path.GetDirectoryName(路径).Replace('\\', '/');
        string 名 = System.IO.Path.GetFileName(路径);
        if (!AssetDatabase.IsValidFolder(父)) 确保文件夹(父);
        AssetDatabase.CreateFolder(父, 名);
    }
}

/// <summary>丹药编辑器窗口。</summary>
public class 丹药窗口 : 数据列表窗口<丹药数据>
{
    protected override string 文件夹 { get { return "Assets/Resources/丹药"; } }
    protected override string 类型名 { get { return "丹药"; } }
    protected override string 新建名 { get { return "新丹药"; } }

    [MenuItem("工具/炼丹数据/丹药编辑器")]
    public static void 打开()
    {
        var 窗 = GetWindow<丹药窗口>("丹药编辑器");
        窗.minSize = new Vector2(820, 560);
        窗.Show();
    }
}

/// <summary>订单编辑器窗口。</summary>
public class 订单窗口 : 数据列表窗口<订单数据>
{
    protected override string 文件夹 { get { return "Assets/Resources/订单"; } }
    protected override string 类型名 { get { return "订单"; } }
    protected override string 新建名 { get { return "新订单"; } }

    [MenuItem("工具/炼丹数据/订单编辑器")]
    public static void 打开()
    {
        var 窗 = GetWindow<订单窗口>("订单编辑器");
        窗.minSize = new Vector2(820, 560);
        窗.Show();
    }
}

/// <summary>药材编辑器窗口。</summary>
public class 药材窗口 : 数据列表窗口<药材数据>
{
    protected override string 文件夹 { get { return "Assets/炼丹/药材/阴阳"; } }
    protected override string 类型名 { get { return "药材"; } }
    protected override string 新建名 { get { return "新药材"; } }

    [MenuItem("工具/炼丹数据/药材编辑器")]
    public static void 打开()
    {
        var 窗 = GetWindow<药材窗口>("药材编辑器");
        窗.minSize = new Vector2(820, 560);
        窗.Show();
    }
}
