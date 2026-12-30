using System;
using UnityEngine;
using TMPro;

namespace MUD.Modules.UIStates
{
    /// <summary>Writes <see cref="TMP_Text.color"/> of a TMP text per state.</summary>
    [Serializable]
    public class UITMPColorBinding : UIStateBinding<TMP_Text, UITMPColorBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;
            public Color value = Color.white;
        }

        public override string TargetProperty => "TMP_Text.color";

        protected override string MissingTargetError => "TMP_Text target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(TMP_Text target, StateValue entry)
        {
            target.color = entry.value;
        }
    }
}
