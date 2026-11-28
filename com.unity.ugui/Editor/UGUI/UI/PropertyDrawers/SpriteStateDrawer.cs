using UnityEngine;
using UnityEngine.UI;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace UnityEditor.UI
{
    /// <summary>
    /// Custom property drawer for the <see cref="SpriteState"/> type.
    /// </summary>
    /// <remarks>
    /// This drawer displays the sprites for the highlighted, pressed, selected, and disabled states of a <see cref="Selectable"/>.
    /// The **Inspector** window shows these fields when **Transition** is set to **Sprite Swap**.
    /// Unity uses this drawer automatically for every serialized field of type <see cref="SpriteState"/>. You don't need to reference this class in your code.
    /// It supports both IMGUI and UI Toolkit in the **Inspector** window.
    /// </remarks>
    /// <seealso cref="PropertyDrawer"/>
    /// <seealso cref="SpriteState"/>
    /// <seealso cref="Selectable"/>
    [CustomPropertyDrawer(typeof(SpriteState), true)]
    public class SpriteStateDrawer : PropertyDrawer
    {
        const string kHighlightedSprite = "m_HighlightedSprite";
        const string kPressedSprite = "m_PressedSprite";
        const string kSelectedSprite = "m_SelectedSprite";
        const string kDisabledSprite = "m_DisabledSprite";
        const string kVisualElementName = "SpriteState";

        /// <summary>
        /// Draws the property fields of a <see cref="SpriteState"/> in the **Inspector** window using IMGUI.
        /// </summary>
        /// <remarks>
        /// Draws one sprite field for each of the highlighted, pressed, selected, and disabled states.
        /// </remarks>
        /// <param name="rect">Rectangle on the screen in which to draw the property fields.</param>
        /// <param name="prop">Serialized <see cref="SpriteState"/> property to draw.</param>
        /// <param name="label">Label of the property.</param>
        public override void OnGUI(Rect rect, SerializedProperty prop, GUIContent label)
        {
            Rect drawRect = rect;
            drawRect.height = EditorGUIUtility.singleLineHeight;
            SerializedProperty highlightedSprite = prop.FindPropertyRelative(kHighlightedSprite);
            SerializedProperty pressedSprite = prop.FindPropertyRelative(kPressedSprite);
            SerializedProperty selectedSprite = prop.FindPropertyRelative(kSelectedSprite);
            SerializedProperty disabledSprite = prop.FindPropertyRelative(kDisabledSprite);

            EditorGUI.PropertyField(drawRect, highlightedSprite);
            drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            EditorGUI.PropertyField(drawRect, pressedSprite);
            drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            EditorGUI.PropertyField(drawRect, selectedSprite);
            drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            EditorGUI.PropertyField(drawRect, disabledSprite);
            drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
        }

        /// <summary>
        /// Calculates the height that the IMGUI property fields of a <see cref="SpriteState"/> need.
        /// </summary>
        /// <remarks>
        /// The height fits four fields, one for each state.
        /// </remarks>
        /// <param name="prop">Serialized <see cref="SpriteState"/> property to calculate the height for.</param>
        /// <param name="label">Label of the property.</param>
        /// <returns>The height in pixels.</returns>
        public override float GetPropertyHeight(SerializedProperty prop, GUIContent label)
        {
            return 4 * EditorGUIUtility.singleLineHeight + 3 * EditorGUIUtility.standardVerticalSpacing;
        }

        /// <summary>
        /// Creates the UI Toolkit property fields of a <see cref="SpriteState"/>.
        /// </summary>
        /// <remarks>
        /// Creates one <see cref="PropertyField"/> for each of the highlighted, pressed, selected, and disabled states.
        /// </remarks>
        /// <param name="property">Serialized <see cref="SpriteState"/> property to create the fields for.</param>
        /// <returns>A <see cref="VisualElement"/> that contains the property fields.</returns>
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var container = new VisualElement();
            container.name = kVisualElementName;

            var properties = new[]
            {
                property.FindPropertyRelative(kHighlightedSprite),
                property.FindPropertyRelative(kPressedSprite),
                property.FindPropertyRelative(kSelectedSprite),
                property.FindPropertyRelative(kDisabledSprite)
            };

            foreach (var prop in properties)
            {
                container.Add(new PropertyField(prop));
            }

            return container;
        }
    }
}
