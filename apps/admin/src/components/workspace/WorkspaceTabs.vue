<template>
  <div class="tabs-bar">
    <button v-for="tab in workspace.openTabs" :key="tab.id" class="tab-item" :class="{ active: tab.id === workspace.activeTabId }" @click="select(tab.id)">
      <span class="tab-file-icon">MD</span>
      <span class="tab-title">{{ tab.title }}</span>
      <span class="tab-close" title="关闭" @click.stop="workspace.closeTab(tab.id)">
        x
      </span>
    </button>
  </div>
</template>

<script setup lang="ts">
import { useEditorStore } from '@/stores/editor'
import { useWorkspaceStore } from '@/stores/workspace'

const workspace = useWorkspaceStore()
const editor = useEditorStore()

function select(id: string) {
  workspace.setActiveTab(id)
  void editor.selectContent(id)
}
</script>

<style scoped>
.tabs-bar {
  display: flex;
  height: 35px;
  min-height: 35px;
  align-items: center;
  overflow: hidden;
  border-bottom: 1px solid var(--vscode-border);
  background: var(--vscode-side-alt);
  font-size: 13px;
}

.tab-item {
  position: relative;
  display: flex;
  height: 100%;
  min-width: 120px;
  max-width: 220px;
  align-items: center;
  gap: 7px;
  border-right: 1px solid var(--vscode-border);
  background: var(--vscode-tab);
  padding: 0 9px;
  color: var(--vscode-text-muted);
}

.tab-item:hover {
  background: #323233;
  color: var(--vscode-text);
}

.tab-item.active {
  background: var(--vscode-tab-active);
  color: var(--vscode-text);
}

.tab-item.active::before {
  position: absolute;
  left: 0;
  right: 0;
  top: 0;
  height: 1px;
  background: var(--vscode-accent);
  content: "";
}

.tab-file-icon {
  flex: 0 0 auto;
  color: #519aba;
  font-size: 10px;
  font-weight: 700;
}

.tab-title {
  min-width: 0;
  flex: 1;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.tab-close {
  display: grid;
  width: 18px;
  height: 18px;
  flex: 0 0 auto;
  place-items: center;
  border-radius: 3px;
  color: var(--vscode-text-muted);
  font-size: 13px;
  opacity: 0;
}

.tab-item:hover .tab-close,
.tab-item.active .tab-close {
  opacity: 1;
}

.tab-close:hover {
  background: #3e3e42;
  color: white;
}
</style>
