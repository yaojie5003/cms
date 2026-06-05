// https://nuxt.com/docs/api/configuration/nuxt-config
import tailwindcss from '@tailwindcss/vite'
export default defineNuxtConfig({
  future: {
    compatibilityVersion: 4,
  },
  vite: {
    plugins: [
      tailwindcss(),
    ],
  },
  postcss: {
    plugins: {
      // ❌ 删掉这行： 'tailwindcss': {},
      '@tailwindcss/postcss': {}, //  改为这行
      'autoprefixer': {},
    },
  },
  content: {
    build: {
      markdown: {
        highlight: {
          theme: {
            default: 'github-dark'
          }
        },
        remarkPlugins: [],
        rehypePlugins: []
      }
    }
  },
  compatibilityDate: '2025-07-15',
  devtools: { enabled: true },
  modules: [
    '@nuxtjs/sitemap',
    '@nuxt/content'
  ],
  css: [
    '~/assets/css/main.css'
  ],
  sitemap: {
    sources: [
      '/api/__sitemap__/urls'
    ]
  },
  nitro: {
    preset: 'cloudflare-pages'
  },
  routeRules: {
    '/': {
      prerender: true
    },
    '/blog': {
      prerender: true
    },
    '/blog/**': {
      isr: 60 * 60
    },
    '/rss.xml': {
      prerender: true
    },
    '/sitemap.xml': {
      prerender: true
    }
  }
})
