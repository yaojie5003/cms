<template>
  <section class="explorer-panel">
    <header class="workbench-panel-title">
      <span>资源管理</span>
      <button class="panel-icon-button" title="新建文档" @click="createDocument">+</button>
    </header>

    <div class="explorer-scroll">
      <div class="explorer-section">
        <div class="section-title">
          <span class="section-caret">v</span>
          <span>知识</span>
        </div>
        <ExplorerNode v-for="node in filteredNodes" :key="node.id" :node="node"/>
      </div>

      <TagTree />
    </div>
  </section>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import ExplorerNode from './ExplorerNode.vue'
import TagTree from './TagTree.vue'
import { useEditorStore } from '@/stores/editor'
import { useExplorerStore, useWorkspaceStore } from '@/stores/workspace'

const editor = useEditorStore()
const workspace = useWorkspaceStore()
const explorer = useExplorerStore()

const filteredNodes = computed(() => {
  if (!explorer.activeTag) return editor.contents
  return editor.contents.filter(item => item.tags.includes(explorer.activeTag))
})

function createDocument() {
  const item = editor.createNewContent('note')
  workspace.openTab({
    id: item.id,
    title: item.title,
    type: 'markdown',
    path: `文档/${item.title}`,
  })
}
</script>

<style scoped>
.explorer-panel {
  display: flex;
  height: 100%;
  min-height: 0;
  flex-direction: column;
  background: var(--vscode-side);
}

.panel-icon-button {
  display: grid;
  width: 22px;
  height: 22px;
  place-items: center;
  border-radius: 3px;
  color: var(--vscode-text-muted);
  font-size: 16px;
  line-height: 1;
}

.panel-icon-button:hover {
  background: var(--vscode-hover);
  color: var(--vscode-text);
}

.explorer-scroll {
  min-height: 0;
  flex: 1;
  overflow: auto;
  padding: 4px 0 12px;
}

.explorer-section {
  margin-bottom: 10px;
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
</style>
