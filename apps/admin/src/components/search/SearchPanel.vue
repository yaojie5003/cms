<template>
  <section class="search-panel">
    <header class="workbench-panel-title">
      搜索
    </header>

    <div class="search-box">
      <input v-model="keyword" class="vscode-input search-input" placeholder="搜索文档"/>
    </div>

    <div class="result-list">
      <button v-for="item in filtered" :key="item.id" class="search-result" @click="open(item.id)">
        <span class="result-title">{{ item.title }}</span>
        <span class="result-path">文档/{{ item.slug }}</span>
      </button>
    </div>
  </section>
</template>

<script setup lang="ts">
import { computed, ref } from 'vue'
import { useEditorStore } from '@/stores/editor'
import { useWorkspaceStore } from '@/stores/workspace'

const keyword = ref('')
const editor = useEditorStore()
const workspace = useWorkspaceStore()

const filtered = computed(() => {
  const value = keyword.value.trim().toLowerCase()
  if (!value) return editor.contents
  return editor.contents.filter(item =>
    `${item.title} ${item.markdown} ${item.tags.join(' ')}`
      .toLowerCase()
      .includes(value)
  )
})

function open(id: string) {
  const item = editor.getItem(id)
  if (!item) return
  workspace.openTab({
    id: item.id,
    title: item.title,
    type: 'markdown',
    path: `文档/${item.title}`,
  })
  void editor.selectContent(item.id)
}
</script>

<style scoped>
.search-panel {
  display: flex;
  height: 100%;
  min-height: 0;
  flex-direction: column;
  background: var(--vscode-side);
}

.search-box {
  padding: 10px 12px;
}

.search-input {
  height: 28px;
  padding: 0 8px;
  font-size: 13px;
}

.result-list {
  min-height: 0;
  flex: 1;
  overflow: auto;
  padding: 2px 0 12px;
}

.search-result {
  display: flex;
  width: 100%;
  min-height: 42px;
  flex-direction: column;
  justify-content: center;
  padding: 4px 12px;
  text-align: left;
}

.search-result:hover {
  background: var(--vscode-hover);
}

.result-title {
  color: var(--vscode-text);
  font-size: 13px;
}

.result-path {
  color: var(--vscode-text-muted);
  font-size: 11px;
}
</style>
