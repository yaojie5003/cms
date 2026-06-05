<template>
  <div class="admin-workbench">
    <ActivityBar class="row-span-2" />

    <aside class="workbench-sidebar">
      <component :is="sidebarComponent" />
    </aside>

    <main class="workbench-main">
      <WorkspaceTabs />

        <section class="workbench-editor-grid" :style="editorGridStyle">
        <MonacoContainer v-if="workspace.activeTab" :doc-id="workspace.activeTab.id"/>
        <div v-else class="empty-editor">
          未选择文档
        </div>

        <div
          v-if="workspace.showPreview || workspace.showGraph"
          class="workbench-bottom-grid"
          :style="bottomGridStyle"
        >
          <div v-if="workspace.showPreview" class="bottom-panel relative">
            <button class="panel-close-btn" title="关闭预览" @click="workspace.togglePreview()">×</button>
            <MarkdownPreview class="min-w-0 overflow-auto h-full" :markdown="activeMarkdown"/>
          </div>
          <div v-if="workspace.showGraph" class="bottom-panel relative bottom-graph">
            <button class="panel-close-btn" title="关闭知识图谱" @click="workspace.toggleGraph()">×</button>
            <KnowledgeGraph class="h-full" />
          </div>
        </div>
        <div v-else class="workbench-bottom-collapsed">
          <button class="restore-btn" title="显示预览" @click="workspace.togglePreview()">显示预览</button>
          <button class="restore-btn" title="显示知识图谱" @click="workspace.toggleGraph()">显示知识图谱</button>
        </div>
      </section>
    </main>

    <PublishPanel class="workbench-inspector" />

    <StatusBar class="col-span-3 col-start-2 row-start-2" />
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
import SearchPanel from '../search/SearchPanel.vue'
import PublishPanel from '../publish/PublishPanel.vue'
import MediaLibrary from '../media/MediaLibrary.vue'
import KnowledgeGraph from '../graph/KnowledgeGraph.vue'
import TagTree from '../explorer/TagTree.vue'
import { useWorkspaceStore } from '@/stores/workspace'
import { useEditorStore } from '@/stores/editor'

const workspace = useWorkspaceStore()
const editor = useEditorStore()

const activeMarkdown = computed(() =>
  workspace.activeTab ? editor.getContent(workspace.activeTab.id) : ''
)

const bottomGridStyle = computed(() => {
  if (workspace.showPreview && workspace.showGraph) {
    return { gridTemplateColumns: 'minmax(0, 1fr) 348px' }
  }
  if (workspace.showPreview) {
    return { gridTemplateColumns: 'minmax(0, 1fr)' }
  }
  if (workspace.showGraph) {
    return { gridTemplateColumns: '1fr' }
  }
  return {}
})

const editorGridStyle = computed(() => {
  if (!workspace.showPreview && !workspace.showGraph) {
    return { gridTemplateRows: 'minmax(0, 1fr)' }
  }
  return {}
})

function handleSelect(item: any) {
  console.log(item)
}
const sidebarComponent = computed(() => {
  switch (workspace.activeTool) {
    case 'search':
      return SearchPanel
    case 'media':
      return MediaLibrary
    case 'graph':
      return KnowledgeGraph
    case 'publish':
      return PublishPanel
    case 'settings':
      return TagTree
    case 'explorer':
    case 'none':
    default:
      return WorkspaceNavigator
  }
})
</script>

<style scoped>
.admin-workbench {
  display: grid;
  width: 100vw;
  height: 100vh;
  grid-template-columns: 48px 264px minmax(0, 1fr) 304px;
  grid-template-rows: minmax(0, 1fr) 22px;
  overflow: hidden;
  background: var(--vscode-bg);
  color: var(--vscode-text);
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

.workbench-bottom-collapsed {
  display: flex;
  min-height: 0;
  align-items: center;
  justify-content: center;
  gap: 12px;
  border-top: 1px solid var(--vscode-border);
  background: var(--vscode-editor);
}

.restore-btn {
  border: 1px solid var(--vscode-border);
  border-radius: 2px;
  background: var(--vscode-side);
  padding: 4px 12px;
  color: var(--vscode-text-muted);
  font-size: 12px;
  transition: color 120ms ease, background 120ms ease;
}

.restore-btn:hover {
  background: var(--vscode-hover);
  color: var(--vscode-text);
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
  .admin-workbench {
    grid-template-columns: 48px 232px minmax(0, 1fr) 280px;
  }

  .workbench-bottom-grid {
    grid-template-columns: minmax(0, 1fr) 300px;
  }
}
</style>
