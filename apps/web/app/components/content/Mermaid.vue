<template>
  <div
    ref="container"

    class="
      my-8
      overflow-x-auto
    "
  />
</template>

<script setup lang="ts">
import mermaid
from 'mermaid'

const props =
  defineProps<{
    code: string
  }>()

const container =
  ref<HTMLElement>()

onMounted(async () => {

  mermaid.initialize({

    startOnLoad: false,

    theme: 'dark'
  })

  const id =
    `mermaid-${crypto.randomUUID()}`

  const result =
    await mermaid.render(
      id,
      props.code
    )

  if (container.value) {

    container.value.innerHTML =
      result.svg
  }
})
</script>