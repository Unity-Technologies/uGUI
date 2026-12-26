### Extra Settings
This section contains options for further controlling how text looks and behaves.

![Example image](../images/TMP_Object_ExtraUI.png)

|Property:||Function:|
|---------|-|---------|
|**Margins**||Set positive values to increase the distance between the text and the boundaries of the text container. <br/><br/> You set the  **Left**, **Top**, **Right**, and **Bottom** margins separately. <br/><br/> Negative values make the text extend beyond the boundaries of the text container. <br/><br/> You can also adjust the margins by dragging the handles of the text container Widget (yellow rectangle) in the Scene view.|
|**Geometry Sorting**||Each character is contained in a quad. **Geometry Sorting** controls how TextMesh Pro sorts these quads. This determines which character appears on top when two quads overlap.|
||Normal| TextMesh Pro draws quads in the order that they appear in the mesh. When two quads overlap, the "later" quad appears on top of the "earlier" one.|
||Reverse| TextMesh Pro draws quads in reverse order. When two quads overlap, the "earlier" quad appears on top of the "later" one.|
|**Is Scale Static**||Enable to set the scale of this TextMesh Pro GameObject to static, which excludes the object from the InternalUpdate callback used to handle SDF Scale updates when the object or its parent(s) are scaled.|
|**Rich Text**||Disable this option to turn off [rich text](RichText.md) support for the TextMesh Pro GameObject. <br/><br/> When rich text support is disabled, tags are not parsed and are rendered as regular text.|
|**Raycast Target**||Enable this option to make this TextMesh Pro GameObject a raycast target. <br/><br/> Disabling this option causes the UI to ignores this TextMesh Pro GameObject when determining what the cursor interacts with.|
|**Maskable**||Enable this option to allow masking on this TextMesh Pro GameObject.|
|**Parse Escape Characters**||Enable this option to make TextMesh Pro interpret backslash-escaped characters as special characters. <br/><br/> For example `\n` is interpreted as a newline, `\t` as a tab, and so on. <br/><br/> **Note:** This applies to rendered text. In code, escaped characters are already parsed by the compiler.|
|**Visible Descender**|| Use this option when using a script to slowly reveal text. <br/><br/> Enable it to reveal the text at the bottom and move up as new lines are revealed. <br/><br/> Disable it to reveal the text from top to bottom. <br/><br/> To set up this type of text reveal, you must also set the vertical alignment to Bottom.|
|**Emoji Fallback Support**||Disable this option to turn off [color emoji](ColorEmojis.md) support for the TextMesh Pro GameObject.|
|**Text Direction**||Choose the base direction that TextMesh Pro lays out the text in.<br/><br/>For full right-to-left support, including character shaping and mixed-direction text, use the Advanced Text Generator. For more information, refer to [Advanced Text Generator](AdvancedTextGenerator.md).|
||LTR|TextMesh Pro lays out the text left-to-right.|
||RTL|TextMesh Pro lays out the text right-to-left.|
|**Advanced Text Generator (Experimental)**||Enable this option to make this text component use the Advanced Text Generator, which supports complex script shaping and bidirectional text. This option is grayed out when **Use Advanced Text** is enabled in the [TextMesh Pro project settings](Settings.md#advanced-text-generator-experimental). For more information, refer to [Advanced Text Generator](AdvancedTextGenerator.md).|
| **Sprite Asset** |||
| **Style Sheet Asset** ||Style sheet used by the text object, overriding the default style sheet.|
|**Font Features**||Control which [OpenType FontFeatures](TMPObjects.md#opentype-fontfeature) are enabled.|
|**Extra Padding**||Enable this option to add extra padding to character sprites. <br/><br/> TextMesh Pro creates sprites to fit the visible text, but the result isn't always perfect. This setting reduces the chances that glyphs are cut off at the boundaries of their sprites.|