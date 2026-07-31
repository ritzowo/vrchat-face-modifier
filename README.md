# VRChat Face Modifier

VRChat Face Modifier is a Unity package for non-destructive neutral face adjustments. It is designed for avatars whose existing expression animations overwrite BlendShape values at runtime.

The package stores the difference between the avatar's original neutral face and a user-authored neutral face. During an NDMF build, it adjusts existing expression curves from their inferred animation-neutral baseline without replacing the avatar's Animator Controller, menus, parameters, or expression logic.

## Current status

This project is under active development. The first implementation provides:

- A `FaceModifier` component that targets a face `SkinnedMeshRenderer`
- Name-based BlendShape adjustment data
- Source and target neutral weights for expression-preserving delta calculations
- Per-BlendShape additive or excluded modes
- A GameObject menu that creates a dedicated authoring container and migrates existing settings
- A custom inspector with temporary Scene View preview and restoration
- NDMF build processing for renderer defaults and matching animation curves
- EditMode tests for the neutral-delta calculation

The build processor works on NDMF's generated avatar clone. It removes the dedicated authoring
container after processing and does not modify the source avatar, AnimationClips, or Animator Controllers.

## Requirements

- Unity 2022.3
- NDMF 1.14.1 or newer

## Installation for development

Add the repository as a local package from Unity Package Manager, or add a local file dependency to the consuming project's `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.ritz101411.vrchat-face-modifier": "file:C:/path/to/vrchat-face-modifier"
  }
}
```

## VCC distribution

This repository contains release and package-listing workflows based on VRChat's official
VPM package template. After the repository is made public and the first release is published,
add the following community repository URL to VCC:

```text
https://ritz101411.github.io/vrchat-face-modifier/index.json
```

NDMF must already be available to VCC. If VCC reports that `nadena.dev.ndmf` cannot be
resolved, add the [Modular Avatar VCC repository](https://modular-avatar.nadena.dev/) first.

Maintainers publish a version by updating `package.json`, merging to `main`, and manually
running the **Build Release** workflow. The release creates VPM ZIP and UnityPackage assets.
The **Build Repo Listing** workflow then deploys the VCC listing to GitHub Pages.

## Basic authoring flow

1. Select the avatar root or one of its children.
2. Choose **GameObject > VRChat Face Modifier > Add Face Modifier**. A dedicated `VRChat Face Modifier` child object is created and selected. Existing root-level settings are moved without losing their values.
3. Assign the face `SkinnedMeshRenderer`.
4. Select **Initialize** to capture the original neutral weights. Use **Capture Current** later to keep Source values and import the renderer's current weights as Targets, or **Refresh List** to update names without losing edits.
5. Adjust target weights in the inspector.
6. Use **Preview** and **Restore** to inspect the neutral face. The preview remains visible while selecting other objects and after saving. Source values are serialized during save, and the preview is restored automatically before entering Play Mode.
7. Build the avatar normally. NDMF applies the configured neutral-face adjustment to the renderer and every matching animation curve. The empty authoring container is removed from the generated avatar.

For animated blend shapes, the build processor infers whether curves use zero or the renderer's Source value as their neutral baseline. This prevents expression animations that write absolute zero values from erasing eye and eyelash edits.

## Converting an existing face edit

If the face renderer was edited before adding this package:

1. Create the dedicated object from **GameObject > VRChat Face Modifier > Add Face Modifier**, then assign the edited face renderer.
2. Select **Convert Existing Renderer Edits...**.
3. Confirm the automatically detected Prefab source renderer, or assign the face renderer from an unmodified avatar.
4. Select **Analyze** and review the Source, Target, and delta values.
5. Select **Convert to FaceModifier**.

The converter stores current renderer weights as Targets, reads Sources by BlendShape name,
and resets the renderer to the Source values. A FaceModifier preview is then applied so the
avatar keeps its edited appearance. Unresolved BlendShapes are kept unchanged with zero delta.

## Design constraints

- Preserve existing Animator Controllers and expression state machines.
- Do not modify source AnimationClips, prefabs, or avatar assets.
- Store BlendShapes by name rather than index.
- Keep FaceEmo integration unsupported and warn about conflicting build processors in a future build stage.
- Keep the data model extensible for expression-specific adjustments.
