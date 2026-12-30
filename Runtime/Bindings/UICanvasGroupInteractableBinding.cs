using System;
using UnityEngine;

namespace MUD.Modules.UIStates
{
    /// <summary>Writes <see cref="CanvasGroup.interactable"/> of a CanvasGroup per state.</summary>
    [Serializable]
    public class UICanvasGroupInteractableBinding : UIStateBinding<CanvasGroup, UICanvasGroupInteractableBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;
            public bool value = true;
        }

        public override string TargetProperty => "CanvasGroup.interactable";

        protected override string MissingTargetError => "CanvasGroup target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(CanvasGroup target, StateValue entry)
        {
            target.interactable = entry.value;
        }
    }
}
