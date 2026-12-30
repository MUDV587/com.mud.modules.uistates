using System;
using UnityEngine;
using TMPro;

namespace MUD.Modules.UIStates
{
    /// <summary>Writes <see cref="TMP_Text.text"/> of a TMP text per state.</summary>
    [Serializable]
    public class UITMPTextBinding : UIStateBinding<TMP_Text, UITMPTextBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;
            [TextArea(2, 5)]
            public string value;
        }

        public override string TargetProperty => "TMP_Text.text";

        protected override string MissingTargetError => "TMP_Text target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(TMP_Text target, StateValue entry)
        {
            target.text = entry.value;
        }
    }
}
