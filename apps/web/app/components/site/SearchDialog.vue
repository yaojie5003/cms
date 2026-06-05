<template>
  <div
    class="
      fixed
      inset-0
      bg-black/60
      backdrop-blur-sm
      flex
      items-start
      justify-center
      pt-32
      z-50
    "
  >

    <div
      class="
        w-full
        max-w-2xl
        rounded-3xl
        border
        border-neutral-800
        bg-neutral-950
        overflow-hidden
      "
    >

      <input

        v-model="keyword"

        placeholder="Search..."

        class="
          w-full
          bg-transparent
          border-b
          border-neutral-800
          px-6
          py-5
          outline-none
          text-lg
        "
      />

      <div
        class="
          max-h-[500px]
          overflow-y-auto
        "
      >

        <NuxtLink

          v-for="item in results"

          :key="item.id"

          :to="`/blog/${item.slug}`"

          class="
            block
            px-6
            py-5
            border-b
            border-neutral-900
            hover:bg-neutral-900
          "
        >

          <div
            class="
              font-semibold
              mb-1
            "
          >
            {{ item.title }}
          </div>

          <div
            class="
              text-sm
              text-neutral-400
            "
          >
            {{ item.description }}
          </div>

        </NuxtLink>

      </div>

    </div>
  </div>
</template>

<script setup lang="ts">
const keyword =
  ref('')

const { data: results } =
  await useFetch(
    () =>
      `/api/search?keyword=${keyword.value}`
  )
</script>