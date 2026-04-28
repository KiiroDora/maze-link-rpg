using UnityEngine;
using System.Collections.Generic;
using UnityEditor;

[CreateAssetMenu(menuName = "Dialogue/Graph")]
public class DialogueGraph : ScriptableObject
{
    public List<DialogueNode> nodes = new();

    // editor functionality for dialogue nodes within dialogue graphs
    #if UNITY_EDITOR
        public T CreateNode<T>() where T : DialogueNode
        {
            T node = ScriptableObject.CreateInstance<T>();
            node.name = typeof(T).Name;

            UnityEditor.AssetDatabase.AddObjectToAsset(node, this);
            UnityEditor.AssetDatabase.SaveAssets();

            nodes.Add(node);

            return node;
        }
    #endif
}