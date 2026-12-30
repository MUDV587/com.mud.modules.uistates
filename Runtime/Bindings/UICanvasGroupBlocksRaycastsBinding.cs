using System;
using UnityEngine;

namespace MUD.Modules.UIStates
{
    /// <summary>Writes <see cref="CanvasGroup.blocksRaycasts"/> of a CanvasGroup per state.</summary>
    [Serializable]
    public class UICanvasGroupBlocksRaycastsBinding : UIStateBinding<CanvasGroup, UICanvasGroupBlocksRaycastsBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;
            public bool value = true;
        }

        public override string TargetProperty => "CanvasGroup.blocksRaycasts";

        protected override string MissingTargetError => "CanvasGroup target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(CanvasGroup target, StateValue entry)
        {
            target.blocksRaycasts = entry.value;
        }
    }
}
