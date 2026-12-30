# Changelog

All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.2.1] - 2026-12-30

### Changed

- The optional Procedural UI Image assembly now uses the `PROCEDURAL_UI_IMAGE_ENABLED` define
  (was `MUD_UISTATES_PROCEDURAL_UI_IMAGE`).

## [0.2.0] - 2026-12-30

### Added

- `UIImageAlphaBinding` (`Image.color.a`) and `UITMPAlphaBinding` (`TMP_Text.color.a`):
  alpha-only bindings that keep the configured RGB.
- `UIProceduralImageColorBinding` (`ProceduralImage.color`) and
  `UIProceduralImageAlphaBinding` (`ProceduralImage.color.a`) for the optional
  `com.joshh.proceduraluiimage` package. They live in their own assembly
  `MUD.Modules.UIStates.ProceduralUIImage`, compiled only when that package is installed.
- EditMode tests for the two new alpha bindings.

## [0.1.0] - 2026-12-30

### Added

- `UIStateView`: current state id, `[SerializeReference]` binding list, `Initialize` / `SetState`
  / `TrySetState` / `Refresh` / `ValidateBindings`.
- `UIStateBinding.DisplayName` (defaults to `TargetProperty`, e.g. `Image.color`) used by the inspector
  header and the "Add Binding" menu.
- `UIStateView.AllowedStates` (`SetAllowedStates`): coverage validation of a fixed state id set.
- `UIStateView.CollectValidationErrors()` returning the validation messages as a list.
- `UIStateView.Reinitialize()` to rebuild validation/caches after changing bindings at runtime;
  `Initialize()` now runs again when the previous validation failed.
- `UIStateBinding.Required` is settable, matching `Enabled`.
- `UIStateView.StateChanged` event raised after a state was applied successfully.
- Duplicate target property detection through `UIStateBinding.TargetObject` /
  `UIStateBinding.TargetProperty`.
- `UIStateBinding.Enabled` (`enabled` in the inspector): a disabled binding is skipped by the
  required-state pre-check, by apply and by validation.
- `UIStateBinding` base class with cached state lookup, required-state pre-check and validation.
- `UIStateBinding<TTarget, TEntry>` base class: the 17 bindings now only declare their entry
  type, property name and write call; per-binding field attributes (`[Range]`, `[TextArea]`,
  `[Min]`) are kept.
- `UIStateBindingUtility.BuildLookup` for state list to dictionary conversion.
- Bindings: `UIImageColorBinding`, `UIImageSpriteBinding`, `UITMPColorBinding`,
  `UITMPTextBinding`, `UITMPFontSizeBinding`, `UITMPFontBinding`, `UITMPFontStyleBinding`,
  `UIRectTransformSizeDeltaBinding`, `UIRectTransformAnchoredPositionBinding`,
  `UICanvasGroupAlphaBinding`, `UICanvasGroupInteractableBinding`,
  `UICanvasGroupBlocksRaycastsBinding`, `UIGameObjectActiveBinding`,
  `UISelectableInteractableBinding`.
- Generic Graphic bindings: `UIGraphicColorBinding` (`Graphic.color`),
  `UIGraphicAlphaBinding` (alpha of `Graphic.color`, RGB untouched) and
  `UIGraphicCanvasRendererAlphaBinding` (`Graphic.canvasRenderer` alpha, the mechanism
  Unity's `Toggle` uses for its checkmark).
- `UIEventTriggerAdapter`: forwards pointer and selection events (Normal / Highlighted /
  Pressed / Selected / Disabled) to a `UIStateView` without subclassing `Button`/`Toggle`;
  includes the `UIStateSelection` enum. Left button only, pressed survives pointer exit until
  up, unchanged states are skipped, applies through `TrySetState`, resets on disable.
- `UIToggleStateAdapter` mapping `Toggle.isOn` onto two states.
- Editor assembly with `UIStateViewEditor`, drawn in the MUD.Modules.Features style:
  splitter lines, per-binding header (foldout, enable toggle, pane-options menu), context menu
  with reset / remove / move up / move down / copy / paste, searchable `Add Binding...`
  dropdown grouped by target component, `Allowed States` field and a validation button with an
  inline error box.
- EditMode tests for apply, required/optional skip, validation errors, coverage and duplicate
  target checks, sprite, TMP, RectTransform, CanvasGroup and selectable bindings, initial state.
- `UIStatesDemo` sample: `Scenes/UIStatesDemo.unity`, `Prefabs/ToggleItem.prefab` and
  `Scripts/UIStatesDemoController.cs` - three views with 17 bindings in total: a 13-binding
  row over three states, an Apply button view, a `UIToggleStateAdapter` toggle, a state label
  driven by `StateChanged` and a `HoverItem` demonstrating `UIEventTriggerAdapter`.
- Documentation set: README / README.zh-CN, mkdocs pages (index, installation,
  quick-start, behavior, api, samples) in English and Chinese, with an API reference and a
  custom-binding example.
- Package skeleton: packaging metadata, docs (en + zh), CI workflows.
