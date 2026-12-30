using System;
using UnityEngine;

namespace MUD.Modules.UIStates
{
    /// <summary>Sets <see cref="GameObject.SetActive"/> of a target object per state.</summary>
    [Serializable]
    public class UIGameObjectActiveBinding : UIStateBinding<GameObject, UIGameObjectActiveBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;
            public bool value;
        }

        public override string TargetProperty => "GameObject.activeSelf";

        protected override string MissingTargetError => "GameObject target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(GameObject target, StateValue entry)
        {
            target.SetActive(entry.value);
        }
    }
}
