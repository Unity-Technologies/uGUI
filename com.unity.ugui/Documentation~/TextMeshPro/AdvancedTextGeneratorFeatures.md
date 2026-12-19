# Text generator feature reference

Find the features that each TextMesh Pro text generator supports so that you can choose the one that suits your project.

The Advanced Text Generator is the text engine that the Unity Editor and UI Toolkit use. It uses HarfBuzz, International Components for Unicode (ICU), and FreeType to deliver comprehensive Unicode support and text shaping. Use it if your project displays languages that need text shaping or bidirectional layout, such as Arabic, Hindi, or Thai. You use the same TextMesh Pro workflows with either text generator, but some features differ. To change which text generator your text uses, refer to [Enable the Advanced Text Generator](AdvancedTextGeneratorEnable.md).

> [!NOTE]
> The Advanced Text Generator for TextMesh Pro is experimental, so it's not ready for production use. Its features and documentation might change before it's released.

## Feature differences

The following table lists the features that differ between the standard text generator and the Advanced Text Generator with TextMesh Pro. It also lists the features that aren't tested with the Advanced Text Generator. The table shows current support only, not plans for future support.

| **Area** | **Feature** | **Standard** | **Advanced** |
| :--- | :--- | :--- | :--- |
| Languages | Right-to-left and bidirectional text | Partly<br/><br/>Setting **Text Direction** to **Right to Left** reverses the character order, without bidirectional reordering. | Yes<br/><br/>Bidirectional text works automatically. |
| Languages | Complex script shaping, for languages such as Arabic, Hindi, and Thai | No | Yes |
| Languages | **Use Modern Line Breaking** for Korean text in the [TextMesh Pro settings](Settings.md#korean-language-options) | Yes | No |
| Fonts | Static font assets | Yes | No<br/><br/>To include only the characters you need in your builds, use dynamic font assets with [font subsetting](FontAssetsSubsetting.md) instead. Refer to [Migrate static font assets to dynamic font assets](FontAssetsMigration.md) to convert fonts. |
| Fonts | OpenType ligatures and features | Partly<br/><br/>The text generator applies only the ligature (`liga`), kerning (`kern`), and mark positioning (`mark` and `mkmk`) features. | Yes |
| Fonts | Manual edits to font asset tables, such as the **Glyph Table**, **Ligature Table**, and **Glyph Adjustment Table**, in the [font asset properties](FontAssetsProperties.md) | Yes | No |
| Fonts | Choosing OpenType features with **Font Features** in the [text component properties](TMPObjectUIText.md#extra-settings) | Yes | No<br/><br/>The text generator always applies all OpenType features. |
| Fonts | **Missing Character Unicode** in the [TextMesh Pro settings](Settings.md#dynamic-font-system-settings) | Yes | No |
| Emoji | [Color emoji](ColorEmojis.md) sequences, such as skin tone variations and family emoji | No | Yes |
| Text color | **Color Gradient** and **Color Preset** in the [text component properties](TMPObjectUIText.md#color) | Yes | No |
| Text color | **Override Tags** in the text component properties | Yes | Not tested |
| Text color | **Tint All Sprites** in the [TextMesh Pro settings](Settings.md#text-component-default-settings) | Yes | No |
| Text layout | **Character Horizontal Scale** in the [text component properties](TMPObjectUIText.md#spacing) | Yes | No |
| Text layout | **Geometry Center** alignment in the [text component properties](TMPObjectUIText.md#alignment) | Yes | No |
| Text layout | Word and character spacing balance for justified text (**Wrap Mix (W <-> C)** in the text component properties) | Yes | No |
| Text sizing | Automatic font sizing (**Auto Size** in the [text component properties](TMPObjectUIText.md#font)) | Yes | Partly<br/><br/>The text generator changes only the font size, between the **Min** and **Max** values. It ignores the **WD%** and **Line** values. |
| Text overflow | **Truncate**, **Masking**, **Scroll Rect**, **Page**, and **Linked** [overflow modes](TMPObjectUIText.md#wrapping-and-overflow) | Yes | No |
| Texture mapping | **Horizontal Mapping**, **Vertical Mapping**, and **Line Offset** in the [text component properties](TMPObjectUIText.md#uv-mapping) | Yes | Not tested |
| Input field | Rich text in the **TextMeshPro - Input Field** component | Yes | No |
| Rich text | `<action>`, `<cr>`, `<gradient>`, `<line-indent>`, `<link>`, `<material>`, `<nbsp>`, `<page>`, `<scale>`, `<shy>`, `<width>`, `<zwj>`, and `<zwsp>` [rich text tags](RichTextSupportedTags.md) | Yes | No |

## Features that both text generators support

The following table lists common features that both text generators support with TextMesh Pro. It doesn't list every feature that both text generators support.

| **Area** | **Feature** |
| :--- | :--- |
| Fonts | [Dynamic font assets](FontAssetsDynamicFonts.md) and font subsetting |
| Fonts | [Fallback font assets](FontAssetsFallback.md): local fallback on a font asset, general fallback in the TextMesh Pro settings, and operating system font fallback |
| Text style | Font size, color, bold, italic, underline, strikethrough, superscript, subscript, lowercase, uppercase, and small caps |
| Rich text | `<a href>`, `<align>`, `<allcaps>`, `<alpha>`, `<b>`, `<br>`, `<color>`, `<cspace>`, `<font>`, `<font-weight>`, `<i>`, `<indent>`, `<line-height>`, `<lowercase>`, `<margin>`, `<margin-left>`, `<margin-right>`, `<mark>`, `<mspace>`, `<nobr>`, `<noparse>`, `<pos>`, `<rotate>`, `<s>`, `<size>`, `<smallcaps>`, `<space>`, `<sprite>`, `<style>`, `<sub>`, `<sup>`, `<u>`, `<uppercase>`, and `<voffset>` rich text tags |
| Text layout | Horizontal and vertical alignment, including **Baseline**, **Midline**, and **Capline** |
| Text layout | Character, word, line, and paragraph spacing, and margins |
| Text layout | Text wrapping and line breaking, including for Chinese, Japanese, and Korean |
| Text overflow | **Overflow** and **Ellipsis** overflow modes |
| Text effects | Outline, underlay (shadow), glow, bevel, and lighting effects from [TextMesh Pro shaders](Shaders.md) |
| Input field | **TextMeshPro - Input Field** component |
| Scripting | Text layout information with [`textInfo`](xref:TMPro.TMP_Text.textInfo) |
| Scripting | Text animation by changing the text mesh vertices |
| Scripting | Visible text limits with [`maxVisibleCharacters`](xref:TMPro.TMP_Text.maxVisibleCharacters), [`maxVisibleWords`](xref:TMPro.TMP_Text.maxVisibleWords), and [`maxVisibleLines`](xref:TMPro.TMP_Text.maxVisibleLines) |
| Emoji | **Emoji Fallback Support** in the text component properties |

## Performance

The Advanced Text Generator takes longer to generate text than the standard text generator. Most of the extra time comes from how TextMesh Pro connects to the Advanced Text Generator. The extra time mostly affects text that changes often, such as a timer or a score that updates every frame. To limit the effect on your project, use the Advanced Text Generator only for the text components that need it. For more information, refer to [Enable the Advanced Text Generator for a single text component](AdvancedTextGeneratorEnable.md#enable-the-advanced-text-generator-for-a-single-text-component).

## Additional resources

- [Enable the Advanced Text Generator](AdvancedTextGeneratorEnable.md)
- [Supported rich text tags](RichTextSupportedTags.md)
- [Migrate static font assets to dynamic font assets](FontAssetsMigration.md)
