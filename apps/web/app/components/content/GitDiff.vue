<template>
  <div
    class="
      rounded-2xl
      overflow-hidden
      border
      border-neutral-800
      my-8
      text-sm
      font-mono
    "
  >

    <div
      v-for="line in lines"
      :key="line.id"

      class="
        flex
      "

      :class="{
        'bg-green-950/40':
          line.type === 'add',

        'bg-red-950/40':
          line.type === 'remove'
      }"
    >

      <div
        class="
          w-12
          text-right
          px-3
          py-1
          text-neutral-600
          border-r
          border-neutral-800
        "
      >
        {{ line.number }}
      </div>

      <pre
        class="
          px-4
          py-1
          overflow-x-auto
        "
      >{{ line.content }}</pre>

    </div>

  </div>
</template>

<script setup lang="ts">
const props =
  defineProps<{
    diff: string
  }>()

const lines =
  computed(() =>
    props.diff
      .split('\n')
      .map((line, index) => ({

        id: index,

        number: index + 1,

        content: line,

        type:
          line.startsWith('+')
            ? 'add'
            : line.startsWith('-')
              ? 'remove'
              : 'normal'
      }))
  )
</script>