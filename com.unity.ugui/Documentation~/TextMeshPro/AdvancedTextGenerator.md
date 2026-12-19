# Advanced Text Generator

Render right-to-left text, complex scripts, and color emoji sequences in TextMesh Pro with the Advanced Text Generator.

TextMesh Pro can use the Advanced Text Generator instead of its standard text generator. The Advanced Text Generator is the text engine that the Unity Editor and UI Toolkit use. It uses HarfBuzz, International Components for Unicode (ICU), and FreeType to support the full Unicode standard. This support includes right-to-left and bidirectional text, complex script shaping, and color emoji sequences.

Use the Advanced Text Generator if your project displays languages that need text shaping or bidirectional layout, such as Arabic, Hindi, or Thai. Before you enable it, make sure your text uses [dynamic font assets](FontAssetsDynamicFonts.md).

> [!NOTE]
> The Advanced Text Generator for TextMesh Pro is experimental, so it's not ready for production use. Its features and documentation might change before it's released.

| **Topic** | **Description** |
| :--- | :--- |
| **[Text generator feature reference](AdvancedTextGeneratorFeatures.md)** | Find the features that each TextMesh Pro text generator supports so that you can choose the one that suits your project. |
| **[Enable the Advanced Text Generator](AdvancedTextGeneratorEnable.md)** | Use the Advanced Text Generator for all TextMesh Pro text in your project, or only for specific text components. |

## Additional resources

- [Dynamic fonts](FontAssetsDynamicFonts.md)
- [Migrate static font assets to dynamic font assets](FontAssetsMigration.md)
- [Settings](Settings.md)
- [Rich text](RichText.md)
