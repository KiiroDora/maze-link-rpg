#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DialogueGraph))]
public class DialogueGraphEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DialogueGraph graph = (DialogueGraph)target;

        DrawDefaultInspector();

        GUILayout.Space(10);

        if (GUILayout.Button("Add Line Node"))
        {
            graph.CreateNode<DialogueLineNode>();
        }

        if (GUILayout.Button("Add Choice Node"))
        {
            graph.CreateNode<DialogueChoiceNode>();
        }

        if (GUILayout.Button("Add Event Node"))
        {
            graph.CreateNode<DialogueEventNode>();
        }

        if (GUILayout.Button("Add End Node"))
        {
            graph.CreateNode<DialogueEndNode>();
        }

        GUILayout.Space(10);

        for (int i = 0; i < graph.nodes.Count; i++)
        {
            DialogueNode node = graph.nodes[i];

            if (node == null) continue;

            EditorGUILayout.BeginVertical("box");

            Editor editor = CreateEditor(node);
            editor.OnInspectorGUI();

            if (GUILayout.Button("Remove Node"))
            {
                graph.nodes.RemoveAt(i);
                DestroyImmediate(node, true);
                AssetDatabase.SaveAssets();
                break;
            }

            EditorGUILayout.EndVertical();
        }
    }
}
#endif