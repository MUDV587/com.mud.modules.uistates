using System;
using UnityEngine;
using UnityEngine.UI.ProceduralImage;

namespace MUD.Modules.UIStates
{
    /// <summary>
    /// Writes only the alpha of <see cref="Graphic.color"/> of a Procedural UI Image
    /// (<c>ProceduralImage</c>), leaving the RGB values as configured. Only compiled when the
    /// optional <c>com.joshh.proceduraluiimage</c> package is installed.
    /// </summary>
    [Serializable]
    public class UIProceduralImageAlphaBinding
        : UIStateBinding<ProceduralImage, UIProceduralImageAlphaBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;

            [Range(0f, 1f)]
            public float value = 1f;
        }

        public override string TargetProperty => "ProceduralImage.color.a";

        protected override string MissingTargetError => "ProceduralImage target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(ProceduralImage target, StateValue entry)
        {
            Color color = target.color;
            color.a = entry.value;
            target.color = color;
        }
    }
}
