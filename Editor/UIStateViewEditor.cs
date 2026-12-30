using System;
using System.Linq;
using MUD.Modules.UIStates;
using UnityEditor;
using UnityEngine;

namespace MUD.Modules.UIStates.Editor
{
    /// <summary>
    /// Inspector for <see cref="UIStateView"/>, drawn in the same style as the
    /// MUD.Modules.Features drawer: splitter lines, a header per binding with foldout,
    /// enabled toggle and a pane-options menu, and a searchable add menu.
    /// </summary>
    [CustomEditor(typeof(UIStateView))]
    public class UIStateViewEditor : UnityEditor.Editor
    {
        private const float HeaderHeight = 17f;
        private const float SplitterHeight = 1f;

        private static string s_copiedBindingJson;
        private static Type s_copiedBindingType;

        private SerializedProperty initialState;
        private SerializedProperty allowedStates;
        private SerializedProperty bindings;

        private string[] lastErrors;

        private static Color SplitterColor => EditorGUIUtility.isProSkin
            ? new Color(0.12f, 0.12f, 0.12f, 1.333f)
            : new Color(0.6f, 0.6f, 0.6f, 1.333f);

        private static Color HeaderBgColor => EditorGUIUtility.isProSkin
            ? new Color(0.1f, 0.1f, 0.1f, 0.2f)
            : new Color(1f, 1f, 1f, 0.2f);

        private static Type[] GetBindingTypes()
        {
            // Not cached: with hot reload a newly added binding type must show up without a
            // domain reload, and the reflection walk is cheap for an inspector click.
            return AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(t => t.IsClass && !t.IsAbstract && typeof(UIStateBinding).IsAssignableFrom(t))
                .OrderBy(t => UIStateBindingSearchDropdown.GetDisplayName(t))
                .ToArray();
        }

        private bool TargetStillValid()
        {
            return serializedObject != null && serializedObject.targetObject != null;
        }

        private void OnEnable()
        {
            initialState = serializedObject.FindProperty("initialState");
            allowedStates = serializedObject.FindProperty("allowedStates");
            bindings = serializedObject.FindProperty("bindings");
        }

        public override void OnInspectorGUI()
        {
            UIStateView view = (UIStateView)target;

            serializedObject.Update();

            EditorGUILayout.LabelField("UI State View", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(initialState, new GUIContent("Initial State"));
            EditorGUILayout.PropertyField(
                allowedStates,
                new GUIContent("Allowed States", "Optional. When not empty, required bindings must cover all of these ids."),
                true);

            DrawSplitter();
            DrawBindingsSection();
            DrawSplitter();

            EditorGUILayout.LabelField($"Current State: {view.CurrentState}");

            if (GUILayout.Button("Validate Bindings", EditorStyles.miniButton))
            {
                serializedObject.ApplyModifiedProperties();

                bool valid = view.ValidateBindings();

                lastErrors = valid ? new string[0] : view.CollectValidationErrors().ToArray();

                if (valid)
                    Debug.Log($"UIStateView '{view.name}': bindings are valid.", view);
            }

            if (lastErrors != null && lastErrors.Length > 0)
            {
                EditorGUILayout.HelpBox(
                    "Validation errors:\n" + string.Join("\n", lastErrors),
                    MessageType.Error);
            }
            else if (lastErrors != null)
            {
                EditorGUILayout.HelpBox("Bindings are valid.", MessageType.Info);
            }

            serializedObject.ApplyModifiedProperties();
        }

        // ── Bindings section ─────────────────────────────────────────────

        private void DrawBindingsSection()
        {
            Rect labelRect = EditorGUILayout.GetControlRect(false, EditorGUIUtility.singleLineHeight);
            EditorGUI.LabelField(labelRect, "Bindings", EditorStyles.boldLabel);

            Texture2D menuIcon = EditorGUIUtility.IconContent("pane options").image as Texture2D;
            Rect iconRect = default;

            if (menuIcon != null)
            {
                iconRect = new Rect(labelRect.xMax - menuIcon.width - 2f, labelRect.y + 2f, menuIcon.width, menuIcon.height);
                GUI.DrawTexture(iconRect, menuIcon);
            }

            if (Event.current.type == EventType.MouseDown)
            {
                if (iconRect.Contains(Event.current.mousePosition) ||
                    (Event.current.button == 1 && labelRect.Contains(Event.current.mousePosition)))
                {
                    ShowSectionMenu();
                    Event.current.Use();
                }
            }

            if (bindings.arraySize == 0)
            {
                EditorGUILayout.HelpBox("No bindings added.", MessageType.Info);
            }
            else
            {
                EditorGUI.indentLevel++;

                for (int i = 0; i < bindings.arraySize; i++)
                    DrawBinding(i);

                EditorGUI.indentLevel--;
            }

            Rect addRect = EditorGUILayout.GetControlRect(false, EditorGUIUtility.singleLineHeight);

            if (GUI.Button(addRect, "Add Binding...", EditorStyles.miniButton))
            {
                Type[] types = GetBindingTypes();

                if (types.Length == 0)
                {
                    EditorUtility.DisplayDialog("Add Binding", "No UIStateBinding implementations found.", "OK");
                }
                else
                {
                    var dropdown = new UIStateBindingSearchDropdown(types, OnTypeSelected);
                    dropdown.Show(addRect);
                }
            }
        }

        private void OnTypeSelected(Type type)
        {
            int index = bindings.arraySize;
            bindings.InsertArrayElementAtIndex(index);

            SerializedProperty element = bindings.GetArrayElementAtIndex(index);
            element.managedReferenceValue = Activator.CreateInstance(type);
            element.isExpanded = true;

            serializedObject.ApplyModifiedProperties();
            EditorUtility.SetDirty(serializedObject.targetObject);
        }

        // ── Single binding ───────────────────────────────────────────────

        private void DrawBinding(int index)
        {
            SerializedProperty element = bindings.GetArrayElementAtIndex(index);
            object value = element.managedReferenceValue;
            string title = value is UIStateBinding binding ? binding.DisplayName : "Missing";

            DrawSplitter();

            bool enabled = DrawBindingHeader(index, element, title);

            if (!element.isExpanded)
                return;

            EditorGUI.indentLevel++;

            using (new EditorGUI.DisabledScope(!enabled))
            {
                bool hasProperties = false;

                SerializedProperty prop = element.Copy();
                SerializedProperty end = prop.GetEndProperty();
                prop.NextVisible(true);

                while (!SerializedProperty.EqualContents(prop, end))
                {
                    if (prop.name == "enabled")
                    {
                        prop.NextVisible(false);
                        continue;
                    }

                    hasProperties = true;
                    EditorGUILayout.PropertyField(prop, true);
                    prop.NextVisible(false);
                }

                if (!hasProperties)
                    EditorGUILayout.LabelField("No properties", EditorStyles.centeredGreyMiniLabel);
            }

            EditorGUI.indentLevel--;
        }

        private bool DrawBindingHeader(int index, SerializedProperty element, string title)
        {
            Rect headerRect = EditorGUILayout.GetControlRect(false, HeaderHeight);
            Rect background = new Rect(0f, headerRect.y, EditorGUIUtility.currentViewWidth, HeaderHeight);
            EditorGUI.DrawRect(background, HeaderBgColor);

            SerializedProperty enabledProperty = element.FindPropertyRelative("enabled");
            bool isEnabled = enabledProperty == null || enabledProperty.boolValue;

            Rect foldoutRect = new Rect(headerRect.x, headerRect.y + 1f, 13f, 13f);
            element.isExpanded = GUI.Toggle(foldoutRect, element.isExpanded, GUIContent.none, EditorStyles.foldout);

            Rect toggleRect = new Rect(headerRect.x + 18f, headerRect.y + 2f, 13f, 13f);

            if (enabledProperty != null)
                enabledProperty.boolValue = GUI.Toggle(toggleRect, enabledProperty.boolValue, GUIContent.none, "ShurikenToggle");

            Rect labelRect = new Rect(headerRect.x + 36f, headerRect.y, headerRect.width - 56f, HeaderHeight);

            using (new EditorGUI.DisabledScope(!isEnabled))
                GUI.Label(labelRect, title, EditorStyles.boldLabel);

            Texture2D menuIcon = EditorGUIUtility.IconContent("pane options").image as Texture2D;
            Rect menuRect = default;

            if (menuIcon != null)
            {
                menuRect = new Rect(labelRect.xMax + 4f, headerRect.y + 2f, menuIcon.width, menuIcon.height);
                GUI.DrawTexture(menuRect, menuIcon);
            }

            if (Event.current.type == EventType.MouseDown)
            {
                Vector2 mouse = Event.current.mousePosition;

                if (menuRect.Contains(mouse))
                {
                    ShowBindingMenu(index, element);
                    Event.current.Use();
                }
                else if (labelRect.Contains(mouse))
                {
                    if (Event.current.button == 0)
                        element.isExpanded = !element.isExpanded;
                    else
                        ShowBindingMenu(index, element);

                    Event.current.Use();
                }
            }

            return isEnabled;
        }

        // ── Context menus ────────────────────────────────────────────────

        private void ShowSectionMenu()
        {
            var menu = new GenericMenu();

            menu.AddItem(new GUIContent("Reset"), false, () =>
            {
                if (!TargetStillValid())
                    return;

                if (EditorUtility.DisplayDialog("Reset All Bindings", "Remove all bindings?", "Reset", "Cancel"))
                {
                    bindings.ClearArray();
                    serializedObject.ApplyModifiedProperties();
                    EditorUtility.SetDirty(serializedObject.targetObject);
                }
            });

            menu.AddItem(new GUIContent("Copy Settings"), false, () =>
            {
                if (!TargetStillValid())
                    return;

                var entries = new System.Collections.Generic.List<BindingDataEntry>();

                for (int i = 0; i < bindings.arraySize; i++)
                {
                    object value = bindings.GetArrayElementAtIndex(i).managedReferenceValue;

                    if (value != null)
                    {
                        entries.Add(new BindingDataEntry
                        {
                            TypeName = value.GetType().AssemblyQualifiedName,
                            Json = JsonUtility.ToJson(value)
                        });
                    }
                }

                var list = new BindingDataEntryList { Entries = entries.ToArray() };
                s_copiedBindingList = JsonUtility.ToJson(list);
            });

            if (!string.IsNullOrEmpty(s_copiedBindingList))
            {
                menu.AddItem(new GUIContent("Paste Settings"), false, () =>
                {
                    if (!TargetStillValid())
                        return;

                    var list = JsonUtility.FromJson<BindingDataEntryList>(s_copiedBindingList);

                    if (list?.Entries == null)
                        return;

                    bindings.ClearArray();

                    foreach (BindingDataEntry entry in list.Entries)
                    {
                        Type type = Type.GetType(entry.TypeName);

                        if (type == null)
                            continue;

                        bindings.InsertArrayElementAtIndex(bindings.arraySize);
                        SerializedProperty element = bindings.GetArrayElementAtIndex(bindings.arraySize - 1);
                        element.managedReferenceValue = Activator.CreateInstance(type);
                        JsonUtility.FromJsonOverwrite(entry.Json, element.managedReferenceValue);
                    }

                    serializedObject.ApplyModifiedProperties();
                    EditorUtility.SetDirty(serializedObject.targetObject);
                });
            }
            else
            {
                menu.AddDisabledItem(new GUIContent("Paste Settings"));
            }

            menu.ShowAsContext();
        }

        private static string s_copiedBindingList;

        private void ShowBindingMenu(int index, SerializedProperty element)
        {
            object value = element.managedReferenceValue;
            SerializedProperty enabledProperty = element.FindPropertyRelative("enabled");

            var menu = new GenericMenu();

            menu.AddItem(new GUIContent("Reset"), false, () =>
            {
                if (!TargetStillValid() || value == null)
                    return;

                Type type = value.GetType();
                bool wasEnabled = enabledProperty == null || enabledProperty.boolValue;

                element.managedReferenceValue = Activator.CreateInstance(type);

                if (enabledProperty != null && !wasEnabled)
                    element.FindPropertyRelative("enabled").boolValue = false;

                element.serializedObject.ApplyModifiedProperties();
                EditorUtility.SetDirty(element.serializedObject.targetObject);
            });

            menu.AddSeparator(string.Empty);

            menu.AddItem(new GUIContent("Remove Binding"), false, () =>
            {
                if (!TargetStillValid())
                    return;

                bindings.DeleteArrayElementAtIndex(index);

                if (index < bindings.arraySize &&
                    string.IsNullOrEmpty(bindings.GetArrayElementAtIndex(index).managedReferenceFullTypename))
                {
                    bindings.DeleteArrayElementAtIndex(index);
                }

                serializedObject.ApplyModifiedProperties();
                EditorUtility.SetDirty(serializedObject.targetObject);
            });

            if (index > 0)
            {
                menu.AddItem(new GUIContent("Move Up"), false, () =>
                {
                    if (!TargetStillValid())
                        return;

                    SerializedProperty previous = bindings.GetArrayElementAtIndex(index - 1);
                    object swap = previous.managedReferenceValue;
                    previous.managedReferenceValue = element.managedReferenceValue;
                    element.managedReferenceValue = swap;
                    serializedObject.ApplyModifiedProperties();
                    EditorUtility.SetDirty(serializedObject.targetObject);
                });
            }
            else
            {
                menu.AddDisabledItem(new GUIContent("Move Up"));
            }

            if (index < bindings.arraySize - 1)
            {
                menu.AddItem(new GUIContent("Move Down"), false, () =>
                {
                    if (!TargetStillValid())
                        return;

                    SerializedProperty next = bindings.GetArrayElementAtIndex(index + 1);
                    object swap = next.managedReferenceValue;
                    next.managedReferenceValue = element.managedReferenceValue;
                    element.managedReferenceValue = swap;
                    serializedObject.ApplyModifiedProperties();
                    EditorUtility.SetDirty(serializedObject.targetObject);
                });
            }
            else
            {
                menu.AddDisabledItem(new GUIContent("Move Down"));
            }

            menu.AddSeparator(string.Empty);

            menu.AddItem(new GUIContent("Copy Binding"), false, () =>
            {
                if (!TargetStillValid() || value == null)
                    return;

                s_copiedBindingType = value.GetType();
                s_copiedBindingJson = JsonUtility.ToJson(value);
            });

            if (s_copiedBindingJson != null)
            {
                menu.AddItem(new GUIContent("Paste Binding As New"), false, () =>
                {
                    if (!TargetStillValid())
                        return;

                    bindings.InsertArrayElementAtIndex(index + 1);
                    SerializedProperty newElement = bindings.GetArrayElementAtIndex(index + 1);
                    newElement.managedReferenceValue = Activator.CreateInstance(s_copiedBindingType);
                    JsonUtility.FromJsonOverwrite(s_copiedBindingJson, newElement.managedReferenceValue);
                    serializedObject.ApplyModifiedProperties();
                    EditorUtility.SetDirty(serializedObject.targetObject);
                });
            }
            else
            {
                menu.AddDisabledItem(new GUIContent("Paste Binding As New"));
            }

            bool canPasteValues = s_copiedBindingType != null && value != null && s_copiedBindingType == value.GetType();

            if (canPasteValues)
            {
                menu.AddItem(new GUIContent("Paste Values"), false, () =>
                {
                    if (!TargetStillValid())
                        return;

                    JsonUtility.FromJsonOverwrite(s_copiedBindingJson, value);
                    serializedObject.ApplyModifiedProperties();
                    EditorUtility.SetDirty(serializedObject.targetObject);
                });
            }
            else
            {
                menu.AddDisabledItem(new GUIContent("Paste Values"));
            }

            menu.ShowAsContext();
        }

        // ── Helpers ──────────────────────────────────────────────────────

        private static void DrawSplitter()
        {
            Rect rect = EditorGUILayout.GetControlRect(false, SplitterHeight);
            EditorGUI.DrawRect(new Rect(0f, rect.y, EditorGUIUtility.currentViewWidth, SplitterHeight), SplitterColor);
        }

        [Serializable]
        private class BindingDataEntry
        {
            public string TypeName;
            public string Json;
        }

        [Serializable]
        private class BindingDataEntryList
        {
            public BindingDataEntry[] Entries;
        }
    }
}
