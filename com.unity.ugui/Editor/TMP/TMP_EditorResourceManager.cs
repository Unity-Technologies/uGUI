using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.TextCore.LowLevel;


namespace TMPro
{
    static class EditorEventCallbacks
    {
        [InitializeOnLoadMethod]
        internal static void InitializeFontAssetResourceChangeCallBacks()
        {
            TMP_FontAsset.RegisterResourceForUpdate += TMP_EditorResourceManager.RegisterResourceForUpdate;
            TMP_FontAsset.RegisterResourceForReimport += TMP_EditorResourceManager.RegisterResourceForReimport;
            TMP_FontAsset.OnFontAssetTextureChanged += TMP_EditorResourceManager.AddTextureToAsset;
            TMP_FontAsset.SetAtlasTextureIsReadable +=  FontEngineEditorUtilities.SetAtlasTextureIsReadable;
            TMP_FontAsset.OnAtlasTexturePersistenceChanged += TMP_EditorResourceManager.ConfigureAtlasTexturePersistence;
            TMP_FontAsset.OnAtlasTextureUploaded += TMP_EditorResourceManager.ClearAtlasTextureDirtyState;
            TMP_FontAsset.EditorIsBuildingPlayer += () => BuildPipeline.isBuildingPlayer;
            TMP_FontAsset.GetSourceFontRef += TMP_EditorResourceManager.GetSourceFontRef;
            TMP_FontAsset.SetSourceFontGUID += TMP_EditorResourceManager.SetSourceFontGUID;
            TMP_FontAsset.ResolveDynamicSourceFont += TMP_FontSubsetter.ResolveDynamicSourceFont;
            Undo.undoRedoEvent += (in UndoRedoInfo _) => TMP_FontAsset.ResetSessionDynamicDataRestoredByUndo();
        }
    }

    internal class TMP_EditorResourceManager
    {
        private static TMP_EditorResourceManager s_Instance;

#if UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        static void ResetStaticsOnLoad()
        {
            if (s_Instance != null)
            {
                Canvas.willRenderCanvases -= s_Instance.OnPreRenderCanvases;
                Canvas.willRenderCanvases += s_Instance.OnPreRenderCanvases;

                // The rendering callbacks are wired in the constructor, which does not re-run for this
                // deliberately-retained singleton, so re-establish them here alongside the canvas
                // callback; otherwise resource saving stops after a reload. The constructor picks one
                // callback based on RenderPipelineManager.currentPipeline, but the pipeline is disposed
                // during unload and only recreated on the next rendered frame, so that check cannot
                // distinguish the pipelines here. Re-subscribe both instead: only the callback matching
                // the active pipeline is ever invoked, so the extra subscription is inert.
                #pragma warning disable CS0618 // Camera.onPostRender is obsolete, but still needed for the Built-In Render Pipeline
                Camera.onPostRender -= s_Instance.OnCameraPostRender;
                Camera.onPostRender += s_Instance.OnCameraPostRender;
                #pragma warning restore CS0618
                #if UNITY_2023_3_OR_NEWER
                    RenderPipelineManager.endContextRendering -= s_Instance.OnEndOfFrame;
                    RenderPipelineManager.endContextRendering += s_Instance.OnEndOfFrame;
                #else
                    RenderPipelineManager.endFrameRendering -= s_Instance.OnEndOfFrame;
                    RenderPipelineManager.endFrameRendering += s_Instance.OnEndOfFrame;
                #endif
                // s_Instance = null;  // Shoudn't need to be reset as this is an Editor singleton.
            }
        }
#endif

        private readonly List<Object> m_ObjectUpdateQueue = new List<Object>();
        private HashSet<EntityId> m_ObjectUpdateQueueLookup = new HashSet<EntityId>();

        private readonly List<Object> m_ObjectReImportQueue = new List<Object>();
        private HashSet<EntityId> m_ObjectReImportQueueLookup = new HashSet<EntityId>();

        private readonly List<TMP_FontAsset> m_FontAssetDefinitionRefreshQueue = new List<TMP_FontAsset>();
        private HashSet<EntityId> m_FontAssetDefinitionRefreshQueueLookup = new HashSet<EntityId>();

        private bool m_PostRenderUpdatesScheduled;

        /// <summary>
        /// Get a singleton instance of the manager.
        /// </summary>
        internal static TMP_EditorResourceManager instance
        {
            get
            {
                if (s_Instance == null)
                    s_Instance = new TMP_EditorResourceManager();

                return s_Instance;
            }
        }

        /// <summary>
        /// Register to receive rendering callbacks.
        /// </summary>
        private TMP_EditorResourceManager()
        {
            // Register to the appropriate callback for the given render pipeline.
            if (RenderPipelineManager.currentPipeline == null)
            {
                #pragma warning disable CS0618 // Camera.onPostRender is obsolete, but still needed for the Built-In Render Pipeline
                Camera.onPostRender += OnCameraPostRender;
                #pragma warning restore CS0618
            }
            else
            {
                #if UNITY_2023_3_OR_NEWER
                    RenderPipelineManager.endContextRendering += OnEndOfFrame;
                #else
                    RenderPipelineManager.endFrameRendering += OnEndOfFrame;
                #endif
            }

            Canvas.willRenderCanvases += OnPreRenderCanvases;
        }

        void OnCameraPostRender(Camera cam)
        {
            // Exclude the PreRenderCamera
            if (cam.cameraType != CameraType.SceneView)
                return;

            DoPostRenderUpdates();
        }

        void OnPreRenderCanvases()
        {
            DoPreRenderUpdates();
        }

        #if UNITY_2023_3_OR_NEWER
        void OnEndOfFrame(ScriptableRenderContext renderContext, List<Camera> cameras)
        {
            ScheduleDoPostRenderUpdates();
        }
        #else
        void OnEndOfFrame(ScriptableRenderContext renderContext, Camera[] cameras)
        {
            ScheduleDoPostRenderUpdates();
        }
        #endif

        void ScheduleDoPostRenderUpdates()
        {
            // Defers past this render callback so ImportAsset() never runs nested inside a render callstack.
            if (m_PostRenderUpdatesScheduled)
                return;

            m_PostRenderUpdatesScheduled = true;
            EditorApplication.delayCall += DeferredDoPostRenderUpdates;
        }

        void DeferredDoPostRenderUpdates()
        {
            m_PostRenderUpdatesScheduled = false;
            DoPostRenderUpdates();
        }

        /// <summary>
        /// Register resource for re-import.
        /// </summary>
        /// <param name="obj"></param>
        internal static void RegisterResourceForReimport(Object obj)
        {
            // Return if referenced object is not a persistent asset
            if (!EditorUtility.IsPersistent(obj))
                return;

            instance.InternalRegisterResourceForReimport(obj);
        }

        private void InternalRegisterResourceForReimport(Object obj)
        {
            EntityId id = obj.GetEntityId();

            if (m_ObjectReImportQueueLookup.Contains(id))
                return;

            m_ObjectReImportQueueLookup.Add(id);
            m_ObjectReImportQueue.Add(obj);
        }

        /// <summary>
        /// Register resource to be updated.
        /// </summary>
        /// <param name="obj"></param>
        internal static void RegisterResourceForUpdate(Object obj)
        {
            // Return if referenced object is not a persistent asset
            if (!EditorUtility.IsPersistent(obj))
                return;

            // Glyph adds upload the atlas, which dirties it.
            if (obj is TMP_FontAsset fontAsset && fontAsset.hasSessionOnlyDynamicData && fontAsset.atlasTextures != null)
            {
                foreach (var texture in fontAsset.atlasTextures)
                    ClearAtlasTextureDirtyState(texture);
            }

            instance.InternalRegisterResourceForUpdate(obj);
        }

        private void InternalRegisterResourceForUpdate(Object obj)
        {
            EntityId id = obj.GetEntityId();

            if (m_ObjectUpdateQueueLookup.Contains(id))
                return;

            m_ObjectUpdateQueueLookup.Add(id);
            m_ObjectUpdateQueue.Add(obj);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="fontAsset"></param>
        internal static void RegisterFontAssetForDefinitionRefresh(TMP_FontAsset fontAsset)
        {
            instance.InternalRegisterFontAssetForDefinitionRefresh(fontAsset);
        }

        private void InternalRegisterFontAssetForDefinitionRefresh(TMP_FontAsset fontAsset)
        {
            EntityId id = fontAsset.GetEntityId();

            if (m_FontAssetDefinitionRefreshQueueLookup.Contains(id))
                return;

            m_FontAssetDefinitionRefreshQueueLookup.Add(id);
            m_FontAssetDefinitionRefreshQueue.Add(fontAsset);
        }

        /// <summary>
        /// Add texture as sub asset to the referenced object.
        /// </summary>
        /// <param name="tex">The texture to be added as sub object.</param>
        /// <param name="obj">The object to which this texture sub object will be added.</param>
        internal static void AddTextureToAsset(Texture tex, Object obj)
        {
            // Return if referenced object is not a persistent asset
            if (!EditorUtility.IsPersistent(obj) || (obj.hideFlags & HideFlags.DontSave) != 0)
                return;

            if (IsInImmutablePackage(obj))
            {
                if (tex != null)
                    tex.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontUnloadUnusedAsset;

                return;
            }

            if (HasSessionOnlyDynamicData(obj))
            {
                if (tex != null)
                    tex.hideFlags = HideFlags.DontSave;

                return;
            }

            if (tex != null)
                AssetDatabase.AddObjectToAsset(tex, obj);

            RegisterResourceForReimport(obj);
        }

        internal static bool HasSessionOnlyDynamicData(Object obj)
        {
            return obj is TMP_FontAsset fontAsset && fontAsset.hasSessionOnlyDynamicData;
        }

        internal static void ConfigureAtlasTexturePersistence(TMP_FontAsset fontAsset)
        {
            if (fontAsset == null || fontAsset.atlasTextures == null)
                return;

            bool sessionOnly = HasSessionOnlyDynamicData(fontAsset);

            foreach (var texture in fontAsset.atlasTextures)
            {
                if (texture != null)
                    FontEngineEditorUtilities.SetAtlasTextureSessionOnly(texture, sessionOnly);
            }
        }

        // Pages added while the asset was session-only are transient; once it persists, they must ship in the file.
        internal static void PersistAtlasTextures(TMP_FontAsset fontAsset)
        {
            if (fontAsset.atlasTextures == null)
                return;

            foreach (var texture in fontAsset.atlasTextures)
            {
                if (texture == null || (texture.hideFlags & HideFlags.DontSave) == 0)
                    continue;

                texture.hideFlags = HideFlags.None;
                AssetDatabase.AddObjectToAsset(texture, fontAsset);
            }
        }

        internal static void ClearAtlasTextureDirtyState(Texture2D texture)
        {
            if (texture != null && FontEngineEditorUtilities.IsAtlasTextureSessionOnly(texture))
                EditorUtility.ClearDirty(texture);
        }

        internal static bool IsInImmutablePackage(Object obj)
        {
            return IsInImmutablePackage(AssetDatabase.GetAssetPath(obj));
        }

        internal static bool IsInImmutablePackage(string assetPath)
        {
            return !string.IsNullOrEmpty(assetPath) && AssetDatabase.TryGetAssetFolderInfo(assetPath, out _, out bool immutable) && immutable;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="guid"></param>
        /// <returns></returns>
        internal static Font GetSourceFontRef(string guid)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            return AssetDatabase.LoadAssetAtPath<Font>(path);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="font"></param>
        /// <returns></returns>
        internal static string SetSourceFontGUID(Font font)
        {
            return AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(font));
        }

        void DoPostRenderUpdates()
        {
            // Handle objects that need updating
            int objUpdateCount = m_ObjectUpdateQueue.Count;

            if (objUpdateCount > 0)
            {
                EditorUtilities.TMP_PropertyDrawerUtilities.s_RefreshGlyphProxyLookup = true;
                #if TEXTCORE_FONT_ENGINE_1_5_OR_NEWER
                UnityEditor.TextCore.Text.TextCorePropertyDrawerUtilities.s_RefreshGlyphProxyLookup = true;
                #endif

                m_ObjectUpdateQueue.Clear();
                m_ObjectUpdateQueueLookup.Clear();
            }

            // Handle objects that need re-importing
            int objReImportCount = m_ObjectReImportQueue.Count;

            for (int i = 0; i < objReImportCount; i++)
            {
                Object obj = m_ObjectReImportQueue[i];
                if (obj != null && !HasSessionOnlyDynamicData(obj))
                {
                    string assetPath = AssetDatabase.GetAssetPath(obj);

                    // Exclude Assets not located in the project
                    if (assetPath.StartsWith("Assets/", System.StringComparison.OrdinalIgnoreCase))
                        AssetDatabase.ImportAsset(assetPath);
                }
            }

            if (objReImportCount > 0)
            {
                m_ObjectReImportQueue.Clear();
                m_ObjectReImportQueueLookup.Clear();
            }
        }

        void DoPreRenderUpdates()
        {
            // Handle Font Asset Definition Refresh
            for (int i = 0; i < m_FontAssetDefinitionRefreshQueue.Count; i++)
            {
                TMP_FontAsset fontAsset = m_FontAssetDefinitionRefreshQueue[i];

                if (fontAsset != null)
                {
                    fontAsset.ReadFontAssetDefinition();
                    TMPro_EventManager.ON_FONT_PROPERTY_CHANGED(true, fontAsset);
                }
            }

            if (m_FontAssetDefinitionRefreshQueue.Count > 0)
            {
                m_FontAssetDefinitionRefreshQueue.Clear();
                m_FontAssetDefinitionRefreshQueueLookup.Clear();
            }
        }
    }
}
