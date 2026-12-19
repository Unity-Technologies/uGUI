using System;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

namespace TMPro
{
    // Caret, selection and editing served by the native text selection and editing services when the
    // text component uses the Advanced Text Generator. String positions are positions in the text, caret
    // positions are positions in the laid out text, and native maps between them through the rich text tags.
    // Escape sequences, text preprocessors and composition are not mapped.
    public partial class TMP_InputField
    {
        enum AdvancedTextMove
        {
            MoveLeft,
            MoveRight,
            SelectLeft,
            SelectRight,
            MoveWordLeft,
            MoveWordRight,
            SelectWordLeft,
            SelectWordRight,
            MoveUp,
            MoveDown,
            SelectUp,
            SelectDown,
            MoveTextStart,
            MoveTextEnd,
            SelectTextStart,
            SelectTextEnd,
            MoveLineStart,
            MoveLineEnd,
            SelectLineStart,
            SelectLineEnd,
            SelectCurrentWord,
            SelectAll,
        }

        enum AdvancedTextEdit
        {
            Backspace,
            Delete,
        }

        static int RunAdvancedTextMove(AdvancedTextMove move, IntPtr textGenerationInfo)
        {
            switch (move)
            {
                case AdvancedTextMove.MoveLeft: return TMPTextSelectionService.MoveLeft(textGenerationInfo);
                case AdvancedTextMove.MoveRight: return TMPTextSelectionService.MoveRight(textGenerationInfo);
                case AdvancedTextMove.SelectLeft: return TMPTextSelectionService.SelectLeft(textGenerationInfo);
                case AdvancedTextMove.SelectRight: return TMPTextSelectionService.SelectRight(textGenerationInfo);
                case AdvancedTextMove.MoveWordLeft: return TMPTextSelectionService.MoveWordLeft(textGenerationInfo);
                case AdvancedTextMove.MoveWordRight: return TMPTextSelectionService.MoveWordRight(textGenerationInfo);
                case AdvancedTextMove.SelectWordLeft: return TMPTextSelectionService.SelectWordLeft(textGenerationInfo);
                case AdvancedTextMove.SelectWordRight: return TMPTextSelectionService.SelectWordRight(textGenerationInfo);
                case AdvancedTextMove.MoveUp: return TMPTextSelectionService.MoveUp(textGenerationInfo);
                case AdvancedTextMove.MoveDown: return TMPTextSelectionService.MoveDown(textGenerationInfo);
                case AdvancedTextMove.SelectUp: return TMPTextSelectionService.SelectUp(textGenerationInfo);
                case AdvancedTextMove.SelectDown: return TMPTextSelectionService.SelectDown(textGenerationInfo);
                case AdvancedTextMove.MoveTextStart: return TMPTextSelectionService.MoveTextStart(textGenerationInfo);
                case AdvancedTextMove.MoveTextEnd: return TMPTextSelectionService.MoveTextEnd(textGenerationInfo);
                case AdvancedTextMove.SelectTextStart: return TMPTextSelectionService.SelectTextStart(textGenerationInfo);
                case AdvancedTextMove.SelectTextEnd: return TMPTextSelectionService.SelectTextEnd(textGenerationInfo);
                case AdvancedTextMove.MoveLineStart: return TMPTextSelectionService.MoveGraphicalLineStart(textGenerationInfo);
                case AdvancedTextMove.MoveLineEnd: return TMPTextSelectionService.MoveGraphicalLineEnd(textGenerationInfo);
                case AdvancedTextMove.SelectLineStart: return TMPTextSelectionService.SelectGraphicalLineStart(textGenerationInfo);
                case AdvancedTextMove.SelectLineEnd: return TMPTextSelectionService.SelectGraphicalLineEnd(textGenerationInfo);
                case AdvancedTextMove.SelectCurrentWord: return TMPTextSelectionService.SelectCurrentWord(textGenerationInfo);
                case AdvancedTextMove.SelectAll: return TMPTextSelectionService.SelectAll(textGenerationInfo);
                default: throw new ArgumentOutOfRangeException(nameof(move));
            }
        }

        static int RunAdvancedTextEdit(AdvancedTextEdit edit, IntPtr textGenerationInfo)
        {
            switch (edit)
            {
                case AdvancedTextEdit.Backspace: return TMPTextEditingService.Backspace(textGenerationInfo);
                case AdvancedTextEdit.Delete: return TMPTextEditingService.Delete(textGenerationInfo);
                default: throw new ArgumentOutOfRangeException(nameof(edit));
            }
        }

        bool m_IsAdvancedTextLabelDirty;

        bool isAdvancedTextEnabled => m_TextComponent != null && m_TextComponent.isAdvancedTextEnabled;

        // The mode is part of the shaping hash, so it is set before the first layout of the text component
        static void SetRichTextEditable(TMP_Text textComponent, bool editable)
        {
            if (textComponent != null)
                textComponent.m_IsRichTextEditable = editable;
        }

        void OnTextComponentChanged(TMP_Text previous)
        {
            SetRichTextEditable(previous, false);
            if (isActiveAndEnabled)
                SetRichTextEditable(m_TextComponent, true);
        }

        // A measure can leave the shared layout with other constraints, so it is always generated first.
        // Native skips the work when nothing changed.
        IntPtr GetAdvancedTextLayout()
        {
            if (m_TextComponent.m_TextGenerationInfo == IntPtr.Zero)
                m_TextComponent.m_TextGenerationInfo = TextGenerationInfo.Create(isPermanent: true);

            TMP_AdvancedTextGenerator.GenerateLayout(m_TextComponent);
            return m_TextComponent.m_TextGenerationInfo;
        }

        IntPtr GetAdvancedTextEditingLayout()
        {
            UpdateAdvancedTextLabelIfDirty();
            IntPtr textGenerationInfo = GetAdvancedTextLayout();
            TextEditingService.SetText(textGenerationInfo, text);
            return textGenerationInfo;
        }

        int GetAdvancedTextLogicalIndex(int rawIndex)
        {
            return TMPTextSelectionService.GetLogicalIndexFromRawIndex(GetAdvancedTextEditingLayout(), rawIndex);
        }

        int GetAdvancedTextRawIndex(int logicalIndex)
        {
            return TMPTextSelectionService.GetRawIndexFromLogicalIndex(GetAdvancedTextEditingLayout(), logicalIndex);
        }

        void UpdateAdvancedTextLabelIfDirty()
        {
            if (m_IsAdvancedTextLabelDirty)
                UpdateLabel();
        }

        IntPtr BeginAdvancedTextEdit()
        {
            IntPtr textGenerationInfo = GetAdvancedTextEditingLayout();
            TextSelectionService.SetCursorIndex(textGenerationInfo, m_StringSelectPosition);
            TextSelectionService.SetSelectIndex(textGenerationInfo, m_StringPosition);
            TMPTextEditingService.SetIsSelectAll(textGenerationInfo, m_isSelectAll);
            return textGenerationInfo;
        }

        bool EndAdvancedTextEdit(IntPtr textGenerationInfo, int flags)
        {
            bool textChanged = (flags & (int)EditingEventFlags.TextChanged) != 0;
            if (textChanged)
                m_Text = TextEditingService.GetText(textGenerationInfo);

            stringSelectPositionInternal = TextSelectionService.GetCursorIndex(textGenerationInfo);
            stringPositionInternal = TextSelectionService.GetSelectIndex(textGenerationInfo);
            m_IsCaretPositionDirty = true;
            return textChanged;
        }

        void EndAdvancedTextMove(IntPtr textGenerationInfo)
        {
            stringSelectPositionInternal = TextSelectionService.GetCursorIndex(textGenerationInfo);
            stringPositionInternal = TextSelectionService.GetSelectIndex(textGenerationInfo);
            caretSelectPositionInternal = TMPTextSelectionService.GetLogicalIndexFromRawIndex(textGenerationInfo, m_StringSelectPosition);
            caretPositionInternal = TMPTextSelectionService.GetLogicalIndexFromRawIndex(textGenerationInfo, m_StringPosition);
        }

        void SetAdvancedTextStringSelectPosition(int rawIndex, bool shift)
        {
            stringSelectPositionInternal = rawIndex;
            if (!shift)
                stringPositionInternal = rawIndex;
            caretSelectPositionInternal = GetCaretPositionFromStringIndex(stringSelectPositionInternal);
            caretPositionInternal = GetCaretPositionFromStringIndex(stringPositionInternal);
        }

        void MoveAdvancedText(AdvancedTextMove move)
        {
            IntPtr textGenerationInfo = BeginAdvancedTextEdit();
            RunAdvancedTextMove(move, textGenerationInfo);
            EndAdvancedTextMove(textGenerationInfo);
        }

        void EditAdvancedText(AdvancedTextEdit edit)
        {
            bool hadSelection = m_StringPosition != m_StringSelectPosition;
            IntPtr textGenerationInfo = BeginAdvancedTextEdit();
            bool textChanged = EndAdvancedTextEdit(textGenerationInfo, RunAdvancedTextEdit(edit, textGenerationInfo));
            if (hadSelection)
                m_isSelectAll = false;

            if (textChanged)
            {
                m_HasTextBeenRemoved = true;
                UpdateTouchKeyboardFromEditChanges();
                SendOnValueChangedAndUpdateLabel();
            }
        }

        void GetAdvancedTextSelectionRemovalRange(out int start, out int end)
        {
            TMPTextEditingService.GetSelectionRemovalRange(BeginAdvancedTextEdit(), out start, out end);
        }

        void DeleteAdvancedTextSelection()
        {
            IntPtr textGenerationInfo = BeginAdvancedTextEdit();
            EndAdvancedTextEdit(textGenerationInfo, TMPTextEditingService.DeleteSelection(textGenerationInfo));
            m_isSelectAll = false;
        }

        void InsertAdvancedText(char c)
        {
            ReadOnlySpan<char> insert = stackalloc char[] { c };

            IntPtr textGenerationInfo = BeginAdvancedTextEdit();
            bool textChanged = EndAdvancedTextEdit(textGenerationInfo, TMPTextEditingService.DeleteSelection(textGenerationInfo));
            if (characterLimit <= 0 || text.Length < characterLimit)
                textChanged |= EndAdvancedTextEdit(textGenerationInfo, TMPTextEditingService.ReplaceSelection(textGenerationInfo, insert));

            if (textChanged)
            {
                m_IsAdvancedTextLabelDirty = true;
                m_isSelectAll = false;
                UpdateTouchKeyboardFromEditChanges();
                SendOnValueChanged();
            }
        }

        void MoveAdvancedTextPage(bool up, bool shift)
        {
            IntPtr textGenerationInfo = BeginAdvancedTextEdit();
            float viewportHeight = m_TextViewport != null ? m_TextViewport.rect.height : m_TextComponent.rectTransform.rect.height;
            float pageHeight = viewportHeight / TMP_AdvancedTextGenerator.GetPositionScale(m_TextComponent);
            if (up)
            {
                if (shift)
                    TMPTextSelectionService.SelectPageUp(textGenerationInfo, pageHeight);
                else
                    TMPTextSelectionService.MovePageUp(textGenerationInfo, pageHeight);
            }
            else
            {
                if (shift)
                    TMPTextSelectionService.SelectPageDown(textGenerationInfo, pageHeight);
                else
                    TMPTextSelectionService.MovePageDown(textGenerationInfo, pageHeight);
            }
            EndAdvancedTextMove(textGenerationInfo);
        }

        // Returns textLength when the laid out text fits in the line limit.
        int GetAdvancedTextLineLimitEnd(int textLength)
        {
            IntPtr textGenerationInfo = GetAdvancedTextLayout();
            if (TextGenerationInfo.GetLineCount(textGenerationInfo) <= m_LineLimit)
                return textLength;

            return GetAdvancedTextRawIndex(TextGenerationInfo.GetLineStartIndex(textGenerationInfo, m_LineLimit));
        }

        int GetAdvancedTextLineCount()
        {
            return TextGenerationInfo.GetLineCount(GetAdvancedTextLayout());
        }

        // The top of the first line in the text component's local space.
        float GetAdvancedTextFirstLineTop()
        {
            GetAdvancedTextCaretLocalLine(0, out Vector2 lineBottom, out float lineHeight);
            return lineBottom.y + lineHeight;
        }

        // The horizontal caret positions at the start and the end of the text, in the text component's local space.
        void GetAdvancedTextHorizontalExtent(out float start, out float end)
        {
            GetAdvancedTextCaretLocalLine(0, out Vector2 startPosition, out _);

            int endIndex = TextGenerationInfo.GetParsedTextLength(m_TextComponent.m_TextGenerationInfo);
            GetAdvancedTextCaretLocalLine(endIndex, out Vector2 endPosition, out _);

            start = startPosition.x;
            end = endPosition.x;
        }

        void GetAdvancedTextCaretLocalLine(int logicalIndex, out Vector2 startPosition, out float height)
        {
            IntPtr textGenerationInfo = GetAdvancedTextLayout();

            // The native caret position is the bottom of its line.
            Vector2 lineBottom = TextSelectionService.GetCursorPositionFromLogicalIndex(textGenerationInfo, logicalIndex);
            float lineHeight = TextSelectionService.GetCharacterHeightFromIndex(textGenerationInfo, logicalIndex);

            startPosition = TMP_AdvancedTextGenerator.NativeToLocalPosition(m_TextComponent, lineBottom);
            height = lineHeight * TMP_AdvancedTextGenerator.GetPositionScale(m_TextComponent);
        }

        void GenerateAdvancedTextHighlight(VertexHelper vbo)
        {
            IntPtr textGenerationInfo = GetAdvancedTextEditingLayout();

            int stringAnchor = stringPositionInternal;
            int stringFocus = stringSelectPositionInternal;
            if (m_SoftKeyboard != null && compositionLength == 0)
                m_SoftKeyboard.selection = new RangeInt(Mathf.Min(stringAnchor, stringFocus), Mathf.Abs(stringFocus - stringAnchor));

            int anchor = TMPTextSelectionService.GetLogicalIndexFromRawIndex(textGenerationInfo, stringAnchor);
            int focus = TMPTextSelectionService.GetLogicalIndexFromRawIndex(textGenerationInfo, stringFocus);
            m_CaretPosition = anchor;
            m_CaretSelectPosition = focus;

            GetAdvancedTextCaretLocalLine(focus, out Vector2 caretPosition, out float caretHeight);
            AdjustRectTransformRelativeToViewport(caretPosition, caretHeight, true);

            Rect[] rectangles = TextSelectionService.GetHighlightRectangles(textGenerationInfo, focus, anchor);

            UIVertex vert = UIVertex.simpleVert;
            vert.uv0 = Vector2.zero;
            vert.color = selectionColor;

            foreach (var rectangle in rectangles)
            {
                Vector2 topLeft = TMP_AdvancedTextGenerator.NativeToLocalPosition(m_TextComponent, rectangle.min);
                Vector2 bottomRight = TMP_AdvancedTextGenerator.NativeToLocalPosition(m_TextComponent, rectangle.max);

                int startIndex = vbo.currentVertCount;
                vert.position = new Vector3(topLeft.x, bottomRight.y, 0.0f);
                vbo.AddVert(vert);
                vert.position = new Vector3(bottomRight.x, bottomRight.y, 0.0f);
                vbo.AddVert(vert);
                vert.position = new Vector3(bottomRight.x, topLeft.y, 0.0f);
                vbo.AddVert(vert);
                vert.position = new Vector3(topLeft.x, topLeft.y, 0.0f);
                vbo.AddVert(vert);

                vbo.AddTriangle(startIndex, startIndex + 1, startIndex + 2);
                vbo.AddTriangle(startIndex + 2, startIndex + 3, startIndex + 0);
            }
        }

        int GetAdvancedTextRawIndexFromScreenPosition(Vector2 screenPosition, Camera eventCamera)
        {
            IntPtr textGenerationInfo = GetAdvancedTextEditingLayout();
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(m_TextComponent.rectTransform, screenPosition, eventCamera, out Vector2 localPosition))
                return stringSelectPositionInternal;

            Vector2 nativePosition = TMP_AdvancedTextGenerator.LocalToNativePosition(m_TextComponent, localPosition);
            return TMPTextSelectionService.GetCursorRawIndexFromPosition(textGenerationInfo, nativePosition);
        }
    }
}
