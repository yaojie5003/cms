<template>
  <div
    class="
      rounded-2xl
      overflow-hidden
      bg-black
      border
      border-neutral-800
      my-6
    "
  >

    <div
      class="
        flex
        items-center
        gap-2
        px-4
        py-3
        border-b
        border-neutral-800
      "
    >

      <div class="w-3 h-3 rounded-full bg-red-500" />

      <div class="w-3 h-3 rounded-full bg-yellow-500" />

      <div class="w-3 h-3 rounded-full bg-green-500" />

    </div>

    <pre
      class="
        p-5
        overflow-x-auto
        text-sm
        text-neutral-200
      "
    ><code><slot /></code></pre>

  </div>
</template>