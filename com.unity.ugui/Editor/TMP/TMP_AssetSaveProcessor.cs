using UnityEditor;

namespace TMPro
{
    class TMP_AssetSaveProcessor : AssetModificationProcessor
    {
        static string[] OnWillSaveAssets(string[] paths)
        {
            for (int i = 0; i < paths.Length; i++)
            {
                string path = paths[i];

                if (string.IsNullOrEmpty(path) || !typeof(TMP_FontAsset).IsAssignableFrom(AssetDatabase.GetMainAssetTypeAtPath(path)) || TMP_EditorResourceManager.IsInImmutablePackage(path))
                    continue;

                TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);

                if (fontAsset == null)
                    continue;

                TMP_EditorResourceManager.ConfigureAtlasTexturePersistence(fontAsset);

                if (fontAsset.hasSessionOnlyDynamicData)
                    fontAsset.ClearSessionDynamicData();
                else
                    TMP_EditorResourceManager.PersistAtlasTextures(fontAsset);
            }

            return paths;
        }
    }

    class TMP_FontAssetReimportPostprocessor : AssetPostprocessor
    {
        static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
        {
            foreach (string path in importedAssets)
            {
                if (!AssetDatabase.IsMainAssetAtPathLoaded(path) || AssetDatabase.GetMainAssetTypeAtPath(path) != typeof(TMP_FontAsset))
                    continue;

                TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);

                // The file holds an empty atlas, so whatever survived the reload, tables or lookups, points at nothing.
                if (fontAsset != null && fontAsset.hasSessionOnlyDynamicData && fontAsset.atlasTexture != null && fontAsset.atlasTexture.width <= 1)
                    fontAsset.ResetSessionDynamicData();
            }
        }
    }
}
