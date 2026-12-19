# Migrate static font assets to dynamic font assets

Convert static font assets to dynamic font assets, which both TextMesh Pro text generators support.

The [Advanced Text Generator](AdvancedTextGenerator.md) renders text only from dynamic font assets. Convert your static font assets before you enable it. The recommended way to migrate is to convert the static font assets to dynamic with the **Font Asset Migration** window. The conversion happens in place, so all references to the font asset keep working, and Unity [subsets](FontAssetsSubsetting.md) the source font so your builds include only the baked characters. You can optionally keep the baked atlas.

You can also migrate manually by creating dynamic font assets yourself, either to [reduce memory footprint](#reduce-memory-footprint) or to [optimize startup or first-frame behavior](#optimize-startup-or-first-frame-behavior).

## Convert static font assets to dynamic

The **Font Asset Migration** window lists the static font assets in your project and converts them to dynamic. To open it, do one of the following:

- From the menu, select **Window** > **TextMeshPro** > **Font Asset Migration**.
- In the **Project** window, select a static font asset, then in the **Inspector** window, select **Open Font Asset Migration Window**. The button is displayed only when **Use Advanced Text** is enabled in the TextMesh Pro project settings.

To convert static font assets:

1. In the **Font Asset Migration** window, select a font asset from the list to review its source font, baked glyphs, and atlas.
2. Choose what the conversion keeps:
    - **Drop Everything**: Unity rasterizes glyphs on demand into a fresh atlas. This is the default for font assets with the **SDFAA** render mode.
    - **Keep Atlas**: Unity keeps the baked atlas, so it doesn't rasterize glyphs at startup. This is the default for other render modes.
    - **Keep Atlas and Legacy Tables**: Unity also keeps the **Character Table** and font feature tables, such as the **Ligature Table** and **Glyph Adjustment Table**. Use this option if text components that use the standard text generator still use the font asset.
3. Select **Convert Font Asset** to convert the selected asset, or **Convert All** to convert every asset in the list.
4. The first time you convert, Unity displays a font license notice. Converting embeds subset font data in your builds, which static font assets didn't do. Confirm that the font licenses permit embedding, then select **Convert**.

Each converted font asset switches to the **Dynamic** atlas population mode and keeps its references. Unity subsets the source font to the characters baked into the atlas, so builds don't grow by the size of the full font file. You can review or change the subset in the [**Font Subsetting**](FontAssetsSubsetting.md) section of the Inspector window.

Some font assets need attention before conversion:

- If a font asset has baked glyphs but no reference to its source font file, it can't be converted. Assign the source font in the **Inspector** window first.
- If a font asset has no baked glyphs and no source font reference, Unity converts it to an empty dynamic font asset. Assign a source font in the **Inspector** window to populate it.

## Reduce memory footprint

If you created the static font asset mainly to include a smaller character set in your builds, create a dynamic font asset and subset its source font.

Subsetting reduces the size of the font file in your builds. A dynamic font asset doesn't need a pre-populated atlas texture, so dropping the atlas reduces memory use further. For reference, an atlas texture in Alpha 8 format uses about:

- 1 MB at 1024 × 1024.
- 4 MB at 2048 × 2048, which is common for CJK fonts.

To reduce the memory footprint:

1. Identify the characters or scripts that your UI needs.
2. Create a [dynamic font asset](FontAssetsDynamicFonts.md) from the original font file.
3. In the **Inspector** window of the font asset, [subset the source font](FontAssetsSubsetting.md) in the **Font Subsetting** section.
4. Replace all references to the static font asset.

## Optimize startup or first-frame behavior

If you created the static font asset mainly to pre-populate an atlas, use a dynamic font asset and pre-populate its atlas instead. A pre-populated atlas reduces glyph rasterization at startup.

> [!NOTE]
> With the **SDFAA** render mode, many projects no longer need to pre-populate an atlas for acceptable first-frame performance. Pre-populate the atlas only if you still need to control when Unity rasterizes glyphs.

To pre-populate the atlas of a dynamic font asset:

1. Create or select a [dynamic font asset](FontAssetsDynamicFonts.md).
2. In the **Inspector** window of the font asset, select **Update Atlas Texture** to open the [Font Asset Creator](FontAssetsCreator.md).
3. In **Character Set**, choose the characters you need, then select **Generate Font Atlas**.
4. Select **Save**. Unity updates the existing font asset, which stays dynamic.
5. Replace all references to the static font asset.

## Additional resources

- [Font Assets](FontAssets.md)
- [Dynamic Fonts](FontAssetsDynamicFonts.md)
- [Optimize font files with font subsetting](FontAssetsSubsetting.md)
- [Enable the Advanced Text Generator](AdvancedTextGeneratorEnable.md)
- [Text generator feature reference](AdvancedTextGeneratorFeatures.md)
