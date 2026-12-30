using System;
using UnityEngine;
using UnityEngine.UI;

namespace MUD.Modules.UIStates
{
    /// <summary>
    /// Writes only the alpha of <see cref="Graphic.color"/> of an <see cref="Image"/>, leaving
    /// the RGB values as they are configured in the prefab.
    /// </summary>
    [Serializable]
    public class UIImageAlphaBinding : UIStateBinding<Image, UIImageAlphaBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;

            [Range(0f, 1f)]
            public float value = 1f;
        }

        public override string TargetProperty => "Image.color.a";

        protected override string MissingTargetError => "Image target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(Image target, StateValue entry)
        {
            Color color = target.color;
            color.a = entry.value;
            target.color = color;
        }
    }
}
