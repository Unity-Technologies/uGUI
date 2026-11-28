using UnityEngine;
using UnityEngine.TestTools;
using NUnit.Framework;
using System.IO;
using Object = UnityEngine.Object;

namespace TMPro
{
    [Category("Text Parsing & Layout")]
    internal class TMP_TextTests
    {
        const int k_BoldFontWeightIndex = 7;
        const char k_EllipsisCharacter = (char)0x2026;

        private TextMeshPro m_TextComponent;
        GameObject m_canvasObject;
        private TextMeshProUGUI m_TextComponentUGUI;
        private TMP_FontAsset m_FontAsset;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            if (Directory.Exists(Path.GetFullPath("Assets/TextMesh Pro")) || Directory.Exists(Path.GetFullPath("Packages/com.unity.textmeshpro.tests/TextMesh Pro")))
            {
                m_FontAsset = TMP_Settings.defaultFontAsset;
                Assert.IsNotNull(m_FontAsset, "Default TMP_FontAsset not found");

                GameObject textObject = new GameObject("Text Object");
                m_TextComponent = textObject.AddComponent<TextMeshPro>();
                m_canvasObject = new GameObject("Canvas Object");
                m_canvasObject.AddComponent<Canvas>();
                GameObject textObjectUGUI = new GameObject("Text Object UGUI");
                textObjectUGUI.transform.SetParent(m_canvasObject.transform);
                m_TextComponentUGUI = textObjectUGUI.AddComponent<TextMeshProUGUI>();
            }
            else
            {
                Debug.Log("Skipping over Editor tests as TMP Essential Resources are missing from the current test project.");
                Assert.Ignore();
            }
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            if (m_TextComponent != null)
            {
                Object.DestroyImmediate(m_TextComponent.gameObject);
                Object.DestroyImmediate(m_TextComponentUGUI.gameObject);
                Object.DestroyImmediate(m_canvasObject);
                m_TextComponent = null;
                m_TextComponentUGUI = null;
            }
        }

        [Test]
        public void Text3D_EllipsisOverflow_DoesNotThrow_WhenMaterialAtQuadCap()
        {
            // (UUM-134477) Reproduction for the IndexOutOfRangeException thrown when a TMP
            // text with Overflow=Ellipsis is rendered and the ellipsis font
            // asset's material has already filled its 16383-quad submesh.
            m_TextComponent.rectTransform.sizeDelta = new Vector2(10, 15);
            m_TextComponent.text = new string('A', 20000);
            m_TextComponent.fontSize = 1f;
            m_TextComponent.textWrappingMode = TextWrappingModes.Normal;
            m_TextComponent.overflowMode = TextOverflowModes.Ellipsis;
            Assert.DoesNotThrow(() => m_TextComponent.ForceMeshUpdate(ignoreActiveState: true, forceTextReparsing: true));
            LogAssert.NoUnexpectedReceived();

            // Sanity check: the fixture must produce more than 16383 visible
            // characters before truncation — otherwise the test passes for the
            // wrong reason (the cap was never reached and the bug not exercised).
            Assert.IsTrue(m_TextComponent.isTextOverflowing, "Test fixture did not cause text to overflow. Tune rect/font/text to ensure overflow occurs and ellipsis insertion is triggered.");
            Assert.Greater(m_TextComponent.textInfo.characterCount, 16384, "Test fixture did not push enough characters into the mesh to exercise the 16383-quad cap. Tune rect/font/text to fit more characters.");
        }

        [Test]
        public void TextUGUI_EllipsisOverflow_DoesNotThrow_WhenMaterialAtQuadCap()
        {
            // (UUM-134477) Reproduction for the IndexOutOfRangeException thrown when a TMP
            // text with Overflow=Ellipsis is rendered and the ellipsis font
            // asset's material has already filled its 16383-quad submesh.
            m_TextComponentUGUI.rectTransform.sizeDelta = new Vector2(100, 150);
            m_TextComponentUGUI.text = new string('A', 20000);
            m_TextComponentUGUI.fontSize = 1f;
            m_TextComponentUGUI.textWrappingMode = TextWrappingModes.Normal;
            m_TextComponentUGUI.overflowMode = TextOverflowModes.Ellipsis;
            Assert.DoesNotThrow(() => m_TextComponentUGUI.ForceMeshUpdate(ignoreActiveState: true, forceTextReparsing: true));
            LogAssert.NoUnexpectedReceived();

            // Sanity check: the fixture must produce more than 16383 visible
            // characters before truncation — otherwise the test passes for the
            // wrong reason (the cap was never reached and the bug not exercised).
            Assert.IsTrue(m_TextComponentUGUI.isTextOverflowing, "Test fixture did not cause text to overflow. Tune rect/font/text to ensure overflow occurs and ellipsis insertion is triggered.");
            Assert.Greater(m_TextComponentUGUI.textInfo.characterCount, 16384, "Test fixture did not push enough characters into the mesh to exercise the 16383-quad cap. Tune rect/font/text to fit more characters.");
        }

        [Test]
        public void Text3D_EllipsisOverflow_KeepsEllipsis_WhenBoldHasNoAlternativeTypeface()
        {
            RunBoldEllipsisCase(m_TextComponent, new Vector2(100, 50));
        }

        [Test]
        public void TextUGUI_EllipsisOverflow_KeepsEllipsis_WhenBoldHasNoAlternativeTypeface()
        {
            RunBoldEllipsisCase(m_TextComponentUGUI, new Vector2(120, 50));
        }

        [Test]
        public void Text3D_EllipsisOverflow_SynthesizesBold_WhenBoldTypefaceLacksEllipsis()
        {
            RunBoldTypefaceWithoutEllipsisCase(m_TextComponent, new Vector2(100, 50));
        }

        [Test]
        public void TextUGUI_EllipsisOverflow_SynthesizesBold_WhenBoldTypefaceLacksEllipsis()
        {
            RunBoldTypefaceWithoutEllipsisCase(m_TextComponentUGUI, new Vector2(120, 50));
        }

        [Test]
        public void TextUGUI_GetPreferredValues_HyphenPrecededByWhitespaceAtNarrowWidth_Terminates()
        {
            // (UUM-152921) Measure read line numbers left over from the previous layout and looped forever on " -".
            TextOverflowModes previousOverflowMode = m_TextComponentUGUI.overflowMode;
            TextWrappingModes previousWrappingMode = m_TextComponentUGUI.textWrappingMode;
            try
            {
                m_TextComponentUGUI.fontSize = 36;
                m_TextComponentUGUI.textWrappingMode = TextWrappingModes.Normal;
                m_TextComponentUGUI.overflowMode = TextOverflowModes.Overflow;
                m_TextComponentUGUI.rectTransform.sizeDelta = new Vector2(25, 50);
                m_TextComponentUGUI.text = "New Text";
                m_TextComponentUGUI.ForceMeshUpdate(ignoreActiveState: true, forceTextReparsing: true);

                m_TextComponentUGUI.text = "a -N";
                Assert.Greater(m_TextComponentUGUI.GetPreferredValues(25, 0).y, 0);

                m_TextComponentUGUI.ForceMeshUpdate(ignoreActiveState: true, forceTextReparsing: true);
                Assert.Greater(m_TextComponentUGUI.textInfo.lineCount, 1);
            }
            finally
            {
                m_TextComponentUGUI.overflowMode = previousOverflowMode;
                m_TextComponentUGUI.textWrappingMode = previousWrappingMode;
            }
        }

        // UUM-133951
        void RunBoldEllipsisCase(TMP_Text component, Vector2 rectSize)
        {
            Assume.That(m_FontAsset.fontWeightTable[k_BoldFontWeightIndex].regularTypeface, Is.Null, "Default font asset must not have a Bold alternative typeface.");

            FontStyles previousFontStyle = component.fontStyle;
            TextOverflowModes previousOverflowMode = component.overflowMode;
            TextWrappingModes previousWrappingMode = component.textWrappingMode;
            try
            {
                component.font = m_FontAsset;
                component.fontStyle = FontStyles.Bold;
                component.textWrappingMode = TextWrappingModes.Normal;
                component.overflowMode = TextOverflowModes.Ellipsis;
                component.rectTransform.sizeDelta = rectSize;
                component.fontSize = 36;
                component.text = new string('A', 2000);
                component.ForceMeshUpdate(ignoreActiveState: true, forceTextReparsing: true);

                LogAssert.NoUnexpectedReceived();
                Assert.AreEqual(TextOverflowModes.Ellipsis, component.overflowMode, "Bold text must not switch Overflow from Ellipsis to Truncate.");
                Assert.IsTrue(component.isTextOverflowing, "Test fixture did not cause text to overflow; ellipsis insertion was not triggered.");

                bool ellipsisEmitted = false;
                for (int i = 0; i < component.textInfo.characterCount; i++)
                {
                    if (component.textInfo.characterInfo[i].character == k_EllipsisCharacter)
                    {
                        ellipsisEmitted = true;
                        break;
                    }
                }

                Assert.IsTrue(ellipsisEmitted, "Expected an ellipsis (U+2026) to be rendered for bold text.");
            }
            finally
            {
                component.fontStyle = previousFontStyle;
                component.overflowMode = previousOverflowMode;
                component.textWrappingMode = previousWrappingMode;
            }
        }

        // UUM-133951
        void RunBoldTypefaceWithoutEllipsisCase(TMP_Text component, Vector2 rectSize)
        {
            TMP_FontAsset boldTypefaceWithoutEllipsis = CreateFontAssetCopyWithoutEllipsis(m_FontAsset);
            TMP_FontAsset previousBoldTypeface = m_FontAsset.fontWeightTable[k_BoldFontWeightIndex].regularTypeface;
            m_FontAsset.fontWeightTable[k_BoldFontWeightIndex].regularTypeface = boldTypefaceWithoutEllipsis;

            FontStyles previousFontStyle = component.fontStyle;
            TextOverflowModes previousOverflowMode = component.overflowMode;
            TextWrappingModes previousWrappingMode = component.textWrappingMode;
            try
            {
                component.font = m_FontAsset;
                component.fontStyle = FontStyles.Bold;
                component.textWrappingMode = TextWrappingModes.Normal;
                component.overflowMode = TextOverflowModes.Ellipsis;
                component.rectTransform.sizeDelta = rectSize;
                component.fontSize = 36;
                component.text = new string('A', 2000);
                component.ForceMeshUpdate(ignoreActiveState: true, forceTextReparsing: true);

                LogAssert.NoUnexpectedReceived();
                Assert.AreEqual(TextOverflowModes.Ellipsis, component.overflowMode, "Bold text must not switch Overflow from Ellipsis to Truncate.");
                Assert.IsTrue(component.isTextOverflowing, "Test fixture did not cause text to overflow; ellipsis insertion was not triggered.");

                TMP_CharacterInfo[] characterInfo = component.textInfo.characterInfo;
                Assume.That(characterInfo[0].isUsingAlternateTypeface, Is.True, "'A' must come from the Bold typeface.");

                int ellipsisIndex = -1;
                for (int i = 0; i < component.textInfo.characterCount; i++)
                {
                    if (characterInfo[i].character == k_EllipsisCharacter)
                    {
                        ellipsisIndex = i;
                        break;
                    }
                }

                Assert.AreNotEqual(-1, ellipsisIndex, "Expected an ellipsis (U+2026) to be rendered for bold text.");
                Assume.That(characterInfo[ellipsisIndex].fontAsset, Is.Not.SameAs(boldTypefaceWithoutEllipsis), "Bold typeface must lack the ellipsis.");
                Assert.IsFalse(characterInfo[ellipsisIndex].isUsingAlternateTypeface, "The regular ellipsis must not inherit the replaced character's alternate-typeface flag.");
                Assert.Less(characterInfo[ellipsisIndex].vertex_BL.uv.w, 0f, "The regular ellipsis must be drawn with synthesized bold.");
            }
            finally
            {
                component.fontStyle = previousFontStyle;
                component.overflowMode = previousOverflowMode;
                component.textWrappingMode = previousWrappingMode;
                m_FontAsset.fontWeightTable[k_BoldFontWeightIndex].regularTypeface = previousBoldTypeface;
                m_FontAsset.ReadFontAssetDefinition();   // drops the Bold-typeface glyphs cached in the lookup table
                DestroyFontAssetCopy(boldTypefaceWithoutEllipsis);
            }
        }

        // Stands in for a Bold typeface that has 'A' but no ellipsis, without depending on a glyph-limited font the test project may not ship.
        static TMP_FontAsset CreateFontAssetCopyWithoutEllipsis(TMP_FontAsset sourceFontAsset)
        {
            TMP_FontAsset fontAssetCopy = Object.Instantiate(sourceFontAsset);
            fontAssetCopy.name = sourceFontAsset.name + " Without Ellipsis";

            // Static, so the copy can neither acquire the ellipsis nor add glyphs to the atlas textures it shares with the source.
            fontAssetCopy.atlasPopulationMode = AtlasPopulationMode.Static;
            fontAssetCopy.characterTable.RemoveAll(character => character.unicode == k_EllipsisCharacter);
            fontAssetCopy.ReadFontAssetDefinition();

            return fontAssetCopy;
        }

        // The copy shares its atlas textures and material with the source font asset; detach them so TMP_FontAsset.OnDestroy leaves them intact.
        static void DestroyFontAssetCopy(TMP_FontAsset fontAssetCopy)
        {
            fontAssetCopy.atlasTextures = null;
            fontAssetCopy.m_AtlasTexture = null;
            fontAssetCopy.material = null;

            Object.DestroyImmediate(fontAssetCopy);
        }
    }
}
