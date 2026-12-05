using UnityEngine;
using UnityEngine.UI;

namespace UnityEditor.UI
{
    /// <summary>
    /// Custom editor for RawImage.
    /// Extend this class to write a custom editor for a component derived from RawImage.
    /// </summary>
    /// <remarks>
    /// This editor displays the **Texture**, **Color**, **Material**, **Raycast Target**, **Raycast Padding**, **Maskable**, and **UV Rect** properties of the <see cref="RawImage"/>.
    /// When you assign a texture, it also displays a **Set Native Size** button.
    /// </remarks>
    [CustomEditor(typeof(RawImage), true)]
    [CanEditMultipleObjects]
    public class RawImageEditor : GraphicEditor
    {
        SerializedProperty m_Texture;
        SerializedProperty m_UVRect;
        GUIContent m_UVRectContent;

        /// <summary>
        /// Initializes the serialized properties and GUI content that the Inspector uses.
        /// </summary>
        /// <remarks>
        /// Unity calls this method when the editor is enabled.
        /// If you override this method, call the base implementation so that the Inspector draws correctly.
        /// </remarks>
        protected override void OnEnable()
        {
            base.OnEnable();

            // Note we have precedence for calling rectangle for just rect, even in the Inspector.
            // For example in the Camera component's Viewport Rect.
            // Hence sticking with Rect here to be consistent with corresponding property in the API.
            m_UVRectContent     = L10n.TextContent("UV Rect", null, null, null);

            m_Texture           = serializedObject.FindProperty("m_Texture");
            m_UVRect            = serializedObject.FindProperty("m_UVRect");

            SetShowNativeSize(true);
        }

        /// <summary>
        /// Draws the Inspector for the <see cref="RawImage"/> component.
        /// </summary>
        /// <remarks>
        /// Draws the **Texture**, **Color**, **Material**, **Raycast Target**, **Raycast Padding**, **Maskable**, and **UV Rect** properties.
        /// When you assign a texture, it also draws the **Set Native Size** button.
        /// </remarks>
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(m_Texture);

            AppearanceControlsGUI();
            RaycastControlsGUI();
            MaskableControlsGUI();
            EditorGUILayout.PropertyField(m_UVRect, m_UVRectContent);
            SetShowNativeSize(false);
            NativeSizeButtonGUI();

            serializedObject.ApplyModifiedProperties();
        }

        void SetShowNativeSize(bool instant)
        {
            base.SetShowNativeSize(m_Texture.objectReferenceValue != null, instant);
        }

        private static Rect Outer(RawImage rawImage)
        {
            Rect outer = rawImage.uvRect;
            outer.xMin *= rawImage.rectTransform.rect.width;
            outer.xMax *= rawImage.rectTransform.rect.width;
            outer.yMin *= rawImage.rectTransform.rect.height;
            outer.yMax *= rawImage.rectTransform.rect.height;
            return outer;
        }

        /// <summary>
        /// Checks whether the Inspector displays a preview of the <see cref="RawImage"/> texture.
        /// </summary>
        /// <returns><c>true</c> if the area of the texture that the **UV Rect** maps to the RectTransform has a width and height greater than zero.</returns>
        public override bool HasPreviewGUI()
        {
            RawImage rawImage = target as RawImage;
            if (rawImage == null)
                return false;

            var outer = Outer(rawImage);
            return outer.width > 0 && outer.height > 0;
        }

        /// <summary>
        /// Repaint this element constantly if it's a RenderTexture.
        /// </summary>
        /// <returns> True if the rawImage is not null and is RenderTexture; otherwise, false.</returns>
        public override bool RequiresConstantRepaint()
        {
            RawImage rawImage = target as RawImage;
            return rawImage != null && rawImage.mainTexture is RenderTexture;
        }

        /// <summary>
        /// Draws the texture of the <see cref="RawImage"/> in the preview area.
        /// </summary>
        /// <remarks>
        /// The preview uses the **UV Rect** of the RawImage and the color of its <see cref="CanvasRenderer"/>.
        /// </remarks>
        /// <param name="rect">Rectangle in which to draw the preview.</param>
        /// <param name="background">Background style of the preview area.</param>
        public override void OnPreviewGUI(Rect rect, GUIStyle background)
        {
            RawImage rawImage = target as RawImage;
            Texture tex = rawImage.mainTexture;

            if (tex == null)
                return;

            var outer = Outer(rawImage);
            SpriteDrawUtility.DrawSprite(tex, rect, outer, rawImage.uvRect, rawImage.canvasRenderer.GetColor());
        }

        /// <summary>
        /// Gets the information text that the preview area displays for the <see cref="RawImage"/>.
        /// </summary>
        /// <returns>A string that contains the width and height of the RawImage's RectTransform.</returns>
        public override string GetInfoString()
        {
            RawImage rawImage = target as RawImage;

            // Image size Text
            string text = string.Format("RawImage Size: {0}x{1}",
                Mathf.RoundToInt(Mathf.Abs(rawImage.rectTransform.rect.width)),
                Mathf.RoundToInt(Mathf.Abs(rawImage.rectTransform.rect.height)));

            return text;
        }
    }
}
