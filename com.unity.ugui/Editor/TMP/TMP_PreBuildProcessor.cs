using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace TMPro
{
    [Obsolete("Has no effect. Dynamic font asset data is cleared before every build automatically.")]
    public class TMP_PreBuildProcessor : IPreprocessBuildWithReport
    {
        public int callbackOrder { get { return 0; } }

        public void OnPreprocessBuild(BuildReport report) {}
    }

    // The with-context callbacks also run for AssetBundle and content directory builds, and the post-build one when a build fails or is cancelled.
    class TMP_BuildProcessor : IPreprocessBuildWithContext, IPostprocessBuildWithContext
    {
        public int callbackOrder { get { return 0; } }

        public void OnPreprocessBuild(BuildCallbackContext ctx)
        {
            ClearDynamicFontAssetData(markClearedForBuild: true);
        }

        public void OnPostprocessBuild(BuildCallbackContext ctx)
        {
            TMP_FontAsset.OnBuildCompletedForAll();
        }

        internal static void ClearDynamicFontAssetData(bool markClearedForBuild = false)
        {
            // Find all font assets in the project
            string searchPattern = "t:TMP_FontAsset";
            string[] fontAssetGUIDs = AssetDatabase.FindAssets(searchPattern);
            bool clearedAny = false;

            for (int i = 0; i < fontAssetGUIDs.Length; i++)
            {
                string fontAssetPath = AssetDatabase.GUIDToAssetPath(fontAssetGUIDs[i]);
                TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontAssetPath);

                if (fontAsset == null)
                    continue;

                // Undo, or a mode change that was never saved, can leave the atlas pages set up for the other mode.
                TMP_EditorResourceManager.ConfigureAtlasTexturePersistence(fontAsset);

                if (!fontAsset.hasSessionOnlyDynamicData)
                {
                    if (!TMP_EditorResourceManager.IsInImmutablePackage(fontAssetPath))
                        TMP_EditorResourceManager.PersistAtlasTextures(fontAsset);

                    continue;
                }

                if (fontAsset.atlasTexture != null && fontAsset.atlasTexture.width != 0)
                {
                    fontAsset.ClearFontFeaturesInternal();
                    fontAsset.ClearCharacterAndGlyphTablesInternal();
                    clearedAny = true;
                }

                if (markClearedForBuild)
                    fontAsset.m_ClearedForBuild = true;
            }

            // Other font assets cache characters they found in these fallbacks, and those now point at glyphs that are gone.
            if (clearedAny)
                TMP_FontAsset.ClearAllFallbackCharacterTables();
        }
    }
}
