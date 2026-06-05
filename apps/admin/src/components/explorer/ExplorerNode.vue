<template>
  <button class="explorer-node" :class="{ active: workspace.activeTabId === node.id }" @click="open">
    <span class="indent-guide" />
    <span class="file-icon">MD</span>
    <span class="node-title">{{ node.title }}</span>
  </button>
</template>

<script setup lang="ts">
import type { ContentItem } from '@/types/content'
import { useEditorStore } from '@/stores/editor'
import { useWorkspaceStore } from '@/stores/workspace'

const props = defineProps<{
  node: ContentItem
}>()

const editor = useEditorStore()
const workspace = useWorkspaceStore()

function open() {
  workspace.openTab({
    id: props.node.id,
    title: props.node.title,
    type: 'markdown',
    path: `文档/${props.node.title}`,
  })
  void editor.selectContent(props.node.id)
}
</script>

<style scoped>
.explorer-node {
  display: flex;
  width: 100%;
  height: 24px;
  align-items: center;
  gap: 7px;
  padding: 0 8px 0 22px;
  color: var(--vscode-text);
  font-size: 13px;
  text-align: left;
}

.explorer-node:hover {
  background: var(--vscode-hover);
}

.explorer-node.active {
  background: var(--vscode-selection);
  color: white;
}

.indent-guide {
  width: 1px;
  align-self: stretch;
  background: #343434;
}

.file-icon {
  flex: 0 0 auto;
  color: #519aba;
  font-size: 10px;
  font-weight: 700;
}

.node-title {
  min-width: 0;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
</style>
