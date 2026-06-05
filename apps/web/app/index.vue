<template>
  <div
    class="
      min-h-screen
      bg-neutral-950
      text-white
    "
  >

    <main
      class="
        max-w-6xl
        mx-auto
        px-6
        py-24
      "
    >

      <!-- Hero -->

      <section
        class="mb-24"
      >

        <div
          class="
            inline-flex
            items-center
            rounded-full
            border
            border-neutral-800
            bg-neutral-900
            px-4
            py-2
            text-sm
            text-neutral-400
            mb-8
          "
        >
          Developer OS
        </div>

        <h1
          class="
            text-6xl
            font-black
            tracking-tight
            leading-tight
            max-w-4xl
          "
        >
          Build.

          Learn.

          Share.

        </h1>

        <p
          class="
            mt-8
            max-w-2xl
            text-xl
            text-neutral-400
            leading-relaxed
          "
        >
          Modern developer notes,
          architecture,
          infrastructure,
          cloud-native systems,
          and engineering workflows.
        </p>

      </section>

      <!-- Latest Posts -->

      <section>

        <div
          class="
            flex
            items-center
            justify-between
            mb-8
          "
        >

          <h2
            class="
              text-2xl
              font-bold
            "
          >
            Latest Posts
          </h2>

        </div>

        <div
          class="
            grid
            gap-6
          "
        >

          <article
            v-for="post in posts"
            :key="post.id"

            class="
              rounded-3xl
              border
              border-neutral-800
              bg-neutral-900/50
              p-8
              transition
              hover:border-neutral-700
              hover:bg-neutral-900
            "
          >

            <NuxtLink
              :to="`/blog/${post.slug}`"
            >

              <h3
                class="
                  text-2xl
                  font-bold
                  mb-3
                "
              >
                {{ post.title }}
              </h3>

              <p
                class="
                  text-neutral-400
                  leading-relaxed
                "
              >
                {{ post.description }}
              </p>

            </NuxtLink>

          </article>

        </div>

      </section>

    </main>

  </div>
</template>

<script setup lang="ts">
const { data: posts } =
  await useFetch(
    'https://localhost:5001/api/public/posts'
  )
</script>