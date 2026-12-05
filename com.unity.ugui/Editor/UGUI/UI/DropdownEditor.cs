using UnityEngine.UI;

namespace UnityEditor.UI
{
    /// <summary>
    /// Custom editor for the Dropdown component.
    /// Extend this class to write a custom editor for a component derived from Dropdown.
    /// </summary>
    /// <remarks>
    /// This editor draws the <see cref="Selectable"/> properties of the <see cref="Dropdown"/>, followed by its template, caption, item, option, and event properties.
    /// </remarks>
    [CustomEditor(typeof(Dropdown), true)]
    [CanEditMultipleObjects]
    public class DropdownEditor : SelectableEditor
    {
        SerializedProperty m_Template;
        SerializedProperty m_CaptionText;
        SerializedProperty m_CaptionImage;
        SerializedProperty m_ItemText;
        SerializedProperty m_ItemImage;
        SerializedProperty m_OnSelectionChanged;
        SerializedProperty m_Value;
        SerializedProperty m_Options;
        SerializedProperty m_AlphaFadeSpeed;

        /// <summary>
        /// Initializes the serialized properties that the Inspector uses.
        /// </summary>
        /// <remarks>
        /// Unity calls this method when the editor is enabled.
        /// If you override this method, call the base implementation so that the Inspector draws correctly.
        /// </remarks>
        protected override void OnEnable()
        {
            base.OnEnable();
            m_Template = serializedObject.FindProperty("m_Template");
            m_CaptionText = serializedObject.FindProperty("m_CaptionText");
            m_CaptionImage = serializedObject.FindProperty("m_CaptionImage");
            m_ItemText = serializedObject.FindProperty("m_ItemText");
            m_ItemImage = serializedObject.FindProperty("m_ItemImage");
            m_OnSelectionChanged = serializedObject.FindProperty("m_OnValueChanged");
            m_Value = serializedObject.FindProperty("m_Value");
            m_Options = serializedObject.FindProperty("m_Options");
            m_AlphaFadeSpeed = serializedObject.FindProperty("m_AlphaFadeSpeed");
        }

        /// <summary>
        /// Draws the Inspector for the <see cref="Dropdown"/> component.
        /// </summary>
        /// <remarks>
        /// Calls <see cref="SelectableEditor.OnInspectorGUI"/> to draw the <see cref="Selectable"/> properties.
        /// Then draws the template, caption, item, value, fade speed, and option properties, and the **On Value Changed** event.
        /// </remarks>
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            EditorGUILayout.Space();

            serializedObject.Update();
            EditorGUILayout.PropertyField(m_Template);
            EditorGUILayout.PropertyField(m_CaptionText);
            EditorGUILayout.PropertyField(m_CaptionImage);
            EditorGUILayout.PropertyField(m_ItemText);
            EditorGUILayout.PropertyField(m_ItemImage);
            EditorGUILayout.PropertyField(m_Value);
            EditorGUILayout.PropertyField(m_AlphaFadeSpeed);
            EditorGUILayout.PropertyField(m_Options);
            EditorGUILayout.PropertyField(m_OnSelectionChanged);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
