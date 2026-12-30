using System;
using UnityEngine;
using UnityEngine.UI;

namespace MUD.Modules.UIStates
{
    /// <summary>Writes the CanvasRenderer alpha of a Graphic with <c>CanvasRenderer.SetAlpha</c>, the same way Unity's <see cref="Toggle"/> shows and hides its checkmark. The serialized <see cref="Graphic.color"/> keeps its alpha; the rendered alpha is multiplied by it.</summary>
    [Serializable]
    public class UIGraphicCanvasRendererAlphaBinding : UIStateBinding<Graphic, UIGraphicCanvasRendererAlphaBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;
            [Range(0f, 1f)]
            public float value = 1f;
        }

        public override string TargetProperty => "Graphic.canvasRenderer.alpha";

        protected override string MissingTargetError => "Graphic target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(Graphic target, StateValue entry)
        {
            target.canvasRenderer.SetAlpha(entry.value);
        }
    }
}
