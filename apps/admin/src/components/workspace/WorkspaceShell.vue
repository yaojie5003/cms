<template>
  <div class="admin-workbench" :style="gridStyle">
    <ActivityBar class="activity-bar" />

    <aside v-if="workspace.activeTools.workspace" class="workbench-sidebar">
      <WorkspaceNavigator />
    </aside>

    <main class="workbench-main">
      <WorkspaceTabs />

      <section class="workbench-editor-grid" :style="editorGridStyle">
        <MonacoContainer v-if="workspace.activeTab" :doc-id="workspace.activeTab.id"/>
        <div v-else class="empty-editor">
          未选择文档
        </div>

        <div
          v-show="workspace.activeTools.preview || workspace.activeTools.graph"
          class="workbench-bottom-grid"
          :style="bottomGridStyle"
        >
          <div v-if="workspace.activeTools.preview" class="bottom-panel relative">
            <button class="panel-close-btn" title="关闭预览" @click="workspace.toggleTool('preview')">×</button>
            <MarkdownPreview class="min-w-0 overflow-auto h-full" :markdown="activeMarkdown" :constricted="workspace.activeTools.graph"/>
          </div>
          <div v-if="workspace.activeTools.graph" class="bottom-panel relative bottom-graph">
            <button class="panel-close-btn" title="关闭知识图谱" @click="workspace.toggleTool('graph')">×</button>
            <KnowledgeGraph class="h-full" />
          </div>
        </div>
      </section>
    </main>

    <aside v-if="workspace.activeTools.publish" class="workbench-inspector">
      <PublishPanel />
    </aside>

    <StatusBar class="status-bar" />
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import ActivityBar from './ActivityBar.vue'
import WorkspaceTabs from './WorkspaceTabs.vue'
import StatusBar from './StatusBar.vue'
import MonacoContainer from '../editor/MonacoContainer.vue'
import MarkdownPreview from '../editor/MarkdownPreview.vue'
import WorkspaceNavigator from '@/components/workspace/WorkspaceNavigator.vue'
import PublishPanel from '../publish/PublishPanel.vue'
import KnowledgeGraph from '../graph/KnowledgeGraph.vue'
import { useWorkspaceStore } from '@/stores/workspace'
import { useEditorStore } from '@/stores/editor'

const workspace = useWorkspaceStore()
const editor = useEditorStore()

const activeMarkdown = computed(() =>
  workspace.activeTab ? editor.getContent(workspace.activeTab.id) : ''
)

/** 顶部 Grid 列定义：活动栏固定 48px，其他列根据激活开关动态出现/消失 */
const gridStyle = computed(() => {
  const cols = ['48px']
  if (workspace.activeTools.workspace) cols.push('264px')
  cols.push('minmax(0, 1fr)')
  if (workspace.activeTools.publish) cols.push('304px')
  return { gridTemplateColumns: cols.join(' ') }
})

const bottomGridStyle = computed(() => {
  if (workspace.activeTools.preview && workspace.activeTools.graph) {
    return { gridTemplateColumns: 'minmax(0, 1fr) 348px' }
  }
  return { gridTemplateColumns: 'minmax(0, 1fr)' }
})

const editorGridStyle = computed(() => {
  if (!workspace.activeTools.preview && !workspace.activeTools.graph) {
    return { gridTemplateRows: 'minmax(0, 1fr)' }
  }
  return {}
})
</script>

<style scoped>
.admin-workbench {
  display: grid;
  width: 100vw;
  height: 100vh;
  grid-template-rows: minmax(0, 1fr) 22px;
  overflow: hidden;
  background: var(--vscode-bg);
  color: var(--vscode-text);
}

.activity-bar {
  grid-row: 1 / -1;
}

.status-bar {
  grid-column: 2 / -1;
}

.workbench-sidebar {
  min-width: 0;
  overflow: hidden;
  border-right: 1px solid var(--vscode-border);
  background: var(--vscode-side);
}

.workbench-main {
  display: flex;
  min-width: 0;
  min-height: 0;
  flex-direction: column;
  overflow: hidden;
  background: var(--vscode-editor);
}

.workbench-editor-grid {
  display: grid;
  min-height: 0;
  flex: 1;
  grid-template-rows: minmax(300px, 1.25fr) minmax(220px, 0.75fr);
  background: var(--vscode-editor);
}

.workbench-bottom-grid {
  display: grid;
  min-height: 0;
  grid-template-columns: minmax(0, 1fr) 348px;
  border-top: 1px solid var(--vscode-border);
}

.bottom-graph {
  border-left: 1px solid var(--vscode-border);
}

.bottom-panel {
  position: relative;
  min-height: 0;
  overflow: hidden;
}

.panel-close-btn {
  position: absolute;
  top: 2px;
  right: 6px;
  z-index: 10;
  display: grid;
  width: 20px;
  height: 20px;
  place-items: center;
  border-radius: 3px;
  color: var(--vscode-text-muted);
  font-size: 14px;
  line-height: 1;
  opacity: 0;
  transition: opacity 120ms ease;
}

.bottom-panel:hover .panel-close-btn {
  opacity: 1;
}

.panel-close-btn:hover {
  background: #3e3e42;
  color: white;
}


.workbench-inspector {
  min-width: 0;
  overflow: hidden;
  border-left: 1px solid var(--vscode-border);
  background: var(--vscode-side);
}

.empty-editor {
  display: grid;
  place-items: center;
  color: var(--vscode-text-muted);
  font-size: 13px;
}

@media (max-width: 1100px) {
  .workbench-bottom-grid {
    grid-template-columns: minmax(0, 1fr) 300px;
  }
}
</style>
