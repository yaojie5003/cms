<template>
  <section class="editor-panel">
    <div class="editor-toolbar">
      <span>{{ title }}</span>
      <span class="editor-badge">Markdown 编辑</span>
    </div>

    <div class="editor-body">
      <div class="line-numbers" aria-hidden="true">
        <span v-for="line in lineCount" :key="line">{{ line }}</span>
      </div>
      <textarea v-model="content" spellcheck="false" class="editor-textarea"/>
    </div>
  </section>
</template>

<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useEditorStore } from '@/stores/editor'

const props = defineProps<{
  docId: string
}>()

const editor = useEditorStore()
const content = ref(editor.getContent(props.docId))

const title = computed(() => editor.getItem(props.docId)?.title ?? props.docId)
const lineCount = computed(() => Math.max(16, content.value.split('\n').length))

watch(
  () => props.docId,
  id => {
    content.value = editor.getContent(id)
    void editor.selectContent(id)
  },
  { immediate: true }
)

watch(content, value => {
  editor.setContent(props.docId, value)
})
</script>

<style scoped>
.editor-panel {
  display: flex;
  min-height: 0;
  flex-direction: column;
  background: var(--vscode-editor);
}

.editor-toolbar {
  display: flex;
  height: 30px;
  min-height: 30px;
  align-items: center;
  justify-content: space-between;
  border-bottom: 1px solid var(--vscode-border-soft);
  background: var(--vscode-editor);
  padding: 0 12px;
  color: var(--vscode-text-muted);
  font-size: 12px;
}

.editor-badge {
  border-radius: 2px;
  background: #0e639c;
  padding: 2px 7px;
  color: white;
  font-size: 11px;
  font-weight: 700;
}

.editor-body {
  display: grid;
  min-height: 0;
  flex: 1;
  grid-template-columns: 54px minmax(0, 1fr);
  overflow: hidden;
  background: var(--vscode-editor);
}

.line-numbers {
  overflow: hidden;
  border-right: 1px solid transparent;
  padding: 15px 10px 15px 0;
  color: var(--vscode-text-faint);
  font-family: Consolas, "Courier New", monospace;
  font-size: 13px;
  line-height: 22px;
  text-align: right;
  user-select: none;
}

.line-numbers span {
  display: block;
  height: 22px;
}

.editor-textarea {
  min-width: 0;
  min-height: 0;
  resize: none;
  border: 0;
  background: var(--vscode-editor);
  padding: 15px 24px 24px 12px;
  color: #d4d4d4;
  caret-color: white;
  font-family: Consolas, "Courier New", monospace;
  font-size: 13px;
  line-height: 22px;
  outline: none;
  tab-size: 2;
}

.editor-textarea::selection {
  background: #264f78;
}
</style>
