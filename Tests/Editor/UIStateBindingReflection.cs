using System;
using System.Collections.Generic;
using System.Reflection;

namespace MUD.Modules.UIStates.Tests
{
    /// <summary>
    /// Bindings keep their target and state list in private [SerializeField] fields, which are
    /// normally filled by the inspector. Tests fill them directly so no prefab is needed.
    /// </summary>
    internal static class BindingSetup
    {
        public static void SetField(object target, string name, object value)
        {
            Type type = target.GetType();

            while (type != null)
            {
                FieldInfo field = type.GetField(
                    name,
                    BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

                if (field != null)
                {
                    field.SetValue(target, value);
                    return;
                }

                type = type.BaseType;
            }

            throw new MissingFieldException(target.GetType().Name, name);
        }

        public static T WithStates<T, TState>(T binding, object target, params (int stateId, object value)[] states)
            where T : UIStateBinding
        {
            SetField(binding, "target", target);

            List<TState> list = new List<TState>();

            foreach ((int stateId, object value) in states)
            {
                TState entry = Activator.CreateInstance<TState>();
                SetField(entry, "stateId", stateId);
                SetField(entry, "value", value);
                list.Add(entry);
            }

            SetField(binding, "states", list);
            return binding;
        }

        public static void SetRequired(UIStateBinding binding, bool required)
        {
            binding.Required = required;
        }

        /// <summary>Invokes a non-public method, e.g. OnEnable or DoStateTransition, in EditMode tests.</summary>
        public static void InvokePrivate(object target, string method, params object[] args)
        {
            MethodInfo info = target.GetType().GetMethod(
                method,
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

            if (info == null)
                throw new MissingMethodException(target.GetType().Name, method);

            info.Invoke(target, args);
        }
    }
}
