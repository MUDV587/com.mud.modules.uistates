# Behavior

## Lifecycle

1. `Awake()` calls `Initialize()`.
2. `Initialize()` validates the bindings, builds each binding's state lookup and applies
   `InitialState`.
3. `SetState(id)` / `TrySetState(id)` apply a state.
4. `Refresh()` re-applies `CurrentState`.

## Applying a state

Two phases, so a failed apply never leaves the UI half updated:

1. **pre-check** - every binding with `required = true` must contain the state id; otherwise the
   call returns `false` and nothing is written.
2. **apply** - every binding that contains the state id writes its value.

Bindings with `required = false` and no entry for the state are skipped, leaving their target
untouched.

## Disabled bindings

Each binding has an `Enabled` flag (`enabled` in the inspector header). When it is false the
binding is ignored everywhere:

- the required-state pre-check skips it
- applying a state does not write its target
- `ValidateBindings()` / `CollectValidationErrors()` skip it

Use it to keep a binding configured while temporarily taking it out of the view.

## Validation

`ValidateBindings()` logs every problem and returns false when there is at least one.
`CollectValidationErrors()` returns the same messages as a list.

Checks:

- no null binding entries
- the target reference of every binding is assigned
- no duplicate `stateId` inside a binding's state list
- no two bindings writing the same property of the same target
  (`TargetObject` + `TargetProperty`, e.g. `Image` + `Image.color`)
- when `Allowed States` is not empty: every binding with `required = true` has a value for
  each allowed id, and `Initial State` is one of the allowed ids

Errors are logged with the binding index. Without `Allowed States`, whether a *specific* state
id is complete is only checked when that state is applied.

## Caveats

- `UIGameObjectActiveBinding` must not target the `UIStateView` itself or one of its parents.
- Binding configuration is treated as read-only at runtime; after changing values call
  `Reinitialize()` (or `SetBindings`), which rebuilds the caches and validation.
- If validation failed in `Initialize()`, `TrySetState` keeps returning `false` until the
  configuration is fixed and `Reinitialize()` / `Initialize()` runs again.
- Two bindings writing the same property of the same target is reported by validation;
  at runtime the later binding wins.

## Events

`StateChanged` is raised after a state was applied successfully - including the initial apply
done by `Initialize()` - with `(UIStateView view, int stateId)`. A state that fails the
pre-check raises nothing. The event fires after every binding has been applied, so handlers
read the new component values.
