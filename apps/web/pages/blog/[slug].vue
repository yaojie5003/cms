<template>
  <div
    class="
      min-h-screen
      bg-neutral-950
      text-neutral-100
    "
  >

    <main
      class="
        max-w-5xl
        mx-auto
        px-6
        py-20
      "
    >

      <article
        class="
          prose
          prose-invert
          prose-neutral
          max-w-none
        "
      >

        <h1>
          {{ post.title }}
        </h1>

        <ContentRenderer
          :value="doc"
        />

      </article>

    </main>

  </div>
</template>

<script setup lang="ts">
const route = useRoute()

const { data: post } =
  await useFetch(
    `https://localhost:5256/api/public/posts/${route.params.slug}`
  )

const doc = computed(() => ({
  body: {
    type: 'root',
    children: []
  },

  _id: post.value.id,

  title: post.value.title,

  body: post.value.markdown
}))
</script>