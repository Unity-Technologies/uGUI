using UnityEngine.UI;

namespace UnityEditor.UI
{
    /// <summary>
    ///   Custom Editor for the Button Component.
    ///   Extend this class to write a custom editor for a component derived from Button.
    /// </summary>
    /// <remarks>
    /// This editor draws the <see cref="Selectable"/> properties of the <see cref="Button"/>, followed by the **On Click** events.
    /// </remarks>
    [CustomEditor(typeof(Button), true)]
    [CanEditMultipleObjects]
    public class ButtonEditor : SelectableEditor
    {
        SerializedProperty m_OnClickProperty;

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
            m_OnClickProperty = serializedObject.FindProperty("m_OnClick");
        }

        /// <summary>
        /// Draws the Inspector for the <see cref="Button"/> component.
        /// </summary>
        /// <remarks>
        /// Calls <see cref="SelectableEditor.OnInspectorGUI"/> to draw the <see cref="Selectable"/> properties, then draws the **On Click** events.
        /// </remarks>
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            EditorGUILayout.Space();

            serializedObject.Update();
            EditorGUILayout.PropertyField(m_OnClickProperty);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
