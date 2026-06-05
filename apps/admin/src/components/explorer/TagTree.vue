<template>
  <section class="tag-section">
    <div class="section-title">
      <span class="section-caret">v</span>
      <span>标签</span>
    </div>
    <button class="tag-node" :class="{ active: !explorer.activeTag }" @click="explorer.setTag('')">
      <span class="tag-icon">#</span>
      <span>全部</span>
    </button>
    <button v-for="tag in tags" :key="tag" class="tag-node" :class="{ active: explorer.activeTag === tag }" @click="explorer.setTag(tag)">
      <span class="tag-icon">#</span>
      <span>{{ tag }}</span>
    </button>
  </section>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useEditorStore } from '@/stores/editor'
import { useExplorerStore } from '@/stores/workspace'

const editor = useEditorStore()
const explorer = useExplorerStore()

const tags = computed(() => Array.from(new Set(editor.contents.flatMap(item => item.tags))))
</script>

<style scoped>
.tag-section {
  border-top: 1px solid var(--vscode-border-soft);
  padding-top: 4px;
}

.section-title {
  display: flex;
  height: 24px;
  align-items: center;
  gap: 6px;
  padding: 0 12px;
  color: var(--vscode-text);
  font-size: 11px;
  font-weight: 700;
  text-transform: uppercase;
}

.section-caret {
  color: var(--vscode-text-muted);
  font-size: 11px;
}

.tag-node {
  display: flex;
  width: 100%;
  height: 24px;
  align-items: center;
  gap: 8px;
  padding: 0 10px 0 24px;
  color: var(--vscode-text-muted);
  font-size: 13px;
  text-align: left;
}

.tag-node:hover {
  background: var(--vscode-hover);
  color: var(--vscode-text);
}

.tag-node.active {
  background: #37373d;
  color: white;
}

.tag-icon {
  color: #c586c0;
  font-size: 12px;
}
</style>
