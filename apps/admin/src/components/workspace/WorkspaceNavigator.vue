<script setup lang="ts">
import { computed } from 'vue'
import { useWorkspaceStore, type WorkspaceNavItem } from '@/stores/workspace'

interface Props {
  modelValue?: string
  collapsed?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: '',
  collapsed: false,
})

const emit = defineEmits<{
  'update:modelValue': [value: string]
  select: [item: WorkspaceNavItem]
}>()

const workspace = useWorkspaceStore()

const groups = computed(() => workspace.navGroups)
const flatItems = computed(() => workspace.navGroups.flatMap(group => group.items))

function select(item: WorkspaceNavItem) {
  if (item.disabled) return
  workspace.selectNavItem(item)
  emit('update:modelValue', item.id)
  emit('select', item)
}

function isActive(id: string) {
  return workspace.navActiveId === id
}
</script>

<template>
  <aside class="flex flex-col h-full w-64 border-r border-zinc-200 dark:border-zinc-800 bg-white dark:bg-zinc-950 overflow-hidden">
    <div class="h-12 px-4 flex items-center border-b border-zinc-200 dark:border-zinc-800">
      <span class="text-sm font-semibold tracking-wide">
        Workspace
      </span>
    </div>
    <div class="flex-1 overflow-y-auto">
      <div v-for="group in groups" :key="group.id" class="py-2">
        <div class="px-3 mb-1 text-[11px] uppercase tracking-wider text-zinc-500">
          {{ group.title }}
        </div>
        <button
          v-for="item in group.items"
          :key="item.id"
          :disabled="item.disabled"
          @click="select(item)"
          class="w-full flex items-center justify-between px-3 py-2 text-sm transition hover:bg-zinc-100 dark:hover:bg-zinc-900"
          :class="[
            isActive(item.id) ? 'bg-zinc-100 dark:bg-zinc-900 font-medium' : '',
            item.disabled ? 'opacity-50 cursor-not-allowed' : 'cursor-pointer',
          ]"
        >
          <div class="flex items-center gap-3">
            <span class="w-5 text-center">{{ item.icon }}</span>
            <span>{{ item.title }}</span>
          </div>
          <span
            v-if="item.badge"
            class="min-w-5 px-1.5 h-5 rounded-full text-[11px] flex items-center justify-center bg-zinc-200 dark:bg-zinc-700"
          >
            {{ item.badge }}
          </span>
        </button>
      </div>
    </div>
    <div class="border-t border-zinc-200 dark:border-zinc-800 p-3">
      <div class="text-xs text-zinc-500">
        Workspace Navigator
      </div>
    </div>
  </aside>
</template>
