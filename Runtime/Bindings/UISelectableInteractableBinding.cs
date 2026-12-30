using System;
using UnityEngine;
using UnityEngine.UI;

namespace MUD.Modules.UIStates
{
    /// <summary>Writes <see cref="Selectable.interactable"/> of a selectable per state.</summary>
    [Serializable]
    public class UISelectableInteractableBinding : UIStateBinding<Selectable, UISelectableInteractableBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;
            public bool value = true;
        }

        public override string TargetProperty => "Selectable.interactable";

        protected override string MissingTargetError => "Selectable target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(Selectable target, StateValue entry)
        {
            target.interactable = entry.value;
        }
    }
}
