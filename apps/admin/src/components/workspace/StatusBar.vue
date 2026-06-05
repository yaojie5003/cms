<template>
  <footer class="status-bar">
    <div class="status-group">
      <span>主分</span>
      <span>{{ workspace.activeTab?.title ?? '未选择文档' }}</span>
    </div>

    <div class="status-group">
      <span>UTF-8</span>
      <span>Markdown</span>
      <span class="save-state" :class="{ dirty: !editor.saved && !editor.saving }">
        {{ editor.saving ? '保存' : editor.saved ? '已保存' : '未保存' }}
      </span>
    </div>
  </footer>
</template>

<script setup lang="ts">
import { useEditorStore } from '@/stores/editor'
import { useWorkspaceStore } from '@/stores/workspace'

const workspace = useWorkspaceStore()
const editor = useEditorStore()
</script>

<style scoped>
.status-bar {
  display: flex;
  height: 22px;
  align-items: center;
  justify-content: space-between;
  background: var(--vscode-status);
  padding: 0 10px;
  color: white;
  font-size: 12px;
}

.status-group {
  display: flex;
  min-width: 0;
  align-items: center;
  gap: 14px;
}

.status-group span {
  min-width: 0;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.save-state {
  color: #dff6dd;
}

.save-state.dirty {
  color: #fff4ce;
}
</style>
