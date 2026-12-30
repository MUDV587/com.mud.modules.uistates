using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MUD.Modules.UIStates.Demo
{
    /// <summary>
    /// Drives the demo: the buttons call <see cref="UIStateView.TrySetState"/>, the toggle goes
    /// through <see cref="UIToggleStateAdapter"/>, and the label follows
    /// <see cref="UIStateView.StateChanged"/>.
    /// </summary>
    public sealed class UIStatesDemoController : MonoBehaviour
    {
        [SerializeField] private UIStateView stateView;
        [SerializeField] private UIStateView applyView;
        [SerializeField] private TMP_Text stateLabel;
        [SerializeField] private Button[] stateButtons;
        [SerializeField] private int initialState;

        private void OnEnable()
        {
            if (stateView != null)
                stateView.StateChanged += OnStateChanged;
        }

        private void OnDisable()
        {
            if (stateView != null)
                stateView.StateChanged -= OnStateChanged;
        }

        private UnityAction[] buttonActions;

        private void Start()
        {
            if (stateButtons != null)
            {
                buttonActions = new UnityAction[stateButtons.Length];

                for (int i = 0; i < stateButtons.Length; i++)
                {
                    int stateId = i;
                    Button button = stateButtons[i];

                    if (button == null)
                        continue;

                    buttonActions[i] = () => SetState(stateId);
                    button.onClick.AddListener(buttonActions[i]);
                }
            }

            SetState(initialState);
        }

        private void OnDestroy()
        {
            if (stateButtons == null || buttonActions == null)
                return;

            for (int i = 0; i < stateButtons.Length && i < buttonActions.Length; i++)
            {
                if (stateButtons[i] != null && buttonActions[i] != null)
                    stateButtons[i].onClick.RemoveListener(buttonActions[i]);
            }
        }

        public void SetState(int stateId)
        {
            if (!stateView.TrySetState(stateId))
            {
                Debug.LogWarning($"[UIStatesDemo] state {stateId} is not fully configured.", this);
                return;
            }

            // The second view (the Apply button's interactable state) follows the same id.
            if (applyView != null)
                applyView.TrySetState(stateId);
        }

        private void OnStateChanged(UIStateView view, int stateId)
        {
            if (stateLabel != null)
                stateLabel.text = $"Current state: {stateId}";
        }
    }
}
