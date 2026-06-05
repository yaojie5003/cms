<template>
  <section class="media-panel">
    <header class="workbench-panel-title">  媒体   </header>
    <div class="media-grid">
      <div v-for="item in items" :key="item" class="media-tile">
        <div class="media-thumb"></div>
        <span>{{ item }}</span>
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
const items = ['cover.png', 'diagram.png', 'avatar.jpg', 'asset.svg']
</script>

<style scoped>
.media-panel {
  height: 100%;
  min-height: 0;
  background: var(--vscode-side);
}

.media-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 8px;
  padding: 12px;
}

.media-tile {
  display: flex;
  min-width: 0;
  flex-direction: column;
  gap: 6px;
  border: 1px solid var(--vscode-border);
  background: #1f1f1f;
  padding: 8px;
  color: var(--vscode-text-muted);
  font-size: 11px;
}

.media-tile:hover {
  border-color: var(--vscode-accent);
  color: var(--vscode-text);
}

.media-thumb {
  display: grid;
  aspect-ratio: 1;
  place-items: center;
  background:
    linear-gradient(135deg, #2b5a7a, #1e1e1e 60%),
    #2d2d30;
  color: white;
  font-size: 10px;
  font-weight: 700;
}

.media-tile span {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
</style>
