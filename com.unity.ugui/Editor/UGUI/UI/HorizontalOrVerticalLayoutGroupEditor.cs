using UnityEngine;
using UnityEngine.UI;
using UnityEditorInternal;
using UnityEditor.AnimatedValues;

namespace UnityEditor.UI
{
    /// <summary>
    /// Custom Editor for the HorizontalLayoutGroup and VerticalLayoutGroup Components.
    /// Extend this class to write a custom editor for a component derived from HorizontalOrVerticalLayoutGroup.
    /// </summary>
    /// <remarks>
    /// This editor displays the padding, spacing, child alignment, and arrangement properties of the <see cref="HorizontalOrVerticalLayoutGroup"/>.
    /// It also displays the **Control Child Size**, **Use Child Scale**, and **Child Force Expand** settings, each with separate width and height toggles.
    /// </remarks>
    [CustomEditor(typeof(HorizontalOrVerticalLayoutGroup), true)]
    [CanEditMultipleObjects]
    public class HorizontalOrVerticalLayoutGroupEditor : Editor
    {
        SerializedProperty m_Padding;
        SerializedProperty m_Spacing;
        SerializedProperty m_ChildAlignment;
        SerializedProperty m_ChildControlWidth;
        SerializedProperty m_ChildControlHeight;
        SerializedProperty m_ChildScaleWidth;
        SerializedProperty m_ChildScaleHeight;
        SerializedProperty m_ChildForceExpandWidth;
        SerializedProperty m_ChildForceExpandHeight;
        SerializedProperty m_ReverseArrangement;

        /// <summary>
        /// Initializes the serialized properties that the Inspector uses.
        /// </summary>
        /// <remarks>
        /// Unity calls this method when the editor is enabled.
        /// If you override this method, call the base implementation so that the Inspector draws correctly.
        /// </remarks>
        protected virtual void OnEnable()
        {
            m_Padding = serializedObject.FindProperty("m_Padding");
            m_Spacing = serializedObject.FindProperty("m_Spacing");
            m_ChildAlignment = serializedObject.FindProperty("m_ChildAlignment");
            m_ChildControlWidth = serializedObject.FindProperty("m_ChildControlWidth");
            m_ChildControlHeight = serializedObject.FindProperty("m_ChildControlHeight");
            m_ChildScaleWidth = serializedObject.FindProperty("m_ChildScaleWidth");
            m_ChildScaleHeight = serializedObject.FindProperty("m_ChildScaleHeight");
            m_ChildForceExpandWidth = serializedObject.FindProperty("m_ChildForceExpandWidth");
            m_ChildForceExpandHeight = serializedObject.FindProperty("m_ChildForceExpandHeight");
            m_ReverseArrangement = serializedObject.FindProperty("m_ReverseArrangement");
        }

        /// <summary>
        /// Draws the Inspector for the <see cref="HorizontalOrVerticalLayoutGroup"/> component.
        /// </summary>
        /// <remarks>
        /// Draws the **Padding**, **Spacing**, **Child Alignment**, and **Reverse Arrangement** properties.
        /// Then draws the width and height toggles for **Control Child Size**, **Use Child Scale**, and **Child Force Expand**.
        /// </remarks>
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.PropertyField(m_Padding, true);
            EditorGUILayout.PropertyField(m_Spacing, true);
            EditorGUILayout.PropertyField(m_ChildAlignment, true);
            if (EditorGUIUtility.labelWidth < 130f)
                EditorGUIUtility.labelWidth = 130;
            EditorGUILayout.PropertyField(m_ReverseArrangement, true);
            EditorGUIUtility.labelWidth = 0;

            Rect rect = EditorGUILayout.GetControlRect();
            rect = EditorGUI.PrefixLabel(rect, -1, L10n.TextContent("Control Child Size", null, null, null));
            rect.width = Mathf.Max(60, (rect.width - 4) / 3);
            EditorGUIUtility.labelWidth = 60;
            ToggleLeft(rect, m_ChildControlWidth, L10n.TextContent("Width", null, null, null));
            rect.x += rect.width + 2;
            ToggleLeft(rect, m_ChildControlHeight, L10n.TextContent("Height", null, null, null));
            EditorGUIUtility.labelWidth = 0;

            rect = EditorGUILayout.GetControlRect();
            rect = EditorGUI.PrefixLabel(rect, -1, L10n.TextContent("Use Child Scale", null, null, null));
            rect.width = Mathf.Max(60, (rect.width - 4) / 3);
            EditorGUIUtility.labelWidth = 60;
            ToggleLeft(rect, m_ChildScaleWidth, L10n.TextContent("Width", null, null, null));
            rect.x += rect.width + 2;
            ToggleLeft(rect, m_ChildScaleHeight, L10n.TextContent("Height", null, null, null));
            EditorGUIUtility.labelWidth = 0;

            rect = EditorGUILayout.GetControlRect();
            rect = EditorGUI.PrefixLabel(rect, -1, L10n.TextContent("Child Force Expand", null, null, null));
            rect.width = Mathf.Max(60, (rect.width - 4) / 3);
            EditorGUIUtility.labelWidth = 60;
            ToggleLeft(rect, m_ChildForceExpandWidth, L10n.TextContent("Width", null, null, null));
            rect.x += rect.width + 2;
            ToggleLeft(rect, m_ChildForceExpandHeight, L10n.TextContent("Height", null, null, null));
            EditorGUIUtility.labelWidth = 0;

            serializedObject.ApplyModifiedProperties();
        }

        void ToggleLeft(Rect position, SerializedProperty property, GUIContent label)
        {
            bool toggle = property.boolValue;
            EditorGUI.BeginProperty(position, label, property);
            EditorGUI.BeginChangeCheck();
            int oldIndent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;
            toggle = EditorGUI.ToggleLeft(position, label, toggle);
            EditorGUI.indentLevel = oldIndent;
            if (EditorGUI.EndChangeCheck())
            {
                property.boolValue = property.hasMultipleDifferentValues ? true : !property.boolValue;
            }
            EditorGUI.EndProperty();
        }
    }
}
