using System;
using UnityEngine;
using TMPro;

namespace MUD.Modules.UIStates
{
    /// <summary>Writes <see cref="TMP_Text.fontStyle"/> of a TMP text per state.</summary>
    [Serializable]
    public class UITMPFontStyleBinding : UIStateBinding<TMP_Text, UITMPFontStyleBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;
            public FontStyles value = FontStyles.Normal;
        }

        public override string TargetProperty => "TMP_Text.fontStyle";

        protected override string MissingTargetError => "TMP_Text target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(TMP_Text target, StateValue entry)
        {
            target.fontStyle = entry.value;
        }
    }
}
