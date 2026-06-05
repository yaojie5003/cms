export type ContentType = 'article' | 'note' | 'snippet' | 'project'
export type ContentStatus = 'draft' | 'published'

export interface ContentItem {
  id: string
  type: ContentType
  title: string
  slug: string
  description: string
  tags: string[]
  cover?: string
  markdown: string
  status: ContentStatus
  createdAt: string
  updatedAt: string
}