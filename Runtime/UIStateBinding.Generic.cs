using System;
using System.Collections.Generic;
using UnityEngine;

namespace MUD.Modules.UIStates
{
    /// <summary>
    /// Base class for bindings that write one property of a target object. Concrete bindings
    /// declare the target type and their state entry type, then only provide the property name,
    /// the missing-target message, how to read the state id and how to write the value.
    /// </summary>
    [Serializable]
    public abstract class UIStateBinding<TTarget, TEntry> : UIStateBinding
        where TTarget : UnityEngine.Object
        where TEntry : class
    {
        [SerializeField] protected TTarget target;
        [SerializeField] protected List<TEntry> states = new List<TEntry>();

        [NonSerialized]
        private Dictionary<int, TEntry> lookup;

        public override UnityEngine.Object TargetObject => target;

        /// <summary>Error reported by <see cref="Validate"/> when the target is not assigned.</summary>
        protected abstract string MissingTargetError { get; }

        protected abstract int GetStateId(TEntry entry);

        protected abstract void Write(TTarget target, TEntry entry);

        protected override void BuildCache()
        {
            if (!UIStateBindingUtility.BuildLookup(states, GetStateId, out lookup, out string error))
                Debug.LogError($"{GetType().Name}: {error}");
        }

        protected override void ApplyInternal(int stateId)
        {
            if (target == null || lookup == null)
                return;

            if (lookup.TryGetValue(stateId, out TEntry entry))
                Write(target, entry);
        }

        protected override bool HasStateInternal(int stateId)
        {
            return lookup != null && lookup.ContainsKey(stateId);
        }

        public override bool Validate(out string error)
        {
            if (target == null)
            {
                error = MissingTargetError;
                return false;
            }

            return UIStateBindingUtility.BuildLookup(states, GetStateId, out _, out error);
        }
    }
}
