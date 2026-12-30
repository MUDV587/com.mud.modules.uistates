using System;
using System.Collections.Generic;

namespace MUD.Modules.UIStates
{
    /// <summary>Shared helpers for the concrete bindings.</summary>
    public static class UIStateBindingUtility
    {
        /// <summary>
        /// Builds a state id to entry lookup, rejecting null entries and duplicate state ids.
        /// </summary>
        public static bool BuildLookup<T>(
            List<T> states,
            Func<T, int> getStateId,
            out Dictionary<int, T> lookup,
            out string error)
            where T : class
        {
            lookup = new Dictionary<int, T>();
            error = null;

            if (states == null)
            {
                error = "State list is null.";
                return false;
            }

            for (int i = 0; i < states.Count; i++)
            {
                T state = states[i];

                if (state == null)
                {
                    error = $"State entry at index {i} is null.";
                    return false;
                }

                int stateId = getStateId(state);

                if (lookup.ContainsKey(stateId))
                {
                    error = $"Duplicate stateId: {stateId}.";
                    return false;
                }

                lookup.Add(stateId, state);
            }

            return true;
        }
    }
}
