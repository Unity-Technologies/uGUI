using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace UnityEditor.UI
{
    /// <summary>
    /// Custom property drawer for the <see cref="AnimationTriggers"/> type.
    /// </summary>
    /// <remarks>
    /// This drawer displays the names of the Animator Controller trigger parameters that a <see cref="Selectable"/> sets for its normal, highlighted, pressed, selected, and disabled states.
    /// The **Inspector** window shows these fields when **Transition** is set to **Animation**.
    /// Unity uses this drawer automatically for every serialized field of type <see cref="AnimationTriggers"/>, including fields of derived types. You don't need to reference this class in your code.
    /// It supports both IMGUI and UI Toolkit in the **Inspector** window.
    /// </remarks>
    /// <seealso cref="PropertyDrawer"/>
    /// <seealso cref="AnimationTriggers"/>
    /// <seealso cref="Selectable"/>
    [CustomPropertyDrawer(typeof(AnimationTriggers), true)]
    public class AnimationTriggersDrawer : PropertyDrawer
    {
        const string kNormalTrigger = "m_NormalTrigger";
        const string kHighlightedTrigger = "m_HighlightedTrigger";
        const string kPressedTrigger = "m_PressedTrigger";
        const string kSelectedTrigger = "m_SelectedTrigger";
        const string kDisabledTrigger = "m_DisabledTrigger";

        /// <summary>
        /// Draws the property fields of an <see cref="AnimationTriggers"/> in the **Inspector** window using IMGUI.
        /// </summary>
        /// <remarks>
        /// Draws one trigger name field for each selection state.
        /// </remarks>
        /// <param name="rect">Rectangle on the screen in which to draw the property fields.</param>
        /// <param name="prop">Serialized <see cref="AnimationTriggers"/> property to draw.</param>
        /// <param name="label">Label of the property.</param>
        public override void OnGUI(Rect rect, SerializedProperty prop, GUIContent label)
        {
            Rect drawRect = rect;
            drawRect.height = EditorGUIUtility.singleLineHeight;

            SerializedProperty normalTrigger = prop.FindPropertyRelative(kNormalTrigger);
            SerializedProperty higlightedTrigger = prop.FindPropertyRelative(kHighlightedTrigger);
            SerializedProperty pressedTrigger = prop.FindPropertyRelative(kPressedTrigger);
            SerializedProperty selectedTrigger = prop.FindPropertyRelative(kSelectedTrigger);
            SerializedProperty disabledTrigger = prop.FindPropertyRelative(kDisabledTrigger);

            EditorGUI.PropertyField(drawRect, normalTrigger);
            drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            EditorGUI.PropertyField(drawRect, higlightedTrigger);
            drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            EditorGUI.PropertyField(drawRect, pressedTrigger);
            drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            EditorGUI.PropertyField(drawRect, selectedTrigger);
            drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            EditorGUI.PropertyField(drawRect, disabledTrigger);
        }

        /// <summary>
        /// Calculates the height that the IMGUI property fields of an <see cref="AnimationTriggers"/> need.
        /// </summary>
        /// <remarks>
        /// The height fits five fields, one for each selection state.
        /// </remarks>
        /// <param name="prop">Serialized <see cref="AnimationTriggers"/> property to calculate the height for.</param>
        /// <param name="label">Label of the property.</param>
        /// <returns>The height in pixels.</returns>
        public override float GetPropertyHeight(SerializedProperty prop, GUIContent label)
        {
            return 5 * EditorGUIUtility.singleLineHeight + 4 * EditorGUIUtility.standardVerticalSpacing;
        }

        /// <summary>
        /// Creates the UI Toolkit property fields of an <see cref="AnimationTriggers"/>.
        /// </summary>
        /// <remarks>
        /// Creates one <see cref="PropertyField"/> for each selection state.
        /// </remarks>
        /// <param name="property">Serialized <see cref="AnimationTriggers"/> property to create the fields for.</param>
        /// <returns>A <see cref="VisualElement"/> that contains the property fields.</returns>
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var container = new VisualElement();

            var properties = new[]
            {
                property.FindPropertyRelative(kNormalTrigger),
                property.FindPropertyRelative(kHighlightedTrigger),
                property.FindPropertyRelative(kPressedTrigger),
                property.FindPropertyRelative(kSelectedTrigger),
                property.FindPropertyRelative(kDisabledTrigger),
            };

            foreach (var prop in properties)
            {
                var field = new PropertyField(prop);
                container.Add(field);
            }

            return container;
        }
    }
}
