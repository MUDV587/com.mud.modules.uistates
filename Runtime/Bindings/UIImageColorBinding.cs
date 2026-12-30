using System;
using UnityEngine;
using UnityEngine.UI;

namespace MUD.Modules.UIStates
{
    /// <summary>Writes <see cref="Graphic.color"/> of an <see cref="Image"/> per state.</summary>
    [Serializable]
    public class UIImageColorBinding : UIStateBinding<Image, UIImageColorBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;
            public Color value = Color.white;
        }

        public override string TargetProperty => "Image.color";

        protected override string MissingTargetError => "Image target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(Image target, StateValue entry)
        {
            target.color = entry.value;
        }
    }
}
