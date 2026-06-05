import { defineStore } from 'pinia'

export type WorkspaceTool = 'explorer' | 'search' | 'publish' | 'media' | 'graph' | 'settings' | 'none'

export interface WorkspaceTab {
  id: string
  title: string
  type: 'markdown' | 'code'
  path?: string
}

export interface WorkspaceNavItem {
  id: string
  title: string
  icon: string
  badge?: number
  disabled?: boolean
}

export interface WorkspaceNavGroup {
  id: string
  title: string
  items: WorkspaceNavItem[]
}

const defaultNavGroups: WorkspaceNavGroup[] = [
  {
    id: 'workspace',
    title: 'Workspace',
    items: [
      { id: 'home', title: '首页', icon: '🏠' },
      { id: 'recent', title: '最近的', icon: '🕒' },
      { id: 'favorites', title: '收藏夹', icon: '⭐' },
    ],
  },
  {
    id: 'content',
    title: 'Content',
    items: [
      { id: 'drafts', title: 'Drafts', icon: '📝', badge: 12 },
      { id: 'published', title: 'Published', icon: '📚' },
    ],
  },
  {
    id: 'publish',
    title: 'Publish',
    items: [
      { id: 'queue', title: 'Queue', icon: '🚀', badge: 3 },
    ],
  },
]



export const useWorkspaceStore = defineStore('workspace', {
  state: () => ({
    activeTool: 'explorer' as WorkspaceTool,
    activeTag: '',
    sidebarCollapsed: false,
    navGroups: [...defaultNavGroups] as WorkspaceNavGroup[],
    navActiveId: '',
    openTabs: [
      {
        id: 'getting-started',
        title: '入门指南.md',
        type: 'markdown',
        path: '文档/入门指南.md',
      },
    ] as WorkspaceTab[],
    activeTabId: 'getting-started',
    showPreview: true,
    showGraph: true,
  }),
  getters: {
    activeTab(state): WorkspaceTab | null {
      return state.openTabs.find(tab => tab.id === state.activeTabId) ?? null
    },
  },
  actions: {
    setTool(tool: WorkspaceTool) {
      this.activeTool = this.activeTool === tool ? 'none' : tool
    },
    setActiveTab(tabId: string) {
      if (this.openTabs.some(tab => tab.id === tabId)) {
        this.activeTabId = tabId
      }
    },
    openTab(tab: WorkspaceTab) {
      if (!this.openTabs.some(item => item.id === tab.id)) {
        this.openTabs.push(tab)
      }
      this.activeTabId = tab.id
    },
    closeTab(tabId: string) {
      const index = this.openTabs.findIndex(tab => tab.id === tabId)
      if (index === -1) return

      this.openTabs.splice(index, 1)

      if (this.activeTabId === tabId) {
        const next = this.openTabs[index] ?? this.openTabs[index - 1] ?? this.openTabs[0]
        this.activeTabId = next?.id ?? ''
      }
    },
    toggleSidebar() {
      this.sidebarCollapsed = !this.sidebarCollapsed
    },
    selectNavItem(item: WorkspaceNavItem) {
      if (item.disabled) return
      this.navActiveId = item.id
    },
    togglePreview() {
      this.showPreview = !this.showPreview
    },
    toggleGraph() {
      this.showGraph = !this.showGraph
    },
  },
})

export const useExplorerStore = defineStore('explorer', {
  state: () => ({
    activeTag: '',
  }),
  actions: {
    setTag(tag: string) {
      this.activeTag = this.activeTag === tag ? '' : tag
    },
  },
})
