using System;
using UnityEngine;

namespace MUD.Modules.UIStates
{
    /// <summary>Writes <see cref="RectTransform.sizeDelta"/> of a RectTransform per state.</summary>
    [Serializable]
    public class UIRectTransformSizeDeltaBinding : UIStateBinding<RectTransform, UIRectTransformSizeDeltaBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;
            public Vector2 value;
        }

        public override string TargetProperty => "RectTransform.sizeDelta";

        protected override string MissingTargetError => "RectTransform target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(RectTransform target, StateValue entry)
        {
            target.sizeDelta = entry.value;
        }
    }
}
