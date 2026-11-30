using UnityEditor;
using UnityEngine;

/// <summary>丹药编辑器：3×3 目标图点选 + 所需药材。</summary>
[CustomEditor(typeof(丹药数据))]
public class 丹药数据Editor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(serializedObject.FindProperty("丹药名称"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("图标"));
        EditorGUILayout.Space();

        EditorGUILayout.LabelField("目标丹图（点击切换：空 → 阴 → 阳）", EditorStyles.boldLabel);
        SerializedProperty 九宫 = serializedObject.FindProperty("目标九宫");

        for (int r = 0; r < 3; r++)
        {
            EditorGUILayout.BeginHorizontal();
            for (int c = 0; c < 3; c++)
            {
                int i = r * 3 + c;
                int v = 九宫.GetArrayElementAtIndex(i).intValue;
                string 文 = v == 0 ? "空" : (v == 1 ? "阴" : "阳");

                Color 旧 = GUI.backgroundColor;
                GUI.backgroundColor = v == 0 ? new Color(0.55f, 0.55f, 0.55f)
                    : (v == 1 ? new Color(0.35f, 0.55f, 0.95f) : new Color(0.95f, 0.75f, 0.30f));

                if (GUILayout.Button(文, GUILayout.Width(64), GUILayout.Height(44)))
                    九宫.GetArrayElementAtIndex(i).intValue = (v + 1) % 3;

                GUI.backgroundColor = 旧;
            }
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.Space();
        EditorGUILayout.PropertyField(serializedObject.FindProperty("所需药材"), true);

        serializedObject.ApplyModifiedProperties();
    }
}
