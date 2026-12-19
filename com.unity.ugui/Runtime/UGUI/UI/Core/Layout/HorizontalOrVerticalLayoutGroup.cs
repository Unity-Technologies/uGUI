using System.Collections.Generic;
using UnityEngine.Pool;

namespace UnityEngine.UI
{
    /// <summary>
    /// Abstract base class for HorizontalLayoutGroup and VerticalLayoutGroup to generalize common functionality.
    /// </summary>
    ///
    [ExecuteAlways]
    public abstract class HorizontalOrVerticalLayoutGroup : LayoutGroup
    {
        /// <summary>Serialized backing field for <see cref="spacing"/>.</summary>
        [SerializeField] protected float m_Spacing = 0;

        /// <summary>
        /// The spacing to use between layout elements in the layout group.
        /// </summary>
        public float spacing { get { return m_Spacing; } set { SetProperty(ref m_Spacing, value); } }

        /// <summary>Serialized backing field for <see cref="childForceExpandWidth"/>.</summary>
        [SerializeField] protected bool m_ChildForceExpandWidth = true;

        /// <summary>
        /// Whether to force the children to expand to fill additional available horizontal space.
        /// </summary>
        public bool childForceExpandWidth { get { return m_ChildForceExpandWidth; } set { SetProperty(ref m_ChildForceExpandWidth, value); } }

        /// <summary>Serialized backing field for <see cref="childForceExpandHeight"/>.</summary>
        [SerializeField] protected bool m_ChildForceExpandHeight = true;

        /// <summary>
        /// Whether to force the children to expand to fill additional available vertical space.
        /// </summary>
        public bool childForceExpandHeight { get { return m_ChildForceExpandHeight; } set { SetProperty(ref m_ChildForceExpandHeight, value); } }

        /// <summary>Serialized backing field for <see cref="childControlWidth"/>.</summary>
        [SerializeField] protected bool m_ChildControlWidth = true;

        /// <summary>
        /// Returns true if the Layout Group controls the widths of its children. Returns false if children control their own widths.
        /// </summary>
        /// <remarks>
        /// If set to false, the layout group will only affect the positions of the children while leaving the widths untouched. The widths of the children can be set via the respective RectTransforms in this case.
        ///
        /// If set to true, the widths of the children are automatically driven by the layout group according to their respective minimum, preferred, and flexible widths. This is useful if the widths of the children should change depending on how much space is available.In this case the width of each child cannot be set manually in the RectTransform, but the minimum, preferred and flexible width for each child can be controlled by adding a LayoutElement component to it.
        /// </remarks>
        public bool childControlWidth { get { return m_ChildControlWidth; } set { SetProperty(ref m_ChildControlWidth, value); } }

        /// <summary>Serialized backing field for <see cref="childControlHeight"/>.</summary>
        [SerializeField] protected bool m_ChildControlHeight = true;

        /// <summary>
        /// Returns true if the Layout Group controls the heights of its children. Returns false if children control their own heights.
        /// </summary>
        /// <remarks>
        /// If set to false, the layout group will only affect the positions of the children while leaving the heights untouched. The heights of the children can be set via the respective RectTransforms in this case.
        ///
        /// If set to true, the heights of the children are automatically driven by the layout group according to their respective minimum, preferred, and flexible heights. This is useful if the heights of the children should change depending on how much space is available.In this case the height of each child cannot be set manually in the RectTransform, but the minimum, preferred and flexible height for each child can be controlled by adding a LayoutElement component to it.
        /// </remarks>
        public bool childControlHeight { get { return m_ChildControlHeight; } set { SetProperty(ref m_ChildControlHeight, value); } }

        /// <summary>Serialized backing field for <see cref="childScaleWidth"/>.</summary>
        [SerializeField] protected bool m_ChildScaleWidth = false;

        /// <summary>
        /// Whether to use the x scale of each child when calculating its width.
        /// </summary>
        public bool childScaleWidth { get { return m_ChildScaleWidth; } set { SetProperty(ref m_ChildScaleWidth, value); } }

        /// <summary>Serialized backing field for <see cref="childScaleHeight"/>.</summary>
        [SerializeField] protected bool m_ChildScaleHeight = false;

        /// <summary>
        /// Whether to use the y scale of each child when calculating its height.
        /// </summary>
        public bool childScaleHeight { get { return m_ChildScaleHeight; } set { SetProperty(ref m_ChildScaleHeight, value); } }

        /// <summary>
        /// Whether the order of children objects should be sorted in reverse.
        /// </summary>
        /// <remarks>
        /// If False the first child object will be positioned first.
        /// If True the last child object will be positioned first.
        /// </remarks>
        public bool reverseArrangement { get { return m_ReverseArrangement; } set { SetProperty(ref m_ReverseArrangement, value); } }

        /// <summary>Serialized backing field for <see cref="reverseArrangement"/>.</summary>
        [SerializeField] protected bool m_ReverseArrangement = false;

        /// <summary>
        /// Calculate the layout element properties for this layout element along the given axis.
        /// </summary>
        /// <param name="axis">The axis to calculate for. 0 is horizontal and 1 is vertical.</param>
        /// <param name="isVertical">Is this group a vertical group?</param>
        protected void CalcAlongAxis(int axis, bool isVertical)
        {
            float combinedPadding = (axis == 0 ? padding.horizontal : padding.vertical);
            bool controlSize = (axis == 0 ? m_ChildControlWidth : m_ChildControlHeight);
            bool useScale = (axis == 0 ? m_ChildScaleWidth : m_ChildScaleHeight);
            bool childForceExpandSize = (axis == 0 ? m_ChildForceExpandWidth : m_ChildForceExpandHeight);

            bool alongOtherAxis = (isVertical ^ (axis == 1));

            float totalMin = combinedPadding;
            float totalMax = alongOtherAxis || rectChildren.Count == 0 ? LayoutUtility.DefaultMaxSize : combinedPadding;
            float totalPreferred = combinedPadding;
            float totalFlexible = 0;

            var rectChildrenCount = rectChildren.Count;
            for (int i = 0; i < rectChildrenCount; i++)
            {
                RectTransform child = rectChildren[i];
                float min, max, preferred, flexible;
                GetChildSizes(child, axis, controlSize, childForceExpandSize, out min, out max, out preferred, out flexible);

                if (useScale)
                {
                    float scaleFactor = child.localScale[axis];
                    min *= scaleFactor;
                    max = float.IsInfinity(max) ? max : max * scaleFactor;
                    preferred *= scaleFactor;
                    flexible *= scaleFactor;
                }

                if (alongOtherAxis)
                {
                    totalMin = Mathf.Max(min + combinedPadding, totalMin);
                    totalMax = Mathf.Min(max + combinedPadding, totalMax);
                    totalPreferred = Mathf.Max(preferred + combinedPadding, totalPreferred);
                    totalFlexible = Mathf.Max(flexible, totalFlexible);
                }
                else
                {
                    totalMin += min + spacing;
                    totalMax += max + spacing;
                    totalPreferred += preferred + spacing;

                    // Increment flexible size with element's flexible size.
                    totalFlexible += flexible;
                }
            }

            if (!alongOtherAxis && rectChildren.Count > 0)
            {
                totalMin -= spacing;
                totalMax -= spacing;
                totalPreferred -= spacing;
            }
            // Children's sizes can conflict; keep max >= min so preferred never drops below min.
            totalMax = Mathf.Max(totalMax, totalMin);
            totalPreferred = Mathf.Clamp(totalPreferred, totalMin, totalMax);
            SetLayoutInputForAxis(totalMin, totalMax, totalPreferred, totalFlexible, axis);
        }

        /// <summary>
        /// Set the positions and sizes of the child layout elements for the given axis.
        /// </summary>
        /// <param name="axis">The axis to handle. 0 is horizontal and 1 is vertical.</param>
        /// <param name="isVertical">Is this group a vertical group?</param>
        protected void SetChildrenAlongAxis(int axis, bool isVertical)
        {
            float size = rectTransform.rect.size[axis];
            bool controlSize = (axis == 0 ? m_ChildControlWidth : m_ChildControlHeight);
            bool useScale = (axis == 0 ? m_ChildScaleWidth : m_ChildScaleHeight);
            bool childForceExpandSize = (axis == 0 ? m_ChildForceExpandWidth : m_ChildForceExpandHeight);
            float alignmentOnAxis = GetAlignmentOnAxis(axis);

            bool alongOtherAxis = (isVertical ^ (axis == 1));
            int startIndex = m_ReverseArrangement ? rectChildren.Count - 1 : 0;
            int endIndex = m_ReverseArrangement ? 0 : rectChildren.Count;
            int increment = m_ReverseArrangement ? -1 : 1;
            if (alongOtherAxis)
            {
                float innerSize = size - (axis == 0 ? padding.horizontal : padding.vertical);

                for (int i = startIndex; m_ReverseArrangement ? i >= endIndex : i < endIndex; i += increment)
                {
                    RectTransform child = rectChildren[i];
                    float min, max, preferred, flexible;
                    GetChildSizes(child, axis, controlSize, childForceExpandSize, out min, out max, out preferred, out flexible);
                    float scaleFactor = useScale ? child.localScale[axis] : 1f;

                    float maxSpace = Mathf.Max(min, Mathf.Min(flexible > 0 ? size : preferred, max));
                    float requiredSpace = Mathf.Clamp(innerSize, min, maxSpace);
                    float startOffset = GetStartOffset(axis, requiredSpace * scaleFactor);
                    if (controlSize)
                    {
                        SetChildAlongAxisWithScale(child, axis, startOffset, requiredSpace, scaleFactor);
                    }
                    else
                    {
                        float offsetInCell = (requiredSpace - child.sizeDelta[axis]) * alignmentOnAxis;
                        SetChildAlongAxisWithScale(child, axis, startOffset + offsetInCell, scaleFactor);
                    }
                }
            }
            else
            {
                float combinedPadding = (axis == 0 ? padding.horizontal : padding.vertical);
                float pos = (axis == 0 ? padding.left : padding.top);
                float itemFlexibleMultiplier = 0;

                float minMaxLerp = 0;
                if (GetTotalMinSize(axis) != GetTotalPreferredSize(axis))
                    minMaxLerp = Mathf.Clamp01((size - GetTotalMinSize(axis)) / (GetTotalPreferredSize(axis) - GetTotalMinSize(axis)));

                var childSizes = ListPool<ChildSize>.Get();
                // Summed like CalcAlongAxis, but without its clamp to the children's max sizes, which
                // understates the space taken by a child whose min is above its max.
                float contentSize = combinedPadding;
                for (int i = 0; i < rectChildren.Count; i++)
                {
                    RectTransform child = rectChildren[i];
                    float min, max, preferred, flexible;
                    GetChildSizes(child, axis, controlSize, childForceExpandSize, out min, out max, out preferred, out flexible);
                    float scaleFactor = useScale ? child.localScale[axis] : 1f;
                    float baseSize = Mathf.Lerp(min, preferred, minMaxLerp);
                    // A child whose minimum is above its maximum can grow to its minimum. Its preferred size can
                    // be below its minimum, as LayoutUtility clamps an explicit preferred size to the maximum.
                    childSizes.Add(new ChildSize { baseSize = baseSize, maxSize = Mathf.Max(Mathf.Max(max, min), baseSize), flexible = flexible, scale = scaleFactor });
                    contentSize += baseSize * scaleFactor + spacing;
                }
                if (rectChildren.Count > 0)
                    contentSize -= spacing;

                float surplusSpace = size - contentSize;

                if (surplusSpace > 0)
                {
                    if (GetTotalFlexibleSize(axis) == 0)
                        pos = GetStartOffset(axis, contentSize - combinedPadding);
                    else if (GetTotalFlexibleSize(axis) > 0)
                    {
                        itemFlexibleMultiplier = GetFlexibleMultiplierWithinMaxSizes(childSizes, surplusSpace, GetTotalFlexibleSize(axis), out float unusedSpace);
                        if (unusedSpace > 0)
                            pos = GetStartOffset(axis, size - combinedPadding - unusedSpace);
                    }
                }

                for (int i = startIndex; m_ReverseArrangement ? i >= endIndex : i < endIndex; i += increment)
                {
                    RectTransform child = rectChildren[i];
                    ChildSize sizes = childSizes[i];
                    float scaleFactor = sizes.scale;

                    float childSize = sizes.capped ? sizes.maxSize : Mathf.Min(sizes.baseSize + sizes.flexible * itemFlexibleMultiplier, sizes.maxSize);
                    if (controlSize)
                    {
                        SetChildAlongAxisWithScale(child, axis, pos, childSize, scaleFactor);
                    }
                    else
                    {
                        float offsetInCell = (childSize - child.sizeDelta[axis]) * alignmentOnAxis;
                        SetChildAlongAxisWithScale(child, axis, pos + offsetInCell, scaleFactor);
                    }
                    pos += childSize * scaleFactor + spacing;
                }
                ListPool<ChildSize>.Release(childSizes);
            }
        }

        private struct ChildSize
        {
            public float baseSize;
            public float maxSize;
            public float flexible;
            public float scale;
            public bool capped;
        }

        // Children that reach their max size stop growing and their share of the surplus goes to the
        // remaining flexible children, which can make more of them reach their max size.
        private static float GetFlexibleMultiplierWithinMaxSizes(List<ChildSize> childSizes, float surplusSpace, float totalScaledFlexible, out float unusedSpace)
        {
            float multiplier = surplusSpace / totalScaledFlexible;
            unusedSpace = 0;
            while (true)
            {
                bool newlyCapped = false;
                float cappedSpace = 0;
                float uncappedScaledFlexible = 0;
                for (int i = 0; i < childSizes.Count; i++)
                {
                    ChildSize child = childSizes[i];
                    if (child.flexible <= 0)
                        continue;

                    // Capping is permanent: float rounding of the recomputed multiplier must not uncap a
                    // child, or the passes could alternate forever.
                    if (!child.capped && child.baseSize + child.flexible * multiplier >= child.maxSize)
                    {
                        child.capped = true;
                        childSizes[i] = child;
                        newlyCapped = true;
                    }

                    if (child.capped)
                        cappedSpace += (child.maxSize - child.baseSize) * child.scale;
                    else
                        uncappedScaledFlexible += child.flexible * child.scale;
                }

                if (!newlyCapped)
                    return multiplier;

                if (uncappedScaledFlexible <= 0)
                {
                    unusedSpace = Mathf.Max(surplusSpace - cappedSpace, 0);
                    return multiplier;
                }
                multiplier = (surplusSpace - cappedSpace) / uncappedScaledFlexible;
            }
        }

        private void GetChildSizes(RectTransform child, int axis, bool controlSize, bool childForceExpand,
            out float min, out float max, out float preferred, out float flexible)
        {
            if (!controlSize)
            {
                min = child.sizeDelta[axis];
                // The group does not resize this child, so it does not limit the group's max size.
                max = LayoutUtility.DefaultMaxSize;
                preferred = min;
                flexible = 0;
            }
            else
            {
                min = LayoutUtility.GetMinSize(child, axis);
                max = LayoutUtility.GetMaxSize(child, axis);
                preferred = LayoutUtility.GetPreferredSize(child, axis);
                flexible = LayoutUtility.GetFlexibleSize(child, axis);
            }

            if (childForceExpand)
                flexible = Mathf.Max(flexible, 1);
        }

#if UNITY_EDITOR
        protected override void Reset()
        {
            base.Reset();

            // For new added components we want these to be set to false,
            // so that the user's sizes won't be overwritten before they
            // have a chance to turn these settings off.
            // However, for existing components that were added before this
            // feature was introduced, we want it to be on be default for
            // backwardds compatibility.
            // Hence their default value is on, but we set to off in reset.
            m_ChildControlWidth = false;
            m_ChildControlHeight = false;
        }

        private int m_Capacity = 10;
        private Vector2[] m_Sizes = new Vector2[10];

        protected virtual void Update()
        {
            if (Application.isPlaying)
                return;

            int count = transform.childCount;

            if (count > m_Capacity)
            {
                if (count > m_Capacity * 2)
                    m_Capacity = count;
                else
                    m_Capacity *= 2;

                m_Sizes = new Vector2[m_Capacity];
            }

            // If children size change in editor, update layout (case 945680 - Child GameObjects in a Horizontal/Vertical Layout Group don't display their correct position in the Editor)
            bool dirty = false;
            for (int i = 0; i < count; i++)
            {
                RectTransform t = transform.GetChild(i) as RectTransform;
                if (t != null && t.sizeDelta != m_Sizes[i])
                {
                    dirty = true;
                    m_Sizes[i] = t.sizeDelta;
                }
            }

            if (dirty)
                LayoutRebuilder.MarkLayoutForRebuild(transform as RectTransform);
        }

#endif
    }
}
