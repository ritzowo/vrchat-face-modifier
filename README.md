# VRChat Face Modifier

VRChat Face Modifier is a Unity package for non-destructive neutral face adjustments. It is designed for avatars whose existing expression animations overwrite BlendShape values at runtime.

The package stores the difference between the avatar's original neutral face and a user-authored neutral face. A later build-processing stage can apply that difference to existing expression curves without replacing the avatar's Animator Controller, menus, parameters, or expression logic.

## Current status

This project is under active development. The first implementation provides:

- A `FaceModifier` component that targets a face `SkinnedMeshRenderer`
- Name-based BlendShape adjustment data
- Source and target neutral weights for expression-preserving delta calculations
- Per-BlendShape additive or excluded modes
- A custom inspector with temporary Scene View preview and restoration
- EditMode tests for the neutral-delta calculation

The package does not yet modify VRChat builds. NDMF-based build processing and AnimationClip transformation will be implemented in a separate change.

## Installation for development

Add the repository as a local package from Unity Package Manager, or add a local file dependency to the consuming project's `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.ritz101411.vrchat-face-modifier": "file:C:/path/to/vrchat-face-modifier"
  }
}
```

## Basic authoring flow

1. Add `FaceModifier` to the avatar root.
2. Assign the face `SkinnedMeshRenderer`.
3. Select **Initialize / Refresh** to capture the original neutral weights.
4. Adjust target weights in the inspector.
5. Use **Preview** and **Restore** to inspect the neutral face without permanently editing the renderer.

## Design constraints

- Preserve existing Animator Controllers and expression state machines.
- Do not modify source AnimationClips, prefabs, or avatar assets.
- Store BlendShapes by name rather than index.
- Keep FaceEmo integration unsupported and warn about conflicting build processors in a future build stage.
- Keep the data model extensible for expression-specific adjustments.
