using System;
using UnityEngine;
using UnityEngine.UI;

namespace MUD.Modules.UIStates
{
    /// <summary>Writes <see cref="Image.sprite"/> of an <see cref="Image"/> per state.</summary>
    [Serializable]
    public class UIImageSpriteBinding : UIStateBinding<Image, UIImageSpriteBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;
            public Sprite value;
        }

        public override string TargetProperty => "Image.sprite";

        protected override string MissingTargetError => "Image target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(Image target, StateValue entry)
        {
            target.sprite = entry.value;
        }
    }
}
