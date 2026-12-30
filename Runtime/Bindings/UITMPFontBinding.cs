using System;
using UnityEngine;
using TMPro;

namespace MUD.Modules.UIStates
{
    /// <summary>Writes <see cref="TMP_Text.font"/> of a TMP text per state.</summary>
    [Serializable]
    public class UITMPFontBinding : UIStateBinding<TMP_Text, UITMPFontBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;
            public TMP_FontAsset value;
        }

        public override string TargetProperty => "TMP_Text.font";

        protected override string MissingTargetError => "TMP_Text target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(TMP_Text target, StateValue entry)
        {
            target.font = entry.value;
        }
    }
}
