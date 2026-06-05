import { defineStore } from 'pinia'
import type { ContentItem, ContentType } from '@/types/content'

const now = new Date().toISOString()

const seedContents: ContentItem[] = [
  {
    id: 'getting-started',
    type: 'article',
    title: '入门指南.md',
    slug: 'rumen-zhinan',
    description: 'Developer OS 工作台入门文档',
    tags: ['文档', 'Vue'],
    markdown: `# 入门指南

欢迎使用 Developer OS
## 快速开
- 从资源管理器打开文档
- 在中间面板编 Markdown
- 在下方面板预览更 - 在右侧准备发布信
启动开发服务器后访 http://localhost:5173`,
    status: 'draft',
    createdAt: now,
    updatedAt: now,
  },
  {
    id: 'how-it-works',
    type: 'article',
    title: '工作原理.md',
    slug: 'gongzuo-yuanli',
    description: '工作台模块关系与职责说明',
    tags: ['文档', '架构'],
    markdown: `# 工作原理

工作台拆分为多个小模块：

- WorkspaceShell 负责整体布局
- ActivityBar 负责切换工具
- 资源管理器负责打开文档
- 编辑器负责维护草稿内 - 预览面板负责渲染 Markdown
- 发布面板负责准备发布信息
`,
    status: 'draft',
    createdAt: now,
    updatedAt: now,
  },
  {
    id: 'postgresql',
    type: 'note',
    title: 'PostgreSQL.md',
    slug: 'postgresql',
    description: "数据库笔记",
    tags: [],
    markdown: '',
    status: 'draft',
    createdAt: '',
    updatedAt: ''
  },
]

export const useEditorStore = defineStore('editor', {
  state: () => ({
    contents: [...seedContents] as ContentItem[],
    currentContentId: 'getting-started',
    saving: false,
    saved: true,
    lastSavedAt: '',
  }),
  getters: {
    currentContent(state): ContentItem | null {
      return state.contents.find(item => item.id === state.currentContentId) ?? null
    },
    markdown(): string {
      return this.currentContent?.markdown ?? ''
    },
    getContent: state => (id: string) =>
      state.contents.find(item => item.id === id)?.markdown ?? '',
    getItem: state => (id: string) =>
      state.contents.find(item => item.id === id) ?? null,
  },
  actions: {
    async loadContents() {
      if (!this.currentContentId && this.contents.length > 0) {
        this.currentContentId = this.contents[0]?.id ?? ''
      }
    },
    async selectContent(id: string) {
      if (this.contents.some(item => item.id === id)) {
        this.currentContentId = id
      }
    },
    setMarkdown(value: string) {
      if (!this.currentContent) return
      this.setContent(this.currentContent.id, value)
    },
    setContent(id: string, markdown: string) {
      const item = this.contents.find(content => content.id === id)
      if (!item) return
      item.markdown = markdown
      item.updatedAt = new Date().toISOString()
      this.currentContentId = id
      this.saved = false
      this.queueSave()
    },
    async save(id?: string) {
      const targetId = id ?? this.currentContentId
      const item = this.contents.find(content => content.id === targetId)
      if (!item) return

      this.saving = true
      await new Promise(resolve => window.setTimeout(resolve, 250))
      this.saving = false
      this.saved = true
      this.lastSavedAt = new Date().toLocaleTimeString()
    },
    createNewContent(type: ContentType) {
      const id = `doc-${Date.now()}`
      const item: ContentItem = {
        id,
        type,
        title: '未命.md',
        slug: 'weimingming',
        description: '',
        tags: ['草稿'],
        markdown: '# 未命名\n\n从这里开始写...\n',
        status: 'draft',
        createdAt: new Date().toISOString(),
        updatedAt: new Date().toISOString(),
      }
      this.contents.push(item)
      this.currentContentId = id
      this.saved = false
      return item
    },
    queueSave() {
      window.clearTimeout((this as any)._saveTimer)
      ;(this as any)._saveTimer = window.setTimeout(() => {
        void this.save()
      }, 600)
    },
  },
})
