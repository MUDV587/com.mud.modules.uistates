using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MUD.Modules.UIStates.Tests
{
    public class UIEventTriggerAdapterTests
    {
        private GameObject root;
        private UIStateView view;
        private Image image;
        private UIEventTriggerAdapter adapter;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("TestRoot");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
        }

        private void Build(bool withSelectable)
        {
            view = root.AddComponent<UIStateView>();
            image = CreateImage();

            UIImageColorBinding binding = BindingSetup.WithStates<
                UIImageColorBinding, UIImageColorBinding.StateValue>(
                new UIImageColorBinding(), image,
                (0, (object)Color.gray),
                (1, (object)Color.green),
                (2, (object)Color.blue),
                (3, (object)Color.yellow),
                (4, (object)Color.black));

            view.SetBindings(new UIStateBinding[] { binding });

            GameObject item = new GameObject("Item", typeof(RectTransform));
            item.transform.SetParent(root.transform);

            adapter = item.AddComponent<UIEventTriggerAdapter>();
            BindingSetup.SetField(adapter, "stateView", view);

            if (withSelectable)
                BindingSetup.SetField(adapter, "selectable", item.AddComponent<Button>());
        }

        private Image CreateImage()
        {
            GameObject go = new GameObject("Image", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(root.transform);
            return go.GetComponent<Image>();
        }

        [Test]
        public void PointerAndSelectionEvents_FollowUnityStateOrder()
        {
            Build(false);

            adapter.OnPointerEnter(null);
            Assert.AreEqual(UIStateSelection.Highlighted, adapter.CurrentSelection);
            Assert.AreEqual(1, view.CurrentState);

            adapter.OnPointerDown(null);
            Assert.AreEqual(UIStateSelection.Pressed, adapter.CurrentSelection);
            Assert.AreEqual(2, view.CurrentState);

            adapter.OnPointerUp(null);
            Assert.AreEqual(UIStateSelection.Highlighted, adapter.CurrentSelection);
            Assert.AreEqual(1, view.CurrentState);

            adapter.OnSelect(null);
            Assert.AreEqual(UIStateSelection.Selected, adapter.CurrentSelection);
            Assert.AreEqual(3, view.CurrentState);

            // Leaving the pointer while selected keeps the selected state.
            adapter.OnPointerExit(null);
            Assert.AreEqual(UIStateSelection.Selected, adapter.CurrentSelection);
            Assert.AreEqual(3, view.CurrentState);

            adapter.OnDeselect(null);
            Assert.AreEqual(UIStateSelection.Normal, adapter.CurrentSelection);
            Assert.AreEqual(0, view.CurrentState);
        }

        [Test]
        public void NonInteractableSelectable_UsesTheDisabledState()
        {
            Build(true);

            Selectable selectable = adapter.Selectable;
            Assert.IsNotNull(selectable);

            selectable.interactable = false;
            BindingSetup.InvokePrivate(adapter, "Update");

            Assert.AreEqual(UIStateSelection.Disabled, adapter.CurrentSelection);
            Assert.AreEqual(4, view.CurrentState);
            Assert.AreEqual(Color.black, image.color);

            adapter.OnPointerEnter(null);
            Assert.AreEqual(UIStateSelection.Disabled, adapter.CurrentSelection);

            selectable.interactable = true;
            BindingSetup.InvokePrivate(adapter, "Update");

            Assert.AreEqual(UIStateSelection.Highlighted, adapter.CurrentSelection);
            Assert.AreEqual(1, view.CurrentState);
        }

        [Test]
        public void PointerExit_KeepsPressedUntilPointerUp()
        {
            // Matches Unity's Selectable: dragging out of a pressed element stays Pressed.
            Build(false);

            adapter.OnPointerEnter(null);
            adapter.OnPointerDown(null);
            adapter.OnPointerExit(null);

            Assert.AreEqual(UIStateSelection.Pressed, adapter.CurrentSelection);
            Assert.AreEqual(2, view.CurrentState);

            adapter.OnPointerUp(null);

            Assert.AreEqual(UIStateSelection.Normal, adapter.CurrentSelection);
            Assert.AreEqual(0, view.CurrentState);
        }

        [Test]
        public void RightButton_DoesNotPressOrRelease()
        {
            Build(false);

            var right = new PointerEventData(null)
            {
                button = PointerEventData.InputButton.Right
            };

            adapter.OnPointerEnter(null);
            adapter.OnPointerDown(right);

            Assert.AreEqual(UIStateSelection.Highlighted, adapter.CurrentSelection);
            Assert.AreEqual(1, view.CurrentState);

            adapter.OnPointerDown(new PointerEventData(null));
            Assert.AreEqual(UIStateSelection.Pressed, adapter.CurrentSelection);

            adapter.OnPointerUp(right);
            Assert.AreEqual(UIStateSelection.Pressed, adapter.CurrentSelection);
            Assert.AreEqual(2, view.CurrentState);
        }

        [Test]
        public void RepeatedEventsForTheSameState_DoNotReapply()
        {
            Build(false);

            // Apply the initial state first so it does not count below.
            view.Initialize();

            int changes = 0;
            view.StateChanged += (v, id) => changes++;

            adapter.OnPointerEnter(null);
            adapter.OnPointerEnter(null);
            adapter.OnPointerExit(null);
            adapter.OnPointerExit(null);

            // Highlighted once, then Normal once.
            Assert.AreEqual(2, changes);
        }

        [Test]
        public void OnDisable_ResetsToTheNormalState()
        {
            Build(false);

            adapter.OnPointerEnter(null);
            Assert.AreEqual(1, view.CurrentState);

            BindingSetup.InvokePrivate(adapter, "OnDisable");

            Assert.AreEqual(UIStateSelection.Normal, adapter.CurrentSelection);
            Assert.AreEqual(0, view.CurrentState);
        }
    }
}
