using System;
using UnityEngine;

namespace MUD.Modules.UIStates
{
    /// <summary>Writes <see cref="CanvasGroup.alpha"/> of a CanvasGroup per state.</summary>
    [Serializable]
    public class UICanvasGroupAlphaBinding : UIStateBinding<CanvasGroup, UICanvasGroupAlphaBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;
            [Range(0f, 1f)]
            public float value = 1f;
        }

        public override string TargetProperty => "CanvasGroup.alpha";

        protected override string MissingTargetError => "CanvasGroup target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(CanvasGroup target, StateValue entry)
        {
            target.alpha = entry.value;
        }
    }
}
