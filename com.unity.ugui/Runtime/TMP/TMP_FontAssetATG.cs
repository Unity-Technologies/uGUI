using System;
using System.Collections.Generic;
using UnityEngine;
using TextCoreFontAsset = UnityEngine.TextCore.Text.FontAsset;

namespace TMPro
{
    // Native font asset bridge used when text generation is served by the Advanced Text Generator (ATG).
    public partial class TMP_FontAsset
    {
#if UNITY_EDITOR
        // The console link opens the migration window scoped to TMP font assets.
        const string k_ConvertStaticSuffix = " Convert it in the <a openfontassetmigration=\"TMPro.TMP_FontAssetMigrationProvider\">Font Asset Migration window</a>.";
#else
        const string k_ConvertStaticSuffix = " Convert it in the Font Asset Migration window. See https://docs.unity3d.com/Packages/com.unity.ugui@latest/index.html?subfolder=/manual/TextMeshPro/FontAssetsMigration.html for migration guidance.";
#endif

        IntPtr m_NativeFontAsset = IntPtr.Zero;

        readonly struct NativeStyleSettings : IEquatable<NativeStyleSettings>
        {
            public byte italicStyle { get; }
            public float boldStyle { get; }
            public int boldSpacing { get; }
            public byte tabSize { get; }
            public int normalSpacingOffset { get; }

            public NativeStyleSettings(TMP_FontAsset fontAsset)
            {
                italicStyle = fontAsset.italicStyle;
                boldStyle = fontAsset.boldStyle;
                boldSpacing = (int)(fontAsset.boldSpacing * 64.0f);
                tabSize = fontAsset.tabSize;
                normalSpacingOffset = (int)(fontAsset.normalSpacingOffset * 64.0f);
            }

            public bool Equals(NativeStyleSettings other)
            {
                return italicStyle == other.italicStyle
                    && boldStyle == other.boldStyle
                    && boldSpacing == other.boldSpacing
                    && tabSize == other.tabSize
                    && normalSpacingOffset == other.normalSpacingOffset;
            }
        }

        NativeStyleSettings m_NativeStyleSettings;

        internal IntPtr nativeFontAsset
        {
            get
            {
                EnsureNativeFontAssetIsCreated();
                return m_NativeFontAsset;
            }
        }

        internal void EnsureNativeFontAssetIsCreated()
        {
            if (m_NativeFontAsset != IntPtr.Zero)
                return;

            if (atlasPopulationMode == AtlasPopulationMode.Static && characterTable.Count > 0)
            {
                Debug.LogWarning($"The Advanced Text Generator cannot use static font asset {name}.{k_ConvertStaticSuffix}", this);
                return;
            }

            if (atlasPopulationMode == AtlasPopulationMode.Dynamic && sourceFontFile == null)
            {
                Debug.LogWarning($"{name} font asset is invalid. Please assign a Source Font File.", this);
                return;
            }

            var fallbacks = GetNativeFallbacks();
            var (regularWeights, italicWeights) = GetNativeWeightFallbacks();

            Font sourceFontEditorRef = null;
#if UNITY_EDITOR
            sourceFontEditorRef = SourceFont_EditorRef;
#endif

            m_NativeStyleSettings = new NativeStyleSettings(this);
            m_NativeFontAsset = TextCoreFontAsset.CreateNativeFontAsset(m_FaceInfo, m_SourceFontFile, sourceFontEditorRef, m_SourceFontFilePath, this.GetEntityId(), fallbacks, regularWeights, italicWeights, m_AtlasRenderMode, m_NativeStyleSettings.italicStyle, m_NativeStyleSettings.boldStyle, m_NativeStyleSettings.boldSpacing, m_NativeStyleSettings.tabSize, m_NativeStyleSettings.normalSpacingOffset, this);
        }

        internal void SyncNativeStyleSettings()
        {
            if (m_NativeFontAsset == IntPtr.Zero)
                return;

            var style = new NativeStyleSettings(this);
            if (!style.Equals(m_NativeStyleSettings))
                UpdateNativeStyleSettings(style);
        }

        void UpdateNativeStyleSettings(NativeStyleSettings style)
        {
            TextCoreFontAsset.UpdateNativeItalicAngle(m_NativeFontAsset, style.italicStyle);
            TextCoreFontAsset.UpdateNativeBoldWeight(m_NativeFontAsset, style.boldStyle);
            TextCoreFontAsset.UpdateNativeBoldSpacing(m_NativeFontAsset, style.boldSpacing);
            TextCoreFontAsset.UpdateNativeTabMultiple(m_NativeFontAsset, style.tabSize);
            TextCoreFontAsset.UpdateNativeNormalSpacingOffset(m_NativeFontAsset, style.normalSpacingOffset);
            m_NativeStyleSettings = style;
        }

        void OnDisable()
        {
            DestroyNativeFontAsset();
        }

        internal void DestroyNativeFontAsset()
        {
            if (m_NativeFontAsset == IntPtr.Zero)
                return;

            TextCoreFontAsset.DestroyNativeFontAsset(m_NativeFontAsset, this);
            m_NativeFontAsset = IntPtr.Zero;
        }

        internal void UpdateNativeProperties()
        {
            if (m_NativeFontAsset == IntPtr.Zero)
                return;

            TextCoreFontAsset.UpdateNativeFaceInfo(m_NativeFontAsset, m_FaceInfo);
            TextCoreFontAsset.UpdateNativeRenderMode(m_NativeFontAsset, m_AtlasRenderMode);
            UpdateNativeStyleSettings(new NativeStyleSettings(this));
        }

        internal void UpdateNativeFallbacks()
        {
            if (m_NativeFontAsset == IntPtr.Zero)
                return;

            TextCoreFontAsset.UpdateNativeFallbacks(m_NativeFontAsset, GetNativeFallbacks());
        }

        // Pushes a swapped source font (e.g. a subset) into the existing native font asset.
        internal void UpdateSourceFontFile()
        {
            if (m_NativeFontAsset == IntPtr.Zero)
                return;

            TextCoreFontAsset.UpdateNativeSourceFontFile(m_NativeFontAsset, m_SourceFontFile);
        }

        internal IntPtr[] GetNativeFallbacks()
        {
            var fallbackList = new List<IntPtr>();
            if (fallbackFontAssetTable == null)
                return fallbackList.ToArray();

            foreach (var fallback in fallbackFontAssetTable)
            {
                if (fallback == null)
                    continue;

                if (fallback.atlasPopulationMode == AtlasPopulationMode.Static && fallback.characterTable.Count > 0)
                {
                    Debug.LogWarning($"The Advanced Text Generator cannot use static font asset {fallback.name} as fallback.{k_ConvertStaticSuffix}", fallback);
                    continue;
                }

                if (HasFallbackRecursion(fallback))
                    continue;

                // When native creation fails (e.g. missing source font), hoist the fallback's own
                // chain so its descendants stay reachable instead of dropping the whole subtree
                var nativeFallback = fallback.nativeFontAsset;
                if (nativeFallback == IntPtr.Zero)
                {
                    fallbackList.AddRange(fallback.GetNativeFallbacks());
                    continue;
                }

                fallbackList.Add(nativeFallback);
            }
            return fallbackList.ToArray();
        }

        (IntPtr[], IntPtr[]) GetNativeWeightFallbacks()
        {
            // Font weight fallback arrays must be exactly size 10 to match the native mapping
            // where each index corresponds to a font weight (index * 100).
            IntPtr[] regularTypefaces = new IntPtr[10];
            IntPtr[] italicTypefaces = new IntPtr[10];

            for (int i = 0; i < fontWeightTable.Length && i < 10; i++)
            {
                var pair = fontWeightTable[i];
                if (pair.regularTypeface != null && !HasFallbackRecursion(pair.regularTypeface))
                    regularTypefaces[i] = pair.regularTypeface.nativeFontAsset;

                if (pair.italicTypeface != null && !HasFallbackRecursion(pair.italicTypeface))
                    italicTypefaces[i] = pair.italicTypeface.nativeFontAsset;
            }

            return (regularTypefaces, italicTypefaces);
        }

        static readonly HashSet<EntityId> s_VisitedFontAssets = new HashSet<EntityId>();

        bool HasFallbackRecursion(TMP_FontAsset fontAsset)
        {
            s_VisitedFontAssets.Clear();
            s_VisitedFontAssets.Add(this.GetEntityId());
            return HasFallbackRecursionInternal(fontAsset);
        }

        static bool HasFallbackRecursionInternal(TMP_FontAsset fontAsset)
        {
            if (!s_VisitedFontAssets.Add(fontAsset.GetEntityId()))
                return true;

            if (fontAsset.fallbackFontAssetTable != null)
            {
                foreach (var child in fontAsset.fallbackFontAssetTable)
                {
                    if (child == null)
                        continue;

                    if (HasFallbackRecursionInternal(child))
                        return true;
                }
            }

            for (int i = 0; i < fontAsset.fontWeightTable.Length; i++)
            {
                var pair = fontAsset.fontWeightTable[i];
                if (pair.regularTypeface != null && HasFallbackRecursionInternal(pair.regularTypeface))
                    return true;

                if (pair.italicTypeface != null && HasFallbackRecursionInternal(pair.italicTypeface))
                    return true;
            }

            s_VisitedFontAssets.Remove(fontAsset.GetEntityId());

            return false;
        }
    }
}
