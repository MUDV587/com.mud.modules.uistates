using System;
using UnityEngine;
using TMPro;

namespace MUD.Modules.UIStates
{
    /// <summary>Writes <see cref="TMP_Text.fontSize"/> of a TMP text per state.</summary>
    [Serializable]
    public class UITMPFontSizeBinding : UIStateBinding<TMP_Text, UITMPFontSizeBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;
            [Min(1f)]
            public float value = 36f;
        }

        public override string TargetProperty => "TMP_Text.fontSize";

        protected override string MissingTargetError => "TMP_Text target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(TMP_Text target, StateValue entry)
        {
            target.fontSize = entry.value;
        }
    }
}
