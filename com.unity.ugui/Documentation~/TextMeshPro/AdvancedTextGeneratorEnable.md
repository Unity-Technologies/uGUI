# Enable the Advanced Text Generator

Use the Advanced Text Generator for all TextMesh Pro text in your project, or only for specific text components.

> [!NOTE]
> The Advanced Text Generator for TextMesh Pro is experimental, so it's not ready for production use. Its features and documentation might change before it's released.

Use one of the following methods to enable the Advanced Text Generator:

- To use it for every text component in your project, [enable it in the TextMesh Pro project settings](#enable-the-advanced-text-generator-for-all-text-components). This setting overrides the option on each text component.
- To use it only for the text components that need it, [enable it on each text component](#enable-the-advanced-text-generator-for-a-single-text-component).

To limit the effect on performance, enable the Advanced Text Generator only on the text components that need it. For example, a text component that displays several languages needs it if any of those languages need text shaping. For more information, refer to [Performance](AdvancedTextGeneratorFeatures.md#performance).

## Prerequisites

- Add TextMesh Pro text to your project. For more information, refer to [Creating text](TMPObjects.md).
- Use dynamic font assets for your text. To convert static font assets, refer to [Migrate static font assets to dynamic font assets](FontAssetsMigration.md).

## Enable the Advanced Text Generator for all text components

To enable the Advanced Text Generator for all text components:

1. Go to **Edit** > **Project Settings** > **TextMesh Pro**.
1. If the window displays **Create TMP Settings**, select it to create a TMP Settings asset for your project.
1. In the **Advanced Text Generator** section, enable **Use Advanced Text**.

All TextMesh Pro text components in your project now use the Advanced Text Generator. On each text component, the **Advanced Text Generator (Experimental)** option is grayed out, and the **Inspector** window displays a message that the TextMesh Pro project setting overrides it. If a text component doesn't render its text, check the **Console** window for a warning about a static font asset.

## Enable the Advanced Text Generator for a single text component

To enable the Advanced Text Generator for a single text component:

1. In the **Hierarchy** window, select a GameObject with a TextMesh Pro text component.
1. In the **Inspector** window, expand the **Extra Settings** section of the text component.
1. Enable **Advanced Text Generator (Experimental)**.

The text component now uses the Advanced Text Generator. Other text components continue to use the standard text generator. If the text component doesn't render its text, check the **Console** window for a warning about a static font asset.

## Additional resources

- [Text generator feature reference](AdvancedTextGeneratorFeatures.md)
- [Migrate static font assets to dynamic font assets](FontAssetsMigration.md)
- [Settings](Settings.md)
