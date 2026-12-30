using System;
using UnityEngine;
using UnityEngine.UI.ProceduralImage;

namespace MUD.Modules.UIStates
{
    /// <summary>
    /// Writes <see cref="Graphic.color"/> of a Procedural UI Image (<c>ProceduralImage</c>).
    /// Only compiled when the optional <c>com.joshh.proceduraluiimage</c> package is installed.
    /// </summary>
    [Serializable]
    public class UIProceduralImageColorBinding
        : UIStateBinding<ProceduralImage, UIProceduralImageColorBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;
            public Color value = Color.white;
        }

        public override string TargetProperty => "ProceduralImage.color";

        protected override string MissingTargetError => "ProceduralImage target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(ProceduralImage target, StateValue entry)
        {
            target.color = entry.value;
        }
    }
}
