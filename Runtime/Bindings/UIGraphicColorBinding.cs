using System;
using UnityEngine;
using UnityEngine.UI;

namespace MUD.Modules.UIStates
{
    /// <summary>Writes <see cref="Graphic.color"/> of any Graphic (Image, RawImage, TMP_Text, ...).</summary>
    [Serializable]
    public class UIGraphicColorBinding : UIStateBinding<Graphic, UIGraphicColorBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;
            public Color value = Color.white;
        }

        public override string TargetProperty => "Graphic.color";

        protected override string MissingTargetError => "Graphic target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(Graphic target, StateValue entry)
        {
            target.color = entry.value;
        }
    }
}
