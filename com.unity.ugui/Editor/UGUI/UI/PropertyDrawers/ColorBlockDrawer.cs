using UnityEngine;
using UnityEngine.UI;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace UnityEditor.UI
{
    /// <summary>
    /// Custom property drawer for the <see cref="ColorBlock"/> type.
    /// </summary>
    /// <remarks>
    /// This drawer displays the colors for the normal, highlighted, pressed, selected, and disabled states of a <see cref="Selectable"/>, followed by the **Color Multiplier** and **Fade Duration** fields.
    /// The **Inspector** window shows these fields when **Transition** is set to **Color Tint**.
    /// Unity uses this drawer automatically for every serialized field of type <see cref="ColorBlock"/>. You don't need to reference this class in your code.
    /// It supports both IMGUI and UI Toolkit in the **Inspector** window.
    /// </remarks>
    /// <seealso cref="PropertyDrawer"/>
    /// <seealso cref="ColorBlock"/>
    /// <seealso cref="Selectable"/>
    [CustomPropertyDrawer(typeof(ColorBlock), true)]
    public class ColorBlockDrawer : PropertyDrawer
    {
        const string kNormalColor = "m_NormalColor";
        const string kHighlightedColor = "m_HighlightedColor";
        const string kPressedColor = "m_PressedColor";
        const string kSelectedColor = "m_SelectedColor";
        const string kDisabledColor = "m_DisabledColor";
        const string kColorMultiplier = "m_ColorMultiplier";
        const string kFadeDuration = "m_FadeDuration";

        /// <summary>
        /// Draws the property fields of a <see cref="ColorBlock"/> in the **Inspector** window using IMGUI.
        /// </summary>
        /// <remarks>
        /// Draws one color field for each selection state, followed by the **Color Multiplier** and **Fade Duration** fields.
        /// </remarks>
        /// <param name="rect">Rectangle on the screen in which to draw the property fields.</param>
        /// <param name="prop">Serialized <see cref="ColorBlock"/> property to draw.</param>
        /// <param name="label">Label of the property.</param>
        public override void OnGUI(Rect rect, SerializedProperty prop, GUIContent label)
        {
            Rect drawRect = rect;
            drawRect.height = EditorGUIUtility.singleLineHeight;

            SerializedProperty normalColor = prop.FindPropertyRelative(kNormalColor);
            SerializedProperty highlighted = prop.FindPropertyRelative(kHighlightedColor);
            SerializedProperty pressedColor = prop.FindPropertyRelative(kPressedColor);
            SerializedProperty selectedColor = prop.FindPropertyRelative(kSelectedColor);
            SerializedProperty disabledColor = prop.FindPropertyRelative(kDisabledColor);
            SerializedProperty colorMultiplier = prop.FindPropertyRelative(kColorMultiplier);
            SerializedProperty fadeDuration = prop.FindPropertyRelative(kFadeDuration);

            EditorGUI.PropertyField(drawRect, normalColor);
            drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            EditorGUI.PropertyField(drawRect, highlighted);
            drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            EditorGUI.PropertyField(drawRect, pressedColor);
            drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            EditorGUI.PropertyField(drawRect, selectedColor);
            drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            EditorGUI.PropertyField(drawRect, disabledColor);
            drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            EditorGUI.PropertyField(drawRect, colorMultiplier);
            drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            EditorGUI.PropertyField(drawRect, fadeDuration);
        }

        /// <summary>
        /// Calculates the height that the IMGUI property fields of a <see cref="ColorBlock"/> need.
        /// </summary>
        /// <remarks>
        /// The height fits seven fields: one color field for each selection state, plus **Color Multiplier** and **Fade Duration**.
        /// </remarks>
        /// <param name="prop">Serialized <see cref="ColorBlock"/> property to calculate the height for.</param>
        /// <param name="label">Label of the property.</param>
        /// <returns>The height in pixels.</returns>
        public override float GetPropertyHeight(SerializedProperty prop, GUIContent label)
        {
            return 7 * EditorGUIUtility.singleLineHeight + 6 * EditorGUIUtility.standardVerticalSpacing;
        }

        /// <summary>
        /// Creates the UI Toolkit property fields of a <see cref="ColorBlock"/>.
        /// </summary>
        /// <remarks>
        /// Creates one <see cref="PropertyField"/> for each selection state color, plus the **Color Multiplier** and **Fade Duration** fields.
        /// </remarks>
        /// <param name="property">Serialized <see cref="ColorBlock"/> property to create the fields for.</param>
        /// <returns>A <see cref="VisualElement"/> that contains the property fields.</returns>
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            VisualElement container = new VisualElement();

            var properties = new[]
            {
                property.FindPropertyRelative(kNormalColor),
                property.FindPropertyRelative(kHighlightedColor),
                property.FindPropertyRelative(kPressedColor),
                property.FindPropertyRelative(kSelectedColor),
                property.FindPropertyRelative(kDisabledColor),
                property.FindPropertyRelative(kColorMultiplier),
                property.FindPropertyRelative(kFadeDuration)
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
