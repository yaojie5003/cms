# Developer OS Admin

Vue 3 + Vite admin workspace for editing, previewing, publishing, and organizing knowledge-base content.

## Current MVP

- VS Code style workspace shell
- Activity bar for Explorer, Search, Publish, Media, and Graph modules
- Explorer tree backed by Pinia mock content
- Markdown editor pane
- Markdown preview pane
- Publish metadata panel
- Status bar with save state

## Project Setup

```sh
pnpm install
pnpm dev
```

## Verification

```sh
pnpm build
```

The current frontend is intentionally self-contained and uses local mock content, so it can run without a backend service.
