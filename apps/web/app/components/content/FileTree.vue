<template>
  <div
    class="
      rounded-2xl
      border
      border-neutral-800
      bg-neutral-950
      p-5
      my-6
      font-mono
      text-sm
    "
  >

    <pre>{{ tree }}</pre>

  </div>
</template>

<script setup lang="ts">
defineProps<{
  tree: string
}>()
</script>