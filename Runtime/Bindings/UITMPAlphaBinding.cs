using System;
using TMPro;
using UnityEngine;

namespace MUD.Modules.UIStates
{
    /// <summary>
    /// Writes only the alpha of <see cref="TMP_Text.color"/> of a TMP text, leaving the RGB
    /// values as they are configured in the prefab.
    /// </summary>
    [Serializable]
    public class UITMPAlphaBinding : UIStateBinding<TMP_Text, UITMPAlphaBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;

            [Range(0f, 1f)]
            public float value = 1f;
        }

        public override string TargetProperty => "TMP_Text.color.a";

        protected override string MissingTargetError => "TMP_Text target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(TMP_Text target, StateValue entry)
        {
            Color color = target.color;
            color.a = entry.value;
            target.color = color;
        }
    }
}
