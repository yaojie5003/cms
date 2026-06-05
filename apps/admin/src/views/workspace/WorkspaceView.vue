<template>
  <WorkspaceShell />
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import WorkspaceShell from '@/components/workspace/WorkspaceShell.vue'
import { useEditorStore } from '@/stores/editor'

const editor = useEditorStore()

onMounted(() => {
  void editor.loadContents()
})
</script>
