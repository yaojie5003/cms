<template>
  <aside class="publish-panel">
    <header class="workbench-panel-title">
      <span>发布</span>
      <span class="panel-menu">...</span>
    </header>

    <div class="publish-scroll">
      <label class="field-group">
        <span class="field-label">状态</span>
        <select class="field" :value="content?.status ?? 'draft'">
          <option value="draft">草稿</option>
          <option value="published">已发布</option>
        </select>
      </label>

      <label class="field-group">
        <span class="field-label">URL 别名</span>
        <input class="field" :value="content?.slug ?? ''" />
      </label>

      <label class="field-group">
        <span class="field-label">SEO 标题</span>
        <input class="field" :value="content?.title ?? ''" />
      </label>

      <label class="field-group">
        <span class="field-label">描述</span>
        <textarea class="field description-field" :value="content?.description ?? ''" />
      </label>

      <button class="vscode-command-button publish-button">
        更新发布信息
      </button>
    </div>
  </aside>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useEditorStore } from '@/stores/editor'
import { useWorkspaceStore } from '@/stores/workspace'

const editor = useEditorStore()
const workspace = useWorkspaceStore()

const content = computed(() =>
  workspace.activeTab ? editor.getItem(workspace.activeTab.id) : null
)
</script>

<style scoped>
.publish-panel {
  display: flex;
  height: 100%;
  min-height: 0;
  flex-direction: column;
  background: var(--vscode-side);
}

.panel-menu {
  color: var(--vscode-text-muted);
  font-weight: 700;
}

.publish-scroll {
  min-height: 0;
  flex: 1;
  overflow: auto;
  padding: 14px 12px 18px;
}

.field-group {
  display: block;
  margin-bottom: 14px;
}

.field-label {
  display: block;
  margin-bottom: 5px;
  color: var(--vscode-text-muted);
  font-size: 12px;
}

.field {
  width: 100%;
  min-height: 28px;
  border: 1px solid transparent;
  border-radius: 2px;
  background: var(--vscode-input);
  padding: 5px 8px;
  color: var(--vscode-text);
  outline: none;
  font-size: 13px;
}

.field:focus {
  border-color: var(--vscode-accent);
}

.description-field {
  min-height: 84px;
  resize: vertical;
}

.publish-button {
  height: 30px;
  width: 100%;
  margin-top: 4px;
  font-size: 13px;
}
</style>
