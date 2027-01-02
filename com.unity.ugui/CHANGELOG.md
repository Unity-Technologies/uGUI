# Changelog

## [2.7.0] - 2026-07-27
uGUI 2.7 is shipped alongside Unity 6000.7 as a [core package](https://docs.unity3d.com/Manual/pack-core.html).

### Changed
- Replaced the **Enable RTL Editor** toggle in the TextMesh Pro Text Input section with a **Text Direction** property in **Extra Settings**, exposed to scripts as `TMP_Text.textDirection`. Text objects that had **Enable RTL Editor** enabled keep displaying right-to-left. The protected `TMP_Text.m_isRightToLeft` field was replaced by `m_TextDirection`.
- Dynamic TextMesh Pro font assets have a new **Dynamic Data** setting, exposed to scripts as `TMP_FontAsset.dynamicDataPersistence`. With **Session Only**, glyphs added in the Editor stay in memory and are never written to the asset file or included in builds, so editing text no longer modifies the font asset in source control. **Persistent** keeps the glyphs in the asset file. New dynamic font assets use **Session Only**. Existing font assets that had **Clear Dynamic Data On Build** enabled are upgraded to **Session Only**, and the others to **Persistent**. Font assets generated with the **Font Asset Creator** are set to **Persistent** so the generated glyphs are kept.

### Deprecated
- `TMP_Settings.clearDynamicDataOnBuild` is deprecated and has no effect. The **Clear Dynamic Data On Build** option is removed from **Project Settings > TextMesh Pro**. Set `TMP_FontAsset.dynamicDataPersistence` on each font asset instead.
- The `TMP_PreBuildProcessor` class is deprecated and has no effect. Dynamic font asset data is cleared before every build automatically.
- Marked the PositionAsUV1, TMP_TextElement_Legacy, FaceInfo_Legacy, TMP_Glyph, TMP_Sprite, KerningPair and KerningTable classes as deprecated (with a warning).
- Marked the GlyphValueRecord_Legacy struct as deprecated (with a warning).
- Marked the EventHandle enum as deprecated (with a warning).
- Marked TMP_SpriteAsset.spriteInfoList as deprecated (with a warning).
- Marked Scrollbar.ClickRepeat(PointerEventData eventData) deprecated (with a warning).
- Marked the TMP_FontUtilities class as obsolete (with an error).
- Marked the KerningPairKey struct as obsolete (with an error).
- Marked the EventSystem.SetUITookitEventSystemOverride method as obsolete (with an error).
- Marked the Graphic.m_CachedMesh, Graphic.m_CachedUvs and Graphic.useLegacyMeshGeneration members as obsolete (with an error).

### Removed
`BaseMeshEffect.ModifyMesh(Mesh mesh)`, `Graphic.OnPopulateMesh(Mesh m)`, `ShaderUtilities.isInitialized` and `ShaderUtilities.GetShaderPropertyIDs()` were marked obsolete in uGUI 2.6. Earlier versions didn't flag them, so if you upgrade from uGUI 2.5 or earlier, code that uses these APIs will fail to compile.

- BaseMeshEffect.ModifyMesh(Mesh mesh). Override `ModifyMesh(VertexHelper vh)` instead.
- BaseRaycaster.priority property.
- EventSystem.lastSelectedGameObject property.
- Graphic.OnPopulateMesh(Mesh m). Override `OnPopulateMesh(VertexHelper vh)` instead.
- Image.eventAlphaThreshold property.
- InputField.onValueChange property.
- InputField.ScreenToLocal(Vector2 screen).
- IGraphicEnabledDisabled interface.
- IMeshModifier.ModifyMesh(Mesh mesh).
- Mask.OnSiblingGraphicEnabledDisabled().
- PointerEventData.worldPosition and PointerEventData.worldNormal properties.
- RaycastResult.document property.
- Selectable.allSelectables property.
- ShaderUtilities.isInitialized and ShaderUtilities.GetShaderPropertyIDs(). `ShaderUtilities` initializes automatically, so you can remove these calls.
- StandaloneInputModule.InputMode enum.
- StandaloneInputModule.inputMode, StandaloneInputModule.allowActivationOnMobileDevice and StandaloneInputModule.forceModuleActive properties.
- StandaloneInputModule.ForceAutoSelect().
- TextMeshPro.textContainer property.
- TMP_FontAsset.fontInfo property.
- TMP_Text.enableWordWrapping and TMP_Text.enableKerning properties.
- TMP_Text.SetText(string sourceText, bool syncTextInputBox = true).
- TouchInputModule class.

## [2.6.0] - 2026-03-30
uGUI 2.6 is shipped alongside Unity 6000.6 as a [core package](https://docs.unity3d.com/Manual/pack-core.html).

### Added
- New Maximum Width and Height properties added to ILayoutElement.
- New Clamped FitMode added to ContentSizeFitter.

### Changed
- ContentSizeFitter's PreferredSize FitMode now respects Maximum Width and Height of ILayoutElement.
- GridLayoutGroup, VerticalLayoutGroup and HorizontalLayoutGroup calculate their maximum width and height based on their children's layout element properties.

### Added
- New SafeArea component that insets a RectTransform to respect the device's safe area. Supports per-edge control over which sides are inset, a configurable reference orientation so that edge assignments remain stable across device rotations, and a balance mode that symmetrically mirrors the inset on the opposite edge to keep the UI centered.

### Changed
The following APIs were marked obsolete in uGUI 2.6. Earlier versions didn't flag them, so if you upgrade from uGUI 2.5 or earlier, code that uses these APIs will fail to compile.

- Marked BaseMeshEffect.ModifyMesh(Mesh mesh) as obsolete. Override `ModifyMesh(VertexHelper vh)` instead.
- Marked Graphic.OnPopulateMesh(Mesh m) as obsolete. Override `OnPopulateMesh(VertexHelper vh)` instead.
- Marked ShaderUtilities.isInitialized and ShaderUtilities.GetShaderPropertyIDs() as obsolete. `ShaderUtilities` initializes automatically, so you can remove these calls.

## [2.5.0] - 2026-02-27
uGUI 2.5 is shipped alongside Unity 6000.5 as a [core package](https://docs.unity3d.com/Manual/pack-core.html).

### Added
- New RaycastReceiver component that serves as an intractable area which is not rendered.
- GridLayoutGroup has 2 new read-only properties that expose the row & column counts after the layout is calculated.

### Changed
- Made the IsPressed and IsHighlighted methods public in the Selectable class.
- The CanvasGroup inspector now offers a slider for adjusting the alpha value.

## [2.0.0] - 2023-03-08
Merge of the com.unity.textmeshpro package.

## [1.0.0] - 2019-01-08
This is the first release of Unity UI as a built in package.
