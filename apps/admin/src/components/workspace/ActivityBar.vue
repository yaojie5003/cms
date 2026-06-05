<template>
  <nav class="activity-bar" aria-label="主导�?">
    <button
      v-for="item in tools"
      :key="item.id"
      :title="item.label"
      class="activity-button"
      :class="{ active: workspace.activeTool === item.id }"
      @click="workspace.setTool(item.id)"
    >
      <span class="activity-icon">{{ item.icon }}</span>
    </button>
  </nav>
</template>

<script setup lang="ts">
import { useWorkspaceStore, type WorkspaceTool } from '@/stores/workspace'

const workspace = useWorkspaceStore()

const tools: Array<{ id: WorkspaceTool; label: string; icon: string }> = [
  { id: 'explorer', label: '资源管理', icon: '�?' },
  { id: 'search', label: '搜索', icon: '�? '},
  { id: 'publish', label: '发布', icon: '�? '},
  { id: 'media', label: '媒体', icon: '�?' },
  { id: 'graph', label: '知识图谱', icon: '�?' },
]
</script>

<style scoped>
.activity-bar {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 2px;
  border-right: 1px solid var(--vscode-border);
  background: var(--vscode-activity);
  padding: 8px 0;
}

.activity-button {
  position: relative;
  display: grid;
  width: 48px;
  height: 48px;
  place-items: center;
  color: var(--vscode-text-muted);
  transition:
    color 120ms ease,
    background 120ms ease;
}

.activity-button:hover {
  color: var(--vscode-text);
}

.activity-button.active {
  color: white;
}

.activity-button.active::before {
  position: absolute;
  left: 0;
  top: 7px;
  bottom: 7px;
  width: 2px;
  background: white;
  content: "";
}

.activity-icon {
  display: grid;
  width: 28px;
  height: 28px;
  place-items: center;
  border: 1px solid currentColor;
  border-radius: 3px;
  font-size: 10px;
  font-weight: 700;
  line-height: 1;
}
</style>
