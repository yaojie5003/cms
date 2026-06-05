<template>
  <div
    class="
      my-8
      overflow-x-auto
    "

    v-html="html"
  />
</template>

<script setup lang="ts">
import katex
from 'katex'

const props =
  defineProps<{
    formula: string
  }>()

const html =
  computed(() =>
    katex.renderToString(
      props.formula,
      {
        throwOnError: false,

        displayMode: true
      }
    )
  )
</script>