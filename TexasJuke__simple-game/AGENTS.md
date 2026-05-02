# Codex Agent Guide

This repository hosts a Godot 4.4.1 project. The following conventions help keep everything organised.

## Folder Conventions
- `addons/` – Godot plugins such as the GUT test runner
- `test/` – Automated tests run with the `test` task
- `docs/` – Project documentation
- `scenes/` – Godot scene files
- `scripts/` – GDScript sources

## Running Tasks
Tasks defined in `.codex.yaml` can be run with:

```
codex <task name>
```

For example, execute all tests with:

```
codex test
```

## Do / Don't
### Do
- Keep all `.uid` and `.import` files committed
- Run `codex test` before submitting changes
- Follow the branching rules in `CONTRIBUTING.md`

### Don't
- Delete Godot metadata files
- Force push to `main`
- Bypass the Codex tasks
