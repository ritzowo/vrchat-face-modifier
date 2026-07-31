# Contributing

## Pull Requests

- Branch from `main`.
- Use branch names such as `feat/description`, `fix/description`, `docs/description`, `refactor/description`, or `chore/description`.
- Write the pull request title in the same concise English format as a commit message.
- Write pull request section headings in English and their descriptions in Japanese.
- Keep each pull request focused on one feature, fix, or documentation change.
- Ensure the package compiles without errors in Unity 2022.3.22f1 before submitting.
- Run all relevant EditMode tests when the project includes tests for the changed behavior.
- Verify build-time changes against a test avatar without modifying its source assets.
- Do not commit generated Unity directories or files such as `Library`, `Temp`, `Logs`, or `Obj`.
- Direct pushes to `main` are blocked; all changes go through pull requests.

## Commit Messages

Use the following format:

```text
prefix(scope): content
```

### Prefix

- `feat` - New feature
- `fix` - Bug fix
- `refactor` - Code restructuring without behavior changes
- `docs` - Documentation
- `chore` - Build configuration, package metadata, and other maintenance

### Scope

Use the area primarily affected by the change:

- `core` - Shared data models and face-adjustment logic
- `editor` - Inspectors, editor windows, previews, and authoring tools
- `build` - NDMF integration, animation processing, and build-time transformations
- `tests` - Test infrastructure and shared fixtures
- `docs` - Documentation-only changes

The scope may be omitted when a change spans multiple areas or does not have a clear primary scope.

Write the content in concise, imperative English and keep each commit focused on one purpose.

### Examples

```text
feat(core): add blend shape adjustment profile
feat(editor): add neutral face preview controls
fix(build): preserve expression curves during avatar processing
refactor(core): separate blend shape bindings from stored values
docs: add CONTRIBUTING.md
```
