<template>
  <section class="preview-pane">
    <div class="preview-header">预览</div>
    <article class="preview-body" :class="{ constricted }" v-html="renderedHtml" />
  </section>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import MarkdownIt from 'markdown-it'

const props = defineProps<{
  markdown: string
  constricted?: boolean
}>()

const md = new MarkdownIt({
  html: false,
  linkify: true,
  typographer: true,
})

const renderedHtml = computed(() => md.render(props.markdown || ''))
</script>

<style scoped>
.preview-pane {
  min-height: 0;
  overflow: auto;
  background: var(--vscode-editor);
}

.preview-header {
  position: sticky;
  top: 0;
  z-index: 1;
  border-bottom: 1px solid var(--vscode-border-soft);
  background: var(--vscode-editor);
  padding: 7px 12px;
  font-size: 12px;
  font-weight: 700;
  color: var(--vscode-accent-strong);
}

.preview-body {
  margin: 14px 18px 32px;
  border: 1px solid var(--vscode-border);
  background: #f7f7f7;
  padding: 24px 30px 40px;
  color: #24292f;
  font-size: 14px;
  line-height: 1.7;
  box-shadow: 0 6px 24px rgb(0 0 0 / 0.25);
}

.preview-body.constricted {
  max-width: 820px;
}

.preview-body :deep(h1) {
  margin: 0 0 14px;
  font-size: 24px;
  line-height: 1.2;
}

.preview-body :deep(h2) {
  margin: 22px 0 8px;
  font-size: 18px;
}

.preview-body :deep(ul) {
  padding-left: 22px;
}

.preview-body :deep(a) {
  color: #0969da;
  text-decoration: underline;
}

.preview-body :deep(code) {
  border-radius: 3px;
  background: #eaeef2;
  padding: 1px 4px;
  color: #24292f;
  font-family: Consolas, "Courier New", monospace;
  font-size: 13px;
}
</style>
