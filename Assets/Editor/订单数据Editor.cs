using UnityEditor;
using UnityEngine;

/// <summary>订单编辑器：所需丹药（可多个）、奖励、出现天数。</summary>
[CustomEditor(typeof(订单数据))]
public class 订单数据Editor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(serializedObject.FindProperty("订单名称"));
        EditorGUILayout.Space();

        EditorGUILayout.LabelField("所需丹药（可为多个）", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("所需丹药"), true);

        EditorGUILayout.Space();
        EditorGUILayout.PropertyField(serializedObject.FindProperty("奖励"));

        SerializedProperty 天 = serializedObject.FindProperty("出现天数");
        EditorGUILayout.IntSlider(天, 0, 4, new GUIContent("出现天数", "0 = 随机出现；1~4 = 指定天"));

        var 单 = (订单数据)target;
        if (天.intValue == 0)
            EditorGUILayout.HelpBox("出现天数 = 0：该订单会在任意一天随机出现。", MessageType.Info);
        else
            EditorGUILayout.HelpBox("该订单只在第 " + 天.intValue + " 天出现。", MessageType.Info);

        if (单.所需丹药 == null || 单.所需丹药.Count == 0)
            EditorGUILayout.HelpBox("还没有配置所需丹药，提交时会直接成功。", MessageType.Warning);

        serializedObject.ApplyModifiedProperties();
    }
}
