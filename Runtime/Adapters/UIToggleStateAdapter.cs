using UnityEngine;
using UnityEngine.UI;

namespace MUD.Modules.UIStates
{
    /// <summary>Maps a <see cref="Toggle"/>'s isOn onto two states of a <see cref="UIStateView"/>.</summary>
    public class UIToggleStateAdapter : MonoBehaviour
    {
        [SerializeField] private Toggle toggle;
        [SerializeField] private UIStateView stateView;

        [Header("State Mapping")]
        [SerializeField] private int offState = 0;
        [SerializeField] private int onState = 1;

        private void OnEnable()
        {
            if (toggle == null || stateView == null)
                return;

            toggle.onValueChanged.AddListener(OnValueChanged);
            OnValueChanged(toggle.isOn);
        }

        private void OnDisable()
        {
            if (toggle != null)
                toggle.onValueChanged.RemoveListener(OnValueChanged);
        }

        private void OnValueChanged(bool isOn)
        {
            // TrySetState: a missing state is a configuration problem reported by
            // Validate Bindings, not something to log on every toggle click.
            stateView.TrySetState(isOn ? onState : offState);
        }
    }
}
