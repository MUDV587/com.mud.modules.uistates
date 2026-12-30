using System;
using UnityEngine;

namespace MUD.Modules.UIStates
{
    /// <summary>
    /// Base class of one declarative mapping: a target component property and the value it takes
    /// for each state id. Concrete bindings write exactly one property.
    /// </summary>
    [Serializable]
    public abstract class UIStateBinding
    {
        [SerializeField]
        private bool enabled = true;

        [SerializeField]
        private bool required = true;

        [NonSerialized]
        private bool initialized;

        /// <summary>
        /// When false the binding is ignored: applying a state neither pre-checks nor writes
        /// it, and validation skips it.
        /// </summary>
        public bool Enabled
        {
            get => enabled;
            set => enabled = value;
        }

        /// <summary>
        /// When true the binding must contain every requested state id; when false a missing
        /// state id simply leaves this binding untouched.
        /// </summary>
        public bool Required
        {
            get => required;
            set => required = value;
        }

        /// <summary>Builds the state lookup cache. Safe to call more than once.</summary>
        public void Initialize()
        {
            BuildCache();
            initialized = true;
        }

        /// <summary>Applies the value configured for <paramref name="stateId"/>.</summary>
        public void Apply(int stateId)
        {
            if (!initialized)
                Initialize();

            ApplyInternal(stateId);
        }

        /// <summary>True when this binding has a value configured for <paramref name="stateId"/>.</summary>
        public bool HasState(int stateId)
        {
            if (!initialized)
                Initialize();

            return HasStateInternal(stateId);
        }

        /// <summary>Checks the target reference and the state list; returns false with a reason.</summary>
        public abstract bool Validate(out string error);

        /// <summary>
        /// Object whose property this binding writes. Used to detect two bindings writing the
        /// same property of the same target. Null before the target is assigned.
        /// </summary>
        public abstract UnityEngine.Object TargetObject { get; }

        /// <summary>Name of the property written, for example <c>Image.color</c>.</summary>
        public abstract string TargetProperty { get; }

        /// <summary>
        /// Name shown in the inspector and the "Add Binding" menu, for example <c>Image.color</c>.
        /// Defaults to <see cref="TargetProperty"/>.
        /// </summary>
        public virtual string DisplayName => TargetProperty;

        protected abstract void BuildCache();

        protected abstract void ApplyInternal(int stateId);

        protected abstract bool HasStateInternal(int stateId);
    }
}
