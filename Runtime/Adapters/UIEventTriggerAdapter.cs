using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MUD.Modules.UIStates
{
    /// <summary>The five interaction states a pointer/selection driven element can be in.</summary>
    public enum UIStateSelection
    {
        Normal = 0,
        Highlighted = 1,
        Pressed = 2,
        Selected = 3,
        Disabled = 4
    }

    /// <summary>
    /// Drives a <see cref="UIStateView"/> from the pointer and selection events uGUI sends to
    /// this object, so a plain <see cref="Button"/>, <see cref="Toggle"/> or any other
    /// selectable does not need to be replaced or subclassed.
    /// <para>
    /// It implements the same handler interfaces as <c>EventTrigger</c>; both receive the
    /// events, so an EventTrigger on the object keeps working for other callbacks.
    /// The resolved state follows Unity's own order:
    /// Disabled, Pressed, Selected, Highlighted, Normal.
    /// </para>
    /// </summary>
    [AddComponentMenu("UI/UIState Event Adapter")]
    [DisallowMultipleComponent]
    public class UIEventTriggerAdapter : MonoBehaviour,
        IPointerEnterHandler,
        IPointerExitHandler,
        IPointerDownHandler,
        IPointerUpHandler,
        ISelectHandler,
        IDeselectHandler
    {
        [SerializeField] private UIStateView stateView;

        [Tooltip("Optional. When assigned and not interactable, the disabled state is applied.")]
        [SerializeField] private Selectable selectable;

        [Header("State Mapping")]
        [SerializeField] private int normalState;
        [SerializeField] private int highlightedState = 1;
        [SerializeField] private int pressedState = 2;
        [SerializeField] private int selectedState = 3;
        [SerializeField] private int disabledState = 4;

        private bool isPointerInside;
        private bool isPointerDown;
        private bool hasSelection;
        private bool lastInteractable = true;
        private bool forwarding;
        private bool hasApplied;
        private int lastAppliedState;

        /// <summary>The view driven by this object's interaction state.</summary>
        public UIStateView StateView
        {
            get => stateView;
            set => stateView = value;
        }

        /// <summary>Optional selectable whose interactable flag selects the disabled state.</summary>
        public Selectable Selectable
        {
            get => selectable;
            set => selectable = value;
        }

        /// <summary>Interaction state currently resolved from the events received so far.</summary>
        public UIStateSelection CurrentSelection
        {
            get
            {
                if (selectable != null && !selectable.interactable)
                    return UIStateSelection.Disabled;

                if (isPointerDown)
                    return UIStateSelection.Pressed;

                if (hasSelection)
                    return UIStateSelection.Selected;

                if (isPointerInside)
                    return UIStateSelection.Highlighted;

                return UIStateSelection.Normal;
            }
        }

        private void OnEnable()
        {
            if (selectable != null)
                lastInteractable = selectable.interactable;

            Apply();
        }

        private void OnDisable()
        {
            isPointerInside = false;
            isPointerDown = false;
            hasSelection = false;

            // Force the reset to be written so a hidden element does not keep a hover state.
            hasApplied = false;
            Apply();
        }

        private void Update()
        {
            if (selectable == null || selectable.interactable == lastInteractable)
                return;

            lastInteractable = selectable.interactable;
            Apply();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            isPointerInside = true;
            Apply();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            // Unity's Selectable keeps the pressed state while the pointer is dragged out;
            // it only clears on pointer up, so this does not touch isPointerDown.
            isPointerInside = false;
            Apply();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData != null && eventData.button != PointerEventData.InputButton.Left)
                return;

            isPointerDown = true;
            Apply();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData != null && eventData.button != PointerEventData.InputButton.Left)
                return;

            isPointerDown = false;
            Apply();
        }

        public void OnSelect(BaseEventData eventData)
        {
            hasSelection = true;
            Apply();
        }

        public void OnDeselect(BaseEventData eventData)
        {
            hasSelection = false;
            Apply();
        }

        private void Apply()
        {
            if (forwarding || stateView == null)
                return;

            int stateId = ResolveSelection(CurrentSelection);

            // Repeated events that resolve to the same state must not rewrite every binding
            // and raise StateChanged again.
            if (hasApplied && stateId == lastAppliedState)
                return;

            // Applying a state can toggle the selectable through a binding, which would call
            // Update again next frame; the guard keeps that from recursing.
            forwarding = true;

            try
            {
                // TrySetState: a missing state is a configuration problem reported by
                // Validate Bindings, not something to log on every pointer event.
                if (stateView.TrySetState(stateId))
                {
                    lastAppliedState = stateId;
                    hasApplied = true;
                }
            }
            finally
            {
                forwarding = false;
            }
        }

        private int ResolveSelection(UIStateSelection selection)
        {
            switch (selection)
            {
                case UIStateSelection.Highlighted:
                    return highlightedState;

                case UIStateSelection.Pressed:
                    return pressedState;

                case UIStateSelection.Selected:
                    return selectedState;

                case UIStateSelection.Disabled:
                    return disabledState;

                default:
                    return normalState;
            }
        }
    }
}
