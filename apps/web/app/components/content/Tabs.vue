<template>
  <div>

    <div
      class="
        flex
        gap-2
        mb-4
      "
    >

      <button
        v-for="tab in tabs"
        :key="tab"

        @click="active = tab"

        class="
          px-3
          py-1.5
          rounded-xl
          text-sm
          transition
        "

        :class="[
          active === tab
            ? 'bg-white text-black'
            : 'bg-neutral-900 text-neutral-400'
        ]"
      >
        {{ tab }}
      </button>

    </div>

    <slot :active="active" />

  </div>
</template>

<script setup lang="ts">
const props =
  defineProps<{
    tabs: string[]
  }>()

const active =
  ref(props.tabs[0])
</script>