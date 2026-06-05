// import { createRouter, createWebHistory } from 'vue-router'

// const router = createRouter({
//   history: createWebHistory(import.meta.env.BASE_URL),
//   routes: [],
// })

// export default router
import { createRouter, createWebHistory } from 'vue-router'

import WorkspaceView from '@/views/workspace/WorkspaceView.vue'

const router = createRouter({
  history: createWebHistory(),

  routes: [
    {
      path: '/',
      component: WorkspaceView
    }
  ]
})

export default router