using System;
using UnityEngine;

namespace MUD.Modules.UIStates
{
    /// <summary>Writes <see cref="RectTransform.anchoredPosition"/> of a RectTransform per state.</summary>
    [Serializable]
    public class UIRectTransformAnchoredPositionBinding : UIStateBinding<RectTransform, UIRectTransformAnchoredPositionBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;
            public Vector2 value;
        }

        public override string TargetProperty => "RectTransform.anchoredPosition";

        protected override string MissingTargetError => "RectTransform target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(RectTransform target, StateValue entry)
        {
            target.anchoredPosition = entry.value;
        }
    }
}
