using System;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace MUD.Modules.UIStates.Editor
{
    /// <summary>
    /// Searchable add menu for bindings, following MUD.Modules.Features'
    /// FeatureSearchDropdown. Entries are grouped by the target component and named by the
    /// property, e.g. group "Image" with items "color" and "sprite".
    /// </summary>
    public class UIStateBindingSearchDropdown : AdvancedDropdown
    {
        private readonly Type[] bindingTypes;
        private readonly Action<Type> onSelected;

        public UIStateBindingSearchDropdown(Type[] bindingTypes, Action<Type> onSelected)
            : base(new AdvancedDropdownState())
        {
            this.bindingTypes = bindingTypes;
            this.onSelected = onSelected;
            minimumSize = new Vector2(220f, 280f);
        }

        protected override AdvancedDropdownItem BuildRoot()
        {
            var root = new AdvancedDropdownItem("Bindings");

            foreach (Type type in bindingTypes)
            {
                string displayName = GetDisplayName(type);
                int dot = displayName.IndexOf('.');

                string groupName = dot > 0 ? displayName.Substring(0, dot) : "Other";
                string itemName = dot > 0 ? displayName.Substring(dot + 1) : displayName;

                AdvancedDropdownItem group = FindGroup(root, groupName);
                group.AddChild(new BindingDropdownItem(itemName, type));
            }

            return root;
        }

        protected override void ItemSelected(AdvancedDropdownItem item)
        {
            if (item is BindingDropdownItem typed)
                onSelected(typed.BindingType);
        }

        /// <summary>Display name of a binding type, e.g. <c>Image.color</c>.</summary>
        public static string GetDisplayName(Type type)
        {
            var instance = (UIStateBinding)Activator.CreateInstance(type);
            return instance.DisplayName;
        }

        private static AdvancedDropdownItem FindGroup(AdvancedDropdownItem root, string name)
        {
            foreach (AdvancedDropdownItem child in root.children)
            {
                if (child.name == name)
                    return child;
            }

            var group = new AdvancedDropdownItem(name);
            root.AddChild(group);
            return group;
        }

        private class BindingDropdownItem : AdvancedDropdownItem
        {
            public Type BindingType { get; }

            public BindingDropdownItem(string name, Type type) : base(name)
            {
                BindingType = type;
            }
        }
    }
}
