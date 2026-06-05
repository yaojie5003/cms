<template>
  <div
    class="
      rounded-2xl
      border
      border-neutral-800
      bg-neutral-900/80
      p-5
      my-6
    "
  >

    <div
      class="
        text-sm
        font-medium
        text-white
        mb-2
      "
    >
      {{ title }}
    </div>

    <div
      class="
        text-neutral-300
      "
    >
      <slot />
    </div>

  </div>
</template>

<script setup lang="ts">
withDefaults(
  defineProps<{
    title?: string
  }>(),
  {
    title: 'Note'
  }
)
</script>