using System;
using System.Collections.Generic;
using UnityEngine;

namespace MUD.Modules.UIStates
{
    /// <summary>
    /// Holds the current state id and a list of bindings that map that id to UI component
    /// properties. Applying a state never searches the hierarchy and never creates objects.
    /// </summary>
    [DisallowMultipleComponent]
    public class UIStateView : MonoBehaviour
    {
        [Header("State Configuration")]
        [SerializeField]
        private int initialState;

        [Tooltip("Optional list of state ids this view supports. When not empty, validation checks that every required binding covers all of them.")]
        [SerializeField]
        private List<int> allowedStates = new List<int>();

        [Header("Bindings")]
        [SerializeReference]
        private List<UIStateBinding> bindings = new List<UIStateBinding>();

        private bool initialized;
        private bool configurationValid;

        /// <summary>
        /// Raised after a state was applied successfully (including the initial apply), with the
        /// view and the applied state id.
        /// </summary>
        public event Action<UIStateView, int> StateChanged;

        /// <summary>State id that was applied last, or <see cref="InitialState"/> before any apply.</summary>
        public int CurrentState { get; private set; }

        /// <summary>Read-only view of the configured bindings.</summary>
        public IReadOnlyList<UIStateBinding> Bindings => bindings;

        /// <summary>State applied by <see cref="Initialize"/>.</summary>
        public int InitialState => initialState;

        /// <summary>Optional set of state ids this view supports; empty means "not checked".</summary>
        public IReadOnlyList<int> AllowedStates => allowedStates;

        /// <summary>True once a successful apply has happened (used by the inspector).</summary>
        public bool IsConfigured => configurationValid;

        private void Awake()
        {
            Initialize();
        }

        /// <summary>
        /// Validates the bindings, builds their caches and applies the initial state. When the
        /// previous validation failed it runs again, so fixing the configuration and calling
        /// this method (or <see cref="Reinitialize"/>) recovers the view.
        /// </summary>
        public void Initialize()
        {
            if (initialized && configurationValid)
                return;

            initialized = true;

            configurationValid = ValidateBindings();

            for (int i = 0; i < bindings.Count; i++)
            {
                UIStateBinding binding = bindings[i];

                if (binding != null)
                    binding.Initialize();
            }

            if (!configurationValid)
                return;

            if (!TrySetStateInternal(initialState))
            {
                Debug.LogWarning(
                    $"UIStateView '{name}': Initial state {initialState} is incomplete.",
                    this);
            }
        }

        /// <summary>Applies a state id, logging a warning when it cannot be applied.</summary>
        public void SetState(int stateId)
        {
            if (!initialized)
                Initialize();

            if (!TrySetStateInternal(stateId))
            {
                Debug.LogWarning(
                    $"UIStateView '{name}': State {stateId} is incomplete or configuration is invalid.",
                    this);
            }
        }

        /// <summary>Applies a state id; false when it was not applied and nothing changed.</summary>
        public bool TrySetState(int stateId)
        {
            if (!initialized)
                Initialize();

            return TrySetStateInternal(stateId);
        }

        /// <summary>Re-applies <see cref="CurrentState"/>.</summary>
        public void Refresh()
        {
            if (!initialized)
                Initialize();

            TrySetStateInternal(CurrentState);
        }

        /// <summary>Checks every binding's target reference, state list and target uniqueness.</summary>
        public bool ValidateBindings()
        {
            List<string> errors = CollectValidationErrors();

            for (int i = 0; i < errors.Count; i++)
                Debug.LogError($"UIStateView '{name}': {errors[i]}", this);

            return errors.Count == 0 && bindings != null;
        }

        /// <summary>
        /// Returns every configuration problem as a readable message:
        /// null entries, binding errors (missing target, duplicate state id), two bindings writing
        /// the same property of the same target, and required bindings that miss an allowed state.
        /// </summary>
        public List<string> CollectValidationErrors()
        {
            List<string> errors = new List<string>();

            if (bindings == null)
            {
                errors.Add("Binding list is null.");
                return errors;
            }

            Dictionary<string, int> targetOwners = new Dictionary<string, int>();

            for (int i = 0; i < bindings.Count; i++)
            {
                UIStateBinding binding = bindings[i];

                if (binding == null)
                {
                    errors.Add($"Binding index {i} is null.");
                    continue;
                }

                if (!binding.Enabled)
                    continue;

                string typeName = binding.GetType().Name;

                if (!binding.Validate(out string error))
                    errors.Add($"Binding [{i}] ({typeName}) failed: {error}");

                if (binding.TargetObject != null)
                {
                    string key = binding.TargetObject.GetInstanceID() + "|" + binding.TargetProperty;

                    if (targetOwners.TryGetValue(key, out int owner))
                    {
                        errors.Add(
                            $"Binding [{i}] ({typeName}) writes {binding.TargetProperty} of " +
                            $"'{binding.TargetObject.name}', which binding [{owner}] already writes.");
                    }
                    else
                    {
                        targetOwners.Add(key, i);
                    }
                }

                if (allowedStates != null && allowedStates.Count > 0 && binding.Required)
                {
                    List<int> missing = null;

                    for (int s = 0; s < allowedStates.Count; s++)
                    {
                        int stateId = allowedStates[s];

                        if (binding.HasState(stateId))
                            continue;

                        if (missing == null)
                            missing = new List<int>();

                        missing.Add(stateId);
                    }

                    if (missing != null)
                    {
                        errors.Add(
                            $"Binding [{i}] ({typeName}) is missing required states: " +
                            string.Join(", ", missing));
                    }
                }
            }

            if (allowedStates != null && allowedStates.Count > 0 && !allowedStates.Contains(initialState))
                errors.Add($"Initial state {initialState} is not in the allowed state list.");

            return errors;
        }

        /// <summary>Replaces the allowed state list used by coverage validation.</summary>
        public void SetAllowedStates(IEnumerable<int> stateIds)
        {
            allowedStates.Clear();

            if (stateIds == null)
                return;

            foreach (int stateId in stateIds)
            {
                if (!allowedStates.Contains(stateId))
                    allowedStates.Add(stateId);
            }
        }

        /// <summary>Replaces the binding list; caches and validation are rebuilt on the next apply.</summary>
        public void SetBindings(IEnumerable<UIStateBinding> newBindings)
        {
            bindings.Clear();

            if (newBindings != null)
            {
                foreach (UIStateBinding binding in newBindings)
                {
                    if (binding != null)
                        bindings.Add(binding);
                }
            }

            ResetInitialization();
        }

        /// <summary>
        /// Forgets the cached validation and binding caches, then initializes again and
        /// re-applies the initial state. Use after changing bindings at runtime, for example
        /// toggling <see cref="UIStateBinding.Enabled"/>.
        /// </summary>
        public void Reinitialize()
        {
            ResetInitialization();
            Initialize();
        }

        private void ResetInitialization()
        {
            initialized = false;
            configurationValid = false;
        }

        private bool TrySetStateInternal(int stateId)
        {
            if (!configurationValid)
                return false;

            // Phase 1: every required binding must know the state before anything is written.
            for (int i = 0; i < bindings.Count; i++)
            {
                UIStateBinding binding = bindings[i];

                if (binding == null || !binding.Required || !binding.Enabled)
                    continue;

                if (!binding.HasState(stateId))
                    return false;
            }

            // Phase 2: apply every binding that has the state.
            for (int i = 0; i < bindings.Count; i++)
            {
                UIStateBinding binding = bindings[i];

                if (binding == null || !binding.Enabled)
                    continue;

                if (binding.HasState(stateId))
                    binding.Apply(stateId);
            }

            CurrentState = stateId;
            StateChanged?.Invoke(this, stateId);
            return true;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (bindings == null)
                return;

            for (int i = 0; i < bindings.Count; i++)
            {
                if (bindings[i] == null)
                {
                    Debug.LogWarning(
                        $"UIStateView '{name}': Binding at index {i} is null.",
                        this);
                }
            }
        }
#endif
    }
}
