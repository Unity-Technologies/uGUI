using System;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

namespace TMPro
{
    // Caret, selection and editing served by the native text selection and editing services when the
    // text component uses the Advanced Text Generator. Layout queries use positions in the laid out text,
    // which only match the raw string when there is no markup, escape sequence, preprocessing or composition.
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
                case AdvancedTextMove.MoveLeft: return TextSelectionService.MoveLeft(textGenerationInfo);
                case AdvancedTextMove.MoveRight: return TextSelectionService.MoveRight(textGenerationInfo);
                case AdvancedTextMove.SelectLeft: return TextSelectionService.SelectLeft(textGenerationInfo);
                case AdvancedTextMove.SelectRight: return TextSelectionService.SelectRight(textGenerationInfo);
                case AdvancedTextMove.MoveWordLeft: return TextSelectionService.MoveWordLeft(textGenerationInfo);
                case AdvancedTextMove.MoveWordRight: return TextSelectionService.MoveWordRight(textGenerationInfo);
                case AdvancedTextMove.SelectWordLeft: return TextSelectionService.SelectWordLeft(textGenerationInfo);
                case AdvancedTextMove.SelectWordRight: return TextSelectionService.SelectWordRight(textGenerationInfo);
                case AdvancedTextMove.MoveUp: return TextSelectionService.MoveUp(textGenerationInfo);
                case AdvancedTextMove.MoveDown: return TextSelectionService.MoveDown(textGenerationInfo);
                case AdvancedTextMove.SelectUp: return TextSelectionService.SelectUp(textGenerationInfo);
                case AdvancedTextMove.SelectDown: return TextSelectionService.SelectDown(textGenerationInfo);
                case AdvancedTextMove.MoveTextStart: return TextSelectionService.MoveTextStart(textGenerationInfo);
                case AdvancedTextMove.MoveTextEnd: return TextSelectionService.MoveTextEnd(textGenerationInfo);
                case AdvancedTextMove.SelectTextStart: return TextSelectionService.SelectTextStart(textGenerationInfo);
                case AdvancedTextMove.SelectTextEnd: return TextSelectionService.SelectTextEnd(textGenerationInfo);
                case AdvancedTextMove.MoveLineStart: return TextSelectionService.MoveGraphicalLineStart(textGenerationInfo);
                case AdvancedTextMove.MoveLineEnd: return TextSelectionService.MoveGraphicalLineEnd(textGenerationInfo);
                case AdvancedTextMove.SelectLineStart: return TextSelectionService.SelectGraphicalLineStart(textGenerationInfo);
                case AdvancedTextMove.SelectLineEnd: return TextSelectionService.SelectGraphicalLineEnd(textGenerationInfo);
                case AdvancedTextMove.SelectCurrentWord: return TextSelectionService.SelectCurrentWord(textGenerationInfo);
                case AdvancedTextMove.SelectAll: return TextSelectionService.SelectAll(textGenerationInfo);
                default: throw new ArgumentOutOfRangeException(nameof(move));
            }
        }

        static int RunAdvancedTextEdit(AdvancedTextEdit edit, IntPtr textGenerationInfo)
        {
            switch (edit)
            {
                case AdvancedTextEdit.Backspace: return TextEditingService.Backspace(textGenerationInfo);
                case AdvancedTextEdit.Delete: return TextEditingService.Delete(textGenerationInfo);
                default: throw new ArgumentOutOfRangeException(nameof(edit));
            }
        }

        bool isAdvancedTextEnabled => m_TextComponent != null && m_TextComponent.isAdvancedTextEnabled;

        // A measure can leave the shared layout with other constraints, so it is always generated first.
        // Native skips the work when nothing changed.
        IntPtr GetAdvancedTextLayout()
        {
            if (m_TextComponent.m_TextGenerationInfo == IntPtr.Zero)
                m_TextComponent.m_TextGenerationInfo = TextGenerationInfo.Create(isPermanent: true);

            TMP_AdvancedTextGenerator.GenerateLayout(m_TextComponent);
            return m_TextComponent.m_TextGenerationInfo;
        }

        void SyncSelectionToAdvancedText(IntPtr textGenerationInfo)
        {
            TextEditingService.SetText(textGenerationInfo, text);

            TextSelectionService.SetCursorIndex(textGenerationInfo, m_StringSelectPosition);
            TextSelectionService.SetSelectIndex(textGenerationInfo, m_StringPosition);
        }

        void SyncSelectionFromAdvancedText(IntPtr textGenerationInfo)
        {
            stringSelectPositionInternal = caretSelectPositionInternal = TextSelectionService.GetCursorIndex(textGenerationInfo);
            stringPositionInternal = caretPositionInternal = TextSelectionService.GetSelectIndex(textGenerationInfo);
        }

        IntPtr BeginAdvancedTextEdit()
        {
            IntPtr textGenerationInfo = GetAdvancedTextLayout();
            SyncSelectionToAdvancedText(textGenerationInfo);
            return textGenerationInfo;
        }

        bool EndAdvancedTextEdit(IntPtr textGenerationInfo, int flags)
        {
            bool textChanged = (flags & (int)EditingEventFlags.TextChanged) != 0;
            if (textChanged)
                m_Text = TextEditingService.GetText(textGenerationInfo);

            SyncSelectionFromAdvancedText(textGenerationInfo);
            return textChanged;
        }

        void MoveAdvancedText(AdvancedTextMove move)
        {
            IntPtr textGenerationInfo = BeginAdvancedTextEdit();
            EndAdvancedTextEdit(textGenerationInfo, RunAdvancedTextMove(move, textGenerationInfo));
        }

        void EditAdvancedText(AdvancedTextEdit edit)
        {
            IntPtr textGenerationInfo = BeginAdvancedTextEdit();
            if (EndAdvancedTextEdit(textGenerationInfo, RunAdvancedTextEdit(edit, textGenerationInfo)))
            {
                m_HasTextBeenRemoved = true;
                UpdateTouchKeyboardFromEditChanges();
                SendOnValueChangedAndUpdateLabel();
            }
        }

        void DeleteAdvancedTextSelection()
        {
            IntPtr textGenerationInfo = BeginAdvancedTextEdit();
            EndAdvancedTextEdit(textGenerationInfo, TextEditingService.DeleteSelection(textGenerationInfo));
            m_isSelectAll = false;
        }

        void InsertAdvancedText(char c)
        {
            ReadOnlySpan<char> insert = stackalloc char[] { c };

            IntPtr textGenerationInfo = BeginAdvancedTextEdit();
            int selectionLength = Mathf.Abs(m_StringSelectPosition - m_StringPosition);
            bool fits = characterLimit <= 0 || text.Length - selectionLength + insert.Length <= characterLimit;
            int flags = fits ? TextEditingService.ReplaceSelection(textGenerationInfo, insert) : TextEditingService.DeleteSelection(textGenerationInfo);
            if (EndAdvancedTextEdit(textGenerationInfo, flags))
            {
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
            int flags = up
                ? (shift ? TextSelectionService.SelectPageUp(textGenerationInfo, pageHeight) : TextSelectionService.MovePageUp(textGenerationInfo, pageHeight))
                : (shift ? TextSelectionService.SelectPageDown(textGenerationInfo, pageHeight) : TextSelectionService.MovePageDown(textGenerationInfo, pageHeight));
            EndAdvancedTextEdit(textGenerationInfo, flags);
        }

        // Returns textLength when the laid out text fits in the line limit.
        int GetAdvancedTextLineLimitEnd(int textLength)
        {
            IntPtr textGenerationInfo = GetAdvancedTextLayout();
            if (TextGenerationInfo.GetLineCount(textGenerationInfo) <= m_LineLimit)
                return textLength;

            return TextGenerationInfo.GetLineStartIndex(textGenerationInfo, m_LineLimit);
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

        // ATG caret positions are positions in the raw string.
        int MapAdvancedTextIndex(int index)
        {
            return Mathf.Clamp(index, 0, text.Length);
        }

        bool IsAdvancedTextCaretAfterVisibleCharacter(int logicalIndex)
        {
            string displayedText = m_TextComponent.text;
            return logicalIndex <= 0 || logicalIndex > displayedText.Length || !char.IsWhiteSpace(displayedText[logicalIndex - 1]);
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
            IntPtr textGenerationInfo = GetAdvancedTextLayout();

            int anchor = stringPositionInternal;
            int focus = stringSelectPositionInternal;
            m_CaretPosition = anchor;
            m_CaretSelectPosition = focus;

            if (m_SoftKeyboard != null && compositionLength == 0)
                m_SoftKeyboard.selection = new RangeInt(Mathf.Min(anchor, focus), Mathf.Abs(focus - anchor));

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

        int GetAdvancedTextIndexFromScreenPosition(Vector2 screenPosition, Camera eventCamera)
        {
            IntPtr textGenerationInfo = GetAdvancedTextLayout();
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(m_TextComponent.rectTransform, screenPosition, eventCamera, out Vector2 localPosition))
                return stringSelectPositionInternal;

            Vector2 nativePosition = TMP_AdvancedTextGenerator.LocalToNativePosition(m_TextComponent, localPosition);
            return Mathf.Clamp(TextSelectionService.GetCursorLogicalIndexFromPosition(textGenerationInfo, nativePosition), 0, text.Length);
        }
    }
}
