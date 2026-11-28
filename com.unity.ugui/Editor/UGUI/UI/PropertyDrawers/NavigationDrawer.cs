using System;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace UnityEditor.UI
{
    /// <summary>
    /// Custom property drawer for the <see cref="Navigation"/> type.
    /// </summary>
    /// <remarks>
    /// This drawer displays the navigation mode of a <see cref="Selectable"/> and the fields that apply to the selected mode.
    /// When the mode is **Horizontal** or **Vertical**, it displays the **Wrap Around** field.
    /// When the mode is **Explicit**, it displays the **Select On Up**, **Select On Down**, **Select On Left**, and **Select On Right** fields.
    /// **None** and **Automatic** modes display no additional fields.
    /// Unity uses this drawer automatically for every serialized field of type <see cref="Navigation"/>. You don't need to reference this class in your code.
    /// It supports both IMGUI and UI Toolkit in the **Inspector** window.
    /// </remarks>
    /// <seealso cref="PropertyDrawer"/>
    /// <seealso cref="Navigation"/>
    /// <seealso cref="Selectable"/>
    [CustomPropertyDrawer(typeof(Navigation), true)]
    public class NavigationDrawer : PropertyDrawer
    {
        const string kNavigation = "Navigation";

        const string kModeProp = "m_Mode";
        const string kWrapAroundProp = "m_WrapAround";
        const string kSelectOnUpProp = "m_SelectOnUp";
        const string kSelectOnDownProp = "m_SelectOnDown";
        const string kSelectOnLeftProp = "m_SelectOnLeft";
        const string kSelectOnRightProp = "m_SelectOnRight";

        const string kHiddenClass = "unity-ui-navigation-hidden";

        private class Styles
        {
            readonly public GUIContent navigationContent;

            public Styles()
            {
                navigationContent = L10n.TextContent(kNavigation, null, null, null);
            }
        }

        private static Styles s_Styles = null;

        /// <summary>
        /// Draws the property fields of a <see cref="Navigation"/> in the **Inspector** window using IMGUI.
        /// </summary>
        /// <remarks>
        /// Draws the **Navigation** mode field, followed by the fields that apply to the selected mode.
        /// </remarks>
        /// <param name="pos">Rectangle on the screen in which to draw the property fields.</param>
        /// <param name="prop">Serialized <see cref="Navigation"/> property to draw.</param>
        /// <param name="label">Label of the property.</param>
        public override void OnGUI(Rect pos, SerializedProperty prop, GUIContent label)
        {
            if (s_Styles == null)
                s_Styles = new Styles();

            Rect drawRect = pos;
            drawRect.height = EditorGUIUtility.singleLineHeight;

            SerializedProperty navigation = prop.FindPropertyRelative(kModeProp);
            SerializedProperty wrapAround = prop.FindPropertyRelative(kWrapAroundProp);
            Navigation.Mode navMode = GetNavigationMode(navigation);

            EditorGUI.PropertyField(drawRect, navigation, s_Styles.navigationContent);

            ++EditorGUI.indentLevel;

            drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;

            switch (navMode)
            {
                case Navigation.Mode.Horizontal:
                case Navigation.Mode.Vertical:
                {
                    EditorGUI.PropertyField(drawRect, wrapAround);
                    drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
                }
                break;
                case Navigation.Mode.Explicit:
                {
                    SerializedProperty selectOnUp = prop.FindPropertyRelative(kSelectOnUpProp);
                    SerializedProperty selectOnDown = prop.FindPropertyRelative(kSelectOnDownProp);
                    SerializedProperty selectOnLeft = prop.FindPropertyRelative(kSelectOnLeftProp);
                    SerializedProperty selectOnRight = prop.FindPropertyRelative(kSelectOnRightProp);

                    EditorGUI.PropertyField(drawRect, selectOnUp);
                    drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
                    EditorGUI.PropertyField(drawRect, selectOnDown);
                    drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
                    EditorGUI.PropertyField(drawRect, selectOnLeft);
                    drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
                    EditorGUI.PropertyField(drawRect, selectOnRight);
                    drawRect.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
                }
                break;
            }

            --EditorGUI.indentLevel;
        }

        static Navigation.Mode GetNavigationMode(SerializedProperty navigation)
        {
            return (Navigation.Mode)navigation.enumValueIndex;
        }

        /// <summary>
        /// Calculates the height that the IMGUI property fields of a <see cref="Navigation"/> need.
        /// </summary>
        /// <remarks>
        /// The height depends on the selected navigation mode. **Horizontal** and **Vertical** modes add the **Wrap Around** field, and **Explicit** mode adds four **Select On** fields.
        /// </remarks>
        /// <param name="prop">Serialized <see cref="Navigation"/> property to calculate the height for.</param>
        /// <param name="label">Label of the property.</param>
        /// <returns>The height in pixels.</returns>
        public override float GetPropertyHeight(SerializedProperty prop, GUIContent label)
        {
            SerializedProperty navigation = prop.FindPropertyRelative(kModeProp);
            if (navigation == null)
                return EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;

            Navigation.Mode navMode = GetNavigationMode(navigation);

            switch (navMode)
            {
                case Navigation.Mode.None:
                    return EditorGUIUtility.singleLineHeight;
                case Navigation.Mode.Horizontal:
                case Navigation.Mode.Vertical:
                    return 2 * EditorGUIUtility.singleLineHeight + 2 * EditorGUIUtility.standardVerticalSpacing;
                case Navigation.Mode.Explicit:
                    return 5 * EditorGUIUtility.singleLineHeight + 5 * EditorGUIUtility.standardVerticalSpacing;
                default:
                    return EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            }
        }

        PropertyField PrepareField(VisualElement parent, string propertyPath, bool hideable = true, string label = null)
        {
            var field = new PropertyField(null, label) { bindingPath = propertyPath };
            if (hideable) field.AddToClassList(kHiddenClass);
            parent.Add(field);
            return field;
        }

        /// <summary>
        /// Creates the UI Toolkit property fields of a <see cref="Navigation"/>.
        /// </summary>
        /// <remarks>
        /// Creates fields for all navigation settings and shows only the fields that apply to the selected navigation mode.
        /// </remarks>
        /// <param name="property">Serialized <see cref="Navigation"/> property to create the fields for.</param>
        /// <returns>A <see cref="VisualElement"/> that contains the property fields.</returns>
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var container = new VisualElement() { name = kNavigation };
            var indented = new VisualElement() { name = "Indent" };

            indented.AddToClassList("unity-ui-navigation-indent");

            var navigation = PrepareField(container, kModeProp, false, kNavigation);
            var wrapAround = PrepareField(indented, kWrapAroundProp);
            var selectOnUp = PrepareField(indented, kSelectOnUpProp);
            var selectOnDown = PrepareField(indented, kSelectOnDownProp);
            var selectOnLeft = PrepareField(indented, kSelectOnLeftProp);
            var selectOnRight = PrepareField(indented, kSelectOnRightProp);

            Action<Navigation.Mode> callback = (value) =>
            {
                wrapAround.EnableInClassList(kHiddenClass, value != Navigation.Mode.Vertical && value != Navigation.Mode.Horizontal);
                selectOnUp.EnableInClassList(kHiddenClass, value != Navigation.Mode.Explicit);
                selectOnDown.EnableInClassList(kHiddenClass, value != Navigation.Mode.Explicit);
                selectOnLeft.EnableInClassList(kHiddenClass, value != Navigation.Mode.Explicit);
                selectOnRight.EnableInClassList(kHiddenClass, value != Navigation.Mode.Explicit);
            };

            navigation.RegisterValueChangeCallback((e) => callback.Invoke((Navigation.Mode)e.changedProperty.enumValueIndex));
            callback.Invoke((Navigation.Mode)property.FindPropertyRelative(kModeProp).enumValueFlag);

            container.Add(indented);
            return container;
        }
    }
}
