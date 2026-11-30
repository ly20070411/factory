using UnityEditor;
using UnityEngine;

/// <summary>药材编辑器：图标预览、价格与五行属性。</summary>
[CustomEditor(typeof(药材数据))]
public class 药材数据Editor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        var 材 = (药材数据)target;

        EditorGUILayout.PropertyField(serializedObject.FindProperty("药材名称"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("药材图标"));

        if (材.药材图标 != null)
        {
            Texture2D 预览 = AssetPreview.GetAssetPreview(材.药材图标);
            if (预览 == null) 预览 = 材.药材图标.texture;
            if (预览 != null)
            {
                EditorGUILayout.BeginHorizontal();
                GUILayout.Label(预览, GUILayout.Width(72), GUILayout.Height(72));
                EditorGUILayout.LabelField("图标预览", GUILayout.Height(72));
                EditorGUILayout.EndHorizontal();
            }
        }

        EditorGUILayout.Space();
        EditorGUILayout.PropertyField(serializedObject.FindProperty("五行属性"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("基础价格"));

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("五行属性值（可正可负）", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("木"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("火"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("土"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("水"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("金"));

        serializedObject.ApplyModifiedProperties();
    }
}
