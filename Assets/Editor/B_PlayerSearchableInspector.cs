#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using Sirenix.OdinInspector.Editor;

// Custom inspector for B_Player that adds a search box to quickly locate fields/entries
[CustomEditor(typeof(B_Player))]
public class B_PlayerSearchableInspector : OdinEditor
{
    private string search = string.Empty;
    private SerializedObject so;

    protected override void OnEnable()
    {
        base.OnEnable();
        so = this.serializedObject;
    }

    public override void OnInspectorGUI()
    {
        so.Update();

        // Toolbar search box
        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        search = EditorGUILayout.TextField(search, EditorStyles.toolbarSearchField);
        if (GUILayout.Button("Clear", EditorStyles.toolbarButton, GUILayout.Width(50)))
        {
            search = string.Empty;
            GUI.FocusControl(null);
        }
        EditorGUILayout.EndHorizontal();

        // If no search text, use the default Odin inspector to preserve Odin drawers
        if (string.IsNullOrEmpty(search))
        {
            base.OnInspectorGUI();
        }
        else
        {
            // Simple filtered view using SerializedProperties (may not render Odin-specific drawers)
            string s = search.ToLowerInvariant();

            SerializedProperty prop = so.GetIterator();
            bool enterChildren = true;
            // Draw the script field always
            if (prop.NextVisible(enterChildren))
            {
                EditorGUILayout.PropertyField(prop, true);
            }

            while (prop.NextVisible(false))
            {
                if (PropertyMatchesSearch(prop, s))
                {
                    EditorGUILayout.PropertyField(prop, true);
                }
            }
        }

        so.ApplyModifiedProperties();
    }

    private bool PropertyMatchesSearch(SerializedProperty prop, string s)
    {
        if (string.IsNullOrEmpty(s)) return true;

        // Match by property name or display name
        if (prop.name.ToLowerInvariant().Contains(s)) return true;
        if (prop.displayName.ToLowerInvariant().Contains(s)) return true;

        // Match string values
        if (prop.propertyType == SerializedPropertyType.String && prop.stringValue != null)
        {
            if (prop.stringValue.ToLowerInvariant().Contains(s)) return true;
        }

        // Match object reference names
        if (prop.propertyType == SerializedPropertyType.ObjectReference && prop.objectReferenceValue != null)
        {
            if (prop.objectReferenceValue.name.ToLowerInvariant().Contains(s)) return true;
        }

        // Match array/list element object names or simple element display names
        if (prop.isArray)
        {
            for (int i = 0; i < prop.arraySize; i++)
            {
                var elem = prop.GetArrayElementAtIndex(i);
                if (elem == null) continue;

                if (elem.propertyType == SerializedPropertyType.ObjectReference && elem.objectReferenceValue != null)
                {
                    if (elem.objectReferenceValue.name.ToLowerInvariant().Contains(s)) return true;
                }
                else
                {
                    if (!string.IsNullOrEmpty(elem.displayName) && elem.displayName.ToLowerInvariant().Contains(s)) return true;
                    // for common primitive element types, also try the string value
                    if (elem.propertyType == SerializedPropertyType.String && !string.IsNullOrEmpty(elem.stringValue) && elem.stringValue.ToLowerInvariant().Contains(s)) return true;
                }
            }
        }

        return false;
    }
}
#endif
