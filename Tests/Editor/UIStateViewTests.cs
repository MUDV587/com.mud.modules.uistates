using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace MUD.Modules.UIStates.Tests
{
    public class UIStateViewTests
    {
        private GameObject root;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("TestRoot");
        }

        [TearDown]
        public void TearDown()
        {
            // Reset even when an earlier assertion failed and left it raised.
            LogAssert.ignoreFailingMessages = false;
            Object.DestroyImmediate(root);
        }

        private UIStateView CreateView()
        {
            return root.AddComponent<UIStateView>();
        }

        private Image CreateImage(string name)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(root.transform);
            return go.GetComponent<Image>();
        }

        [Test]
        public void ImageColorBinding_AppliesEachStateValue()
        {
            Image image = CreateImage("Image");
            UIStateView view = CreateView();

            UIImageColorBinding binding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.gray),
                (1, (object)Color.blue));

            view.SetBindings(new UIStateBinding[] { binding });
            view.SetState(0);

            Assert.AreEqual(Color.gray, image.color);

            view.SetState(1);

            Assert.AreEqual(Color.blue, image.color);
            Assert.AreEqual(1, view.CurrentState);
        }

        [Test]
        public void MultipleBindings_ApplyTheSameStateId()
        {
            Image image = CreateImage("Image");
            GameObject border = new GameObject("Border");
            border.transform.SetParent(root.transform);
            UIStateView view = CreateView();

            UIImageColorBinding colorBinding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.gray),
                (1, (object)Color.blue));

            UIGameObjectActiveBinding activeBinding = BindingSetup.WithStates<
                UIGameObjectActiveBinding, UIGameObjectActiveBinding.StateValue>(
                new UIGameObjectActiveBinding(), border,
                (0, (object)false),
                (1, (object)true));

            view.SetBindings(new UIStateBinding[] { colorBinding, activeBinding });
            view.SetState(1);

            Assert.AreEqual(Color.blue, image.color);
            Assert.IsTrue(border.activeSelf);

            view.SetState(0);

            Assert.AreEqual(Color.gray, image.color);
            Assert.IsFalse(border.activeSelf);
        }

        [Test]
        public void RequiredBinding_MissingState_ReturnsFalse_AndLeavesTargetsUntouched()
        {
            Image image = CreateImage("Image");
            UIStateView view = CreateView();

            UIImageColorBinding binding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.gray),
                (1, (object)Color.blue));

            view.SetBindings(new UIStateBinding[] { binding });
            view.SetState(0);

            Assert.IsFalse(view.TrySetState(2));
            Assert.AreEqual(Color.gray, image.color);
            Assert.AreEqual(0, view.CurrentState);
        }

        [Test]
        public void OptionalBinding_MissingState_IsSkipped()
        {
            Image image = CreateImage("Image");
            UIStateView view = CreateView();

            UIImageColorBinding binding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.gray));

            BindingSetup.SetRequired(binding, false);

            view.SetBindings(new UIStateBinding[] { binding });
            view.SetState(0);

            Assert.IsTrue(view.TrySetState(5));
            Assert.AreEqual(Color.gray, image.color);
            Assert.AreEqual(5, view.CurrentState);
        }

        [Test]
        public void ValidateBindings_DuplicateStateId_IsInvalid()
        {
            Image image = CreateImage("Image");
            UIStateView view = CreateView();

            UIImageColorBinding binding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (1, (object)Color.gray),
                (1, (object)Color.blue));

            view.SetBindings(new UIStateBinding[] { binding });

            LogAssert.Expect(LogType.Error, new Regex("Duplicate stateId: 1\\."));

            Assert.IsFalse(view.ValidateBindings());
        }

        [Test]
        public void ValidateBindings_MissingTarget_IsInvalid()
        {
            UIStateView view = CreateView();

            UIImageColorBinding binding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), null,
                (0, (object)Color.gray));

            view.SetBindings(new UIStateBinding[] { binding });

            LogAssert.Expect(LogType.Error, new Regex("Image target is missing\\."));

            Assert.IsFalse(view.ValidateBindings());
        }

        [Test]
        public void SelectableInteractableBinding_AppliesEachStateValue()
        {
            GameObject go = new GameObject("Button", typeof(RectTransform), typeof(Button));
            go.transform.SetParent(root.transform);
            Button button = go.GetComponent<Button>();
            UIStateView view = CreateView();

            UISelectableInteractableBinding binding = BindingSetup.WithStates<
                UISelectableInteractableBinding, UISelectableInteractableBinding.StateValue>(
                new UISelectableInteractableBinding(), button,
                (0, (object)false),
                (1, (object)true));

            view.SetBindings(new UIStateBinding[] { binding });

            view.SetState(0);
            Assert.IsFalse(button.interactable);

            view.SetState(1);
            Assert.IsTrue(button.interactable);
        }

        [Test]
        public void ImageSpriteBinding_AppliesEachStateValue()
        {
            Image image = CreateImage("Image");
            UIStateView view = CreateView();

            Sprite off = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), Vector2.zero);
            Sprite on = Sprite.Create(Texture2D.blackTexture, new Rect(0, 0, 1, 1), Vector2.zero);

            UIImageSpriteBinding binding = BindingSetup.WithStates<
                UIImageSpriteBinding, UIImageSpriteBinding.StateValue>(
                new UIImageSpriteBinding(), image,
                (0, (object)off),
                (1, (object)on));

            view.SetBindings(new UIStateBinding[] { binding });

            view.SetState(0);
            Assert.AreEqual(off, image.sprite);

            view.SetState(1);
            Assert.AreEqual(on, image.sprite);

            Object.DestroyImmediate(off);
            Object.DestroyImmediate(on);
        }

        [Test]
        public void RectTransformBindings_ApplySizeDeltaAndPosition()
        {
            GameObject rectGo = new GameObject("Rect", typeof(RectTransform));
            rectGo.transform.SetParent(root.transform);
            RectTransform target = rectGo.GetComponent<RectTransform>();
            UIStateView view = CreateView();

            UIRectTransformSizeDeltaBinding sizeBinding = BindingSetup.WithStates<
                UIRectTransformSizeDeltaBinding, UIRectTransformSizeDeltaBinding.StateValue>(
                new UIRectTransformSizeDeltaBinding(), target,
                (0, (object)new Vector2(100f, 40f)),
                (1, (object)new Vector2(200f, 80f)));

            UIRectTransformAnchoredPositionBinding positionBinding = BindingSetup.WithStates<
                UIRectTransformAnchoredPositionBinding, UIRectTransformAnchoredPositionBinding.StateValue>(
                new UIRectTransformAnchoredPositionBinding(), target,
                (0, (object)new Vector2(0f, 0f)),
                (1, (object)new Vector2(12f, -34f)));

            view.SetBindings(new UIStateBinding[] { sizeBinding, positionBinding });
            view.SetState(1);

            Assert.AreEqual(new Vector2(200f, 80f), target.sizeDelta);
            Assert.AreEqual(new Vector2(12f, -34f), target.anchoredPosition);

            view.SetState(0);

            Assert.AreEqual(new Vector2(100f, 40f), target.sizeDelta);
            Assert.AreEqual(new Vector2(0f, 0f), target.anchoredPosition);
        }

        [Test]
        public void CanvasGroupBindings_ApplyAlphaInteractableAndBlocksRaycasts()
        {
            CanvasGroup group = root.AddComponent<CanvasGroup>();
            UIStateView view = CreateView();

            UICanvasGroupAlphaBinding alphaBinding = BindingSetup.WithStates<
                UICanvasGroupAlphaBinding, UICanvasGroupAlphaBinding.StateValue>(
                new UICanvasGroupAlphaBinding(), group,
                (0, (object)0.5f),
                (1, (object)1f));

            UICanvasGroupInteractableBinding interactableBinding = BindingSetup.WithStates<
                UICanvasGroupInteractableBinding, UICanvasGroupInteractableBinding.StateValue>(
                new UICanvasGroupInteractableBinding(), group,
                (0, (object)false),
                (1, (object)true));

            UICanvasGroupBlocksRaycastsBinding blocksBinding = BindingSetup.WithStates<
                UICanvasGroupBlocksRaycastsBinding, UICanvasGroupBlocksRaycastsBinding.StateValue>(
                new UICanvasGroupBlocksRaycastsBinding(), group,
                (0, (object)false),
                (1, (object)true));

            view.SetBindings(new UIStateBinding[] { alphaBinding, interactableBinding, blocksBinding });
            view.SetState(0);

            Assert.AreEqual(0.5f, group.alpha);
            Assert.IsFalse(group.interactable);
            Assert.IsFalse(group.blocksRaycasts);

            view.SetState(1);

            Assert.AreEqual(1f, group.alpha);
            Assert.IsTrue(group.interactable);
            Assert.IsTrue(group.blocksRaycasts);
        }

        [Test]
        public void TmpBindings_ApplyFontSizeFontStyleAndFont()
        {
            // Creating a TMP component in EditMode may log about missing TMP settings;
            // that is unrelated to the bindings under test.
            LogAssert.ignoreFailingMessages = true;

            GameObject go = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(root.transform);
            TMP_Text text = go.GetComponent<TMP_Text>();
            UIStateView view = CreateView();

            // Use a real font asset; a bare ScriptableObject instance cannot be read by TMP.
            TMP_FontAsset font = TMP_Settings.defaultFontAsset;

            if (font == null)
                font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");

            UITMPFontSizeBinding sizeBinding = BindingSetup.WithStates<
                UITMPFontSizeBinding, UITMPFontSizeBinding.StateValue>(
                new UITMPFontSizeBinding(), text,
                (0, (object)20f),
                (1, (object)40f));

            UITMPFontStyleBinding styleBinding = BindingSetup.WithStates<
                UITMPFontStyleBinding, UITMPFontStyleBinding.StateValue>(
                new UITMPFontStyleBinding(), text,
                (0, (object)FontStyles.Normal),
                (1, (object)FontStyles.Bold));

            List<UIStateBinding> bindings = new List<UIStateBinding> { sizeBinding, styleBinding };

            if (font != null)
            {
                UITMPFontBinding fontBinding = BindingSetup.WithStates<
                    UITMPFontBinding, UITMPFontBinding.StateValue>(
                    new UITMPFontBinding(), text,
                    (1, (object)font));

                BindingSetup.SetRequired(fontBinding, false);
                bindings.Add(fontBinding);
            }

            view.SetBindings(bindings);
            view.SetState(0);

            Assert.AreEqual(20f, text.fontSize);
            Assert.AreEqual(FontStyles.Normal, text.fontStyle);

            view.SetState(1);

            Assert.AreEqual(40f, text.fontSize);
            Assert.AreEqual(FontStyles.Bold, text.fontStyle);

            if (font != null)
                Assert.AreEqual(font, text.font);
        }

        [Test]
        public void ValidateBindings_RequiredBindingMissingAllowedState_IsInvalid()
        {
            Image image = CreateImage("Image");
            UIStateView view = CreateView();

            UIImageColorBinding binding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.gray),
                (1, (object)Color.blue));

            view.SetAllowedStates(new[] { 0, 1, 2 });
            view.SetBindings(new UIStateBinding[] { binding });

            LogAssert.Expect(LogType.Error, new Regex("missing required states: 2"));

            Assert.IsFalse(view.ValidateBindings());
        }

        [Test]
        public void ValidateBindings_OptionalBindingMissingAllowedState_IsValid()
        {
            Image image = CreateImage("Image");
            UIStateView view = CreateView();

            UIImageColorBinding binding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.gray));

            BindingSetup.SetRequired(binding, false);

            view.SetAllowedStates(new[] { 0, 1 });
            view.SetBindings(new UIStateBinding[] { binding });

            Assert.IsTrue(view.ValidateBindings());
        }

        [Test]
        public void ValidateBindings_CompleteCoverage_IsValid()
        {
            Image image = CreateImage("Image");
            UIStateView view = CreateView();

            UIImageColorBinding binding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.gray),
                (1, (object)Color.blue));

            view.SetAllowedStates(new[] { 0, 1 });
            view.SetBindings(new UIStateBinding[] { binding });

            Assert.IsTrue(view.ValidateBindings());
        }

        [Test]
        public void ValidateBindings_InitialStateNotAllowed_IsInvalid()
        {
            Image image = CreateImage("Image");
            UIStateView view = CreateView();

            UIImageColorBinding binding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.gray),
                (1, (object)Color.blue));

            BindingSetup.SetField(view, "initialState", 5);
            view.SetAllowedStates(new[] { 0, 1 });
            view.SetBindings(new UIStateBinding[] { binding });

            LogAssert.Expect(LogType.Error, new Regex("Initial state 5 is not in the allowed state list"));

            Assert.IsFalse(view.ValidateBindings());
        }

        [Test]
        public void ValidateBindings_TwoBindingsWritingSameProperty_IsInvalid()
        {
            Image image = CreateImage("Image");
            UIStateView view = CreateView();

            UIImageColorBinding first = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.gray));

            UIImageColorBinding second = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.blue));

            view.SetBindings(new UIStateBinding[] { first, second });

            LogAssert.Expect(LogType.Error, new Regex("which binding \\[0\\] already writes"));

            Assert.IsFalse(view.ValidateBindings());
        }

        [Test]
        public void ValidateBindings_DifferentPropertiesOnSameTarget_IsValid()
        {
            GameObject rectGo = new GameObject("Rect", typeof(RectTransform));
            rectGo.transform.SetParent(root.transform);
            RectTransform target = rectGo.GetComponent<RectTransform>();
            UIStateView view = CreateView();

            UIRectTransformSizeDeltaBinding sizeBinding = BindingSetup.WithStates<
                UIRectTransformSizeDeltaBinding, UIRectTransformSizeDeltaBinding.StateValue>(
                new UIRectTransformSizeDeltaBinding(), target,
                (0, (object)new Vector2(10f, 10f)));

            UIRectTransformAnchoredPositionBinding positionBinding = BindingSetup.WithStates<
                UIRectTransformAnchoredPositionBinding, UIRectTransformAnchoredPositionBinding.StateValue>(
                new UIRectTransformAnchoredPositionBinding(), target,
                (0, (object)new Vector2(1f, 2f)));

            view.SetBindings(new UIStateBinding[] { sizeBinding, positionBinding });

            Assert.IsTrue(view.ValidateBindings());
        }

        [Test]
        public void GraphicColorBinding_WorksOnAnyGraphic()
        {
            GameObject go = new GameObject("Raw", typeof(RectTransform), typeof(RawImage));
            go.transform.SetParent(root.transform);
            Graphic graphic = go.GetComponent<Graphic>();
            UIStateView view = CreateView();

            UIGraphicColorBinding binding = BindingSetup.WithStates<
                UIGraphicColorBinding, UIGraphicColorBinding.StateValue>(
                new UIGraphicColorBinding(), graphic,
                (0, (object)Color.red),
                (1, (object)Color.green));

            view.SetBindings(new UIStateBinding[] { binding });

            view.SetState(0);
            Assert.AreEqual(Color.red, graphic.color);

            view.SetState(1);
            Assert.AreEqual(Color.green, graphic.color);
        }

        [Test]
        public void GraphicAlphaBinding_KeepsRgbAndChangesAlphaOnly()
        {
            Image image = CreateImage("Image");
            image.color = new Color(0.2f, 0.4f, 0.6f, 1f);
            UIStateView view = CreateView();

            UIGraphicAlphaBinding binding = BindingSetup.WithStates<
                UIGraphicAlphaBinding, UIGraphicAlphaBinding.StateValue>(
                new UIGraphicAlphaBinding(), image,
                (0, (object)1f),
                (1, (object)0.25f));

            view.SetBindings(new UIStateBinding[] { binding });

            view.SetState(1);

            Assert.AreEqual(0.25f, image.color.a, 0.0001f);
            Assert.AreEqual(0.2f, image.color.r, 0.0001f);
            Assert.AreEqual(0.4f, image.color.g, 0.0001f);
            Assert.AreEqual(0.6f, image.color.b, 0.0001f);

            view.SetState(0);

            Assert.AreEqual(1f, image.color.a, 0.0001f);
        }

        [Test]
        public void ImageAlphaBinding_KeepsRgbAndChangesAlphaOnly()
        {
            Image image = CreateImage("Image");
            image.color = new Color(0.1f, 0.2f, 0.3f, 1f);
            UIStateView view = CreateView();

            UIImageAlphaBinding binding = BindingSetup.WithStates<
                UIImageAlphaBinding, UIImageAlphaBinding.StateValue>(
                new UIImageAlphaBinding(), image,
                (0, (object)1f),
                (1, (object)0.5f));

            view.SetBindings(new UIStateBinding[] { binding });

            view.SetState(1);

            Assert.AreEqual(0.5f, image.color.a, 0.0001f);
            Assert.AreEqual(0.1f, image.color.r, 0.0001f);
            Assert.AreEqual(0.2f, image.color.g, 0.0001f);
            Assert.AreEqual(0.3f, image.color.b, 0.0001f);
        }

        [Test]
        public void TmpAlphaBinding_KeepsRgbAndChangesAlphaOnly()
        {
            LogAssert.ignoreFailingMessages = true;

            GameObject go = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(root.transform);
            TMP_Text text = go.GetComponent<TMP_Text>();
            text.color = new Color(0.4f, 0.5f, 0.6f, 1f);

            UIStateView view = CreateView();

            UITMPAlphaBinding binding = BindingSetup.WithStates<
                UITMPAlphaBinding, UITMPAlphaBinding.StateValue>(
                new UITMPAlphaBinding(), text,
                (0, (object)1f),
                (1, (object)0.2f));

            view.SetBindings(new UIStateBinding[] { binding });

            view.SetState(1);

            Assert.AreEqual(0.2f, text.color.a, 0.0001f);
            Assert.AreEqual(0.4f, text.color.r, 0.0001f);
            Assert.AreEqual(0.5f, text.color.g, 0.0001f);
            Assert.AreEqual(0.6f, text.color.b, 0.0001f);
        }

        [Test]
        public void GraphicCanvasRendererAlphaBinding_HidesGraphicWithoutTouchingColor()
        {
            Image image = CreateImage("Image");
            image.color = new Color(1f, 1f, 1f, 1f);
            UIStateView view = CreateView();

            UIGraphicCanvasRendererAlphaBinding binding = BindingSetup.WithStates<
                UIGraphicCanvasRendererAlphaBinding, UIGraphicCanvasRendererAlphaBinding.StateValue>(
                new UIGraphicCanvasRendererAlphaBinding(), image,
                (0, (object)0f),
                (1, (object)1f));

            view.SetBindings(new UIStateBinding[] { binding });

            view.SetState(0);

            Assert.AreEqual(0f, image.canvasRenderer.GetAlpha(), 0.0001f);
            Assert.AreEqual(1f, image.color.a, 0.0001f);

            view.SetState(1);

            Assert.AreEqual(1f, image.canvasRenderer.GetAlpha(), 0.0001f);
        }

        [Test]
        public void DisabledBinding_IsNotApplied_AndDoesNotBlockRequiredCheck()
        {
            Image image = CreateImage("Image");
            GameObject border = new GameObject("Border");
            border.transform.SetParent(root.transform);
            border.SetActive(false);
            UIStateView view = CreateView();

            UIImageColorBinding colorBinding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.gray),
                (1, (object)Color.blue));

            UIGameObjectActiveBinding activeBinding = BindingSetup.WithStates<
                UIGameObjectActiveBinding, UIGameObjectActiveBinding.StateValue>(
                new UIGameObjectActiveBinding(), border,
                (0, (object)true),
                (1, (object)true));

            activeBinding.Enabled = false;

            view.SetBindings(new UIStateBinding[] { colorBinding, activeBinding });

            Assert.IsTrue(view.TrySetState(1));
            Assert.AreEqual(Color.blue, image.color);

            // The disabled binding must not be applied, and must not block the required check.
            Assert.IsFalse(border.activeSelf);
            Assert.AreEqual(1, view.CurrentState);
        }

        [Test]
        public void Validation_SkipsDisabledBindings()
        {
            UIStateView view = CreateView();

            UIImageColorBinding brokenBinding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), null,
                (0, (object)Color.gray));

            brokenBinding.Enabled = false;

            view.SetAllowedStates(new[] { 0, 1 });
            view.SetBindings(new UIStateBinding[] { brokenBinding });

            Assert.IsTrue(view.ValidateBindings());
        }

        [Test]
        public void BindingDisplayNames_AreDistinctComponentDotPropertyNames()
        {
            System.Type[] types = typeof(UIStateBinding).Assembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && typeof(UIStateBinding).IsAssignableFrom(t))
                .ToArray();

            string[] names = types
                .Select(t => ((UIStateBinding)System.Activator.CreateInstance(t)).DisplayName)
                .ToArray();

            CollectionAssert.AllItemsAreUnique(names);

            foreach (string name in names)
            {
                Assert.IsNotNull(name);
                Assert.IsTrue(name.Contains("."), name + " should look like Component.property");
            }
        }

        [Test]
        public void Reinitialize_RecoversAfterConfigurationIsFixed()
        {
            Image image = CreateImage("Image");
            UIStateView view = CreateView();

            UIImageColorBinding binding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), null,
                (0, (object)Color.gray),
                (1, (object)Color.blue));

            view.SetBindings(new UIStateBinding[] { binding });

            LogAssert.Expect(LogType.Error, new Regex("Image target is missing"));
            view.Initialize();

            Assert.IsFalse(view.IsConfigured);
            Assert.IsFalse(view.TrySetState(0));

            // Fix the configuration, then reinitialize.
            BindingSetup.SetField(binding, "target", image);
            view.Reinitialize();

            Assert.IsTrue(view.IsConfigured);
            Assert.IsTrue(view.TrySetState(1));
            Assert.AreEqual(Color.blue, image.color);
            Assert.AreEqual(1, view.CurrentState);
        }

        [Test]
        public void Initialize_RunsAgainOnlyWhenThePreviousValidationFailed()
        {
            Image image = CreateImage("Image");
            UIStateView view = CreateView();

            UIImageColorBinding binding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.gray),
                (1, (object)Color.blue));

            view.SetBindings(new UIStateBinding[] { binding });
            view.Initialize();
            view.SetState(1);

            // Configuration is valid: a second Initialize is a no-op and must not reset the state.
            view.Initialize();

            Assert.AreEqual(1, view.CurrentState);
            Assert.AreEqual(Color.blue, image.color);
        }

        [Test]
        public void SetBindings_ReplacesTheListAndReappliesOnTheNextState()
        {
            Image image = CreateImage("Image");
            UIStateView view = CreateView();

            UIImageColorBinding first = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.gray),
                (1, (object)Color.blue));

            view.SetBindings(new UIStateBinding[] { first });
            view.SetState(1);
            Assert.AreEqual(Color.blue, image.color);

            UIImageColorBinding replacement = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.red),
                (1, (object)Color.green));

            view.SetBindings(new UIStateBinding[] { replacement, null });

            Assert.AreEqual(1, view.Bindings.Count);

            Assert.IsTrue(view.TrySetState(1));
            Assert.AreEqual(Color.green, image.color);
        }

        [Test]
        public void Refresh_ReappliesCurrentState()
        {
            Image image = CreateImage("Image");
            UIStateView view = CreateView();

            UIImageColorBinding binding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.gray),
                (1, (object)Color.blue));

            view.SetBindings(new UIStateBinding[] { binding });
            view.SetState(1);

            image.color = Color.black;
            view.Refresh();

            Assert.AreEqual(Color.blue, image.color);
        }

        [Test]
        public void SetAllowedStates_DropsDuplicates()
        {
            UIStateView view = CreateView();

            view.SetAllowedStates(new[] { 0, 1, 1, 2, 0 });

            CollectionAssert.AreEqual(new[] { 0, 1, 2 }, view.AllowedStates);
        }

        [Test]
        public void Validation_ReportsNullBindingEntry()
        {
            UIStateView view = CreateView();

            BindingSetup.SetField(view, "bindings", new List<UIStateBinding> { null });

            LogAssert.Expect(LogType.Error, new Regex("Binding index 0 is null\\."));

            Assert.IsFalse(view.ValidateBindings());
        }

        [Test]
        public void ToggleAdapter_DrivesStateFromToggleValue()
        {
            Image image = CreateImage("Image");
            UIStateView view = CreateView();

            UIImageColorBinding binding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.gray),
                (1, (object)Color.blue));

            view.SetBindings(new UIStateBinding[] { binding });

            GameObject toggleObject = new GameObject("Toggle", typeof(RectTransform), typeof(Toggle));
            toggleObject.transform.SetParent(root.transform);
            var toggle = toggleObject.GetComponent<Toggle>();
            var adapter = toggleObject.AddComponent<UIToggleStateAdapter>();

            BindingSetup.SetField(adapter, "toggle", toggle);
            BindingSetup.SetField(adapter, "stateView", view);
            BindingSetup.SetField(adapter, "offState", 0);
            BindingSetup.SetField(adapter, "onState", 1);

            // OnEnable does not run for a plain component in EditMode; call it directly.
            BindingSetup.InvokePrivate(adapter, "OnEnable");

            Assert.AreEqual(0, view.CurrentState);
            Assert.AreEqual(Color.gray, image.color);

            toggle.isOn = true;
            Assert.AreEqual(1, view.CurrentState);
            Assert.AreEqual(Color.blue, image.color);

            toggle.isOn = false;
            Assert.AreEqual(0, view.CurrentState);
            Assert.AreEqual(Color.gray, image.color);

            BindingSetup.InvokePrivate(adapter, "OnDisable");
            toggle.isOn = true;
            Assert.AreEqual(0, view.CurrentState);
        }

        [Test]
        public void StateChanged_FiresOnlyForAppliedStates()
        {
            Image image = CreateImage("Image");
            UIStateView view = CreateView();

            UIImageColorBinding binding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.gray),
                (1, (object)Color.blue));

            view.SetBindings(new UIStateBinding[] { binding });
            view.Initialize();

            List<int> received = new List<int>();
            view.StateChanged += (v, stateId) => received.Add(stateId);

            view.SetState(1);
            Assert.IsFalse(view.TrySetState(7));
            Assert.IsFalse(view.TrySetState(9));

            CollectionAssert.AreEqual(new[] { 1 }, received);
        }

        [Test]
        public void InitialState_IsAppliedOnInitialize()
        {
            Image image = CreateImage("Image");
            UIStateView view = CreateView();

            UIImageColorBinding binding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.gray),
                (1, (object)Color.blue));

            BindingSetup.SetField(view, "initialState", 1);
            view.SetBindings(new UIStateBinding[] { binding });
            view.Initialize();

            Assert.AreEqual(Color.blue, image.color);
            Assert.AreEqual(1, view.CurrentState);
        }
    }
}
