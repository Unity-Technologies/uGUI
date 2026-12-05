using UnityEngine.UI;

namespace UnityEditor.UI
{
    /// <summary>
    /// Custom Editor for the Mask component.
    /// Extend this class to write a custom editor for a component derived from Mask.
    /// </summary>
    /// <remarks>
    /// This editor displays the **Show Mask Graphic** property of the <see cref="Mask"/>.
    /// The Inspector displays a warning if the <see cref="Graphic"/> on the same GameObject is disabled, because the mask has no effect in that case.
    /// </remarks>
    [CustomEditor(typeof(Mask), true)]
    [CanEditMultipleObjects]
    public class MaskEditor : Editor
    {
        SerializedProperty m_ShowMaskGraphic;

        /// <summary>
        /// Initializes the serialized properties that the Inspector uses.
        /// </summary>
        /// <remarks>
        /// Unity calls this method when the editor is enabled.
        /// If you override this method, call the base implementation so that the Inspector draws correctly.
        /// </remarks>
        protected virtual void OnEnable()
        {
            m_ShowMaskGraphic = serializedObject.FindProperty("m_ShowMaskGraphic");
        }

        /// <summary>
        /// Draws the Inspector for the <see cref="Mask"/> component.
        /// </summary>
        /// <remarks>
        /// Draws the **Show Mask Graphic** property.
        /// If the <see cref="Graphic"/> on the same GameObject is disabled, also draws a warning that masking is disabled.
        /// </remarks>
        public override void OnInspectorGUI()
        {
            var graphic = (target as Mask).GetComponent<Graphic>();

            if (graphic && !graphic.IsActive())
                EditorGUILayout.HelpBox("Masking disabled due to Graphic component being disabled.", MessageType.Warning);

            serializedObject.Update();
            EditorGUILayout.PropertyField(m_ShowMaskGraphic);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
