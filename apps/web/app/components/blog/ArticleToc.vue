<template>
  <aside class="sticky top-20 text-sm">
    <div      class="text-xs uppercase tracking-wider text-neutral-500 mb-4">
      On this page
    </div>

    <ul class="space-y-2">

      <li v-for="item in toc" :key="item.id">
        <a :href="`#${item.id}`"

          class="
            text-neutral-400
            hover:text-white
            transition
          "
        >
          {{ item.text }}
        </a>
      </li>

    </ul>

  </aside>
</template>

<script setup lang="ts">
defineProps<{
  toc: any[]
}>()
</script>