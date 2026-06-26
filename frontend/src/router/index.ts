import { createRouter, createWebHistory } from 'vue-router'
import MainLayout from '@/layouts/MainLayout.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      component: MainLayout,
      children: [
        { path: '', name: 'home', component: () => import('@/views/HomeView.vue') },
        {
          path: 'products',
          name: 'products',
          component: () => import('@/views/product/ProductListView.vue'),
        },
        {
          path: 'products/:id',
          name: 'product-detail',
          component: () => import('@/views/product/ProductDetailView.vue'),
          props: true,
        },
        {
          path: 'users/:id',
          name: 'user-shop',
          component: () => import('@/views/user/UserShopView.vue'),
          props: true,
        },
        {
          path: 'publish',
          name: 'publish',
          meta: { requiresAuth: true },
          component: () => import('@/views/product/PublishProductView.vue'),
        },
        {
          path: 'wanted',
          name: 'wanted',
          component: () => import('@/views/wanted/WantedListView.vue'),
        },
        {
          path: 'wanted/create',
          name: 'wanted-create',
          meta: { requiresAuth: true },
          component: () => import('@/views/wanted/WantedCreateView.vue'),
        },
        {
          path: 'wanted/:id',
          name: 'wanted-detail',
          component: () => import('@/views/wanted/WantedDetailView.vue'),
          props: true,
        },
        {
          path: 'profile',
          meta: { requiresAuth: true },
          component: () => import('@/views/user/ProfileShell.vue'),
          children: [
            {
              path: '',
              name: 'profile',
              component: () => import('@/views/user/ProfileInfoView.vue'),
            },
            {
          path: 'password',
          name: 'profile-password',
          component: () => import('@/views/user/ChangePasswordView.vue'),
        },
        {
          path: 'messages',
          name: 'profile-messages',
          component: () => import('@/views/user/MessagesView.vue'),
        },
        {
          path: 'favorites',
          name: 'profile-favorites',
          component: () => import('@/views/user/FavoritesView.vue'),
        },
        {
          path: 'products',
          name: 'profile-products',
          component: () => import('@/views/user/MyProductsView.vue'),
        },
      ],
    },
        {
          path: 'orders',
          name: 'orders',
          meta: { requiresAuth: true },
          component: () => import('@/views/order/OrdersView.vue'),
        },
        {
          path: 'orders/:id',
          name: 'order-detail',
          meta: { requiresAuth: true },
          component: () => import('@/views/order/OrderDetailView.vue'),
          props: true,
        },
        {
          path: 'orders/:id/confirm',
          name: 'order-confirm',
          meta: { requiresAuth: true },
          component: () => import('@/views/order/OrderConfirmView.vue'),
          props: true,
        },
        {
          path: 'support/chat',
          name: 'support-chat',
          component: () => import('@/views/support/AiChatView.vue'),
        },
        {
          path: 'support/feedback',
          name: 'support-feedback',
          meta: { requiresAuth: true },
          component: () => import('@/views/support/FeedbackView.vue'),
        },
      ],
    },
    { path: '/login', name: 'login', component: () => import('@/views/auth/LoginView.vue') },
    {
      path: '/register',
      name: 'register',
      component: () => import('@/views/auth/RegisterView.vue'),
    },
    {
      path: '/forgot-password',
      name: 'forgot-password',
      component: () => import('@/views/auth/ForgotPasswordView.vue'),
    },
    {
      path: '/reset-password',
      name: 'reset-password',
      component: () => import('@/views/auth/ResetPasswordView.vue'),
    },
    {
      path: '/admin',
      component: () => import('@/layouts/AdminLayout.vue'),
      children: [
        {
          path: '',
          name: 'admin-dashboard',
          component: () => import('@/views/admin/AdminDashboardView.vue'),
        },
        {
          path: 'categories',
          name: 'admin-categories',
          component: () => import('@/views/admin/AdminCategoryView.vue'),
        },
        {
          path: 'users',
          name: 'admin-users',
          component: () => import('@/views/admin/AdminUserView.vue'),
        },
        {
          path: 'notices',
          name: 'admin-notices',
          component: () => import('@/views/admin/AdminNoticeView.vue'),
        },
        {
          path: 'banners',
          name: 'admin-banners',
          component: () => import('@/views/admin/AdminBannerView.vue'),
        },
        {
          path: 'products',
          name: 'admin-products',
          component: () => import('@/views/admin/AdminProductReviewView.vue'),
        },
        {
          path: 'orders',
          name: 'admin-orders',
          component: () => import('@/views/admin/AdminOrderView.vue'),
        },
        {
          path: 'support',
          name: 'admin-support',
          component: () => import('@/views/admin/AdminSupportView.vue'),
        },
        {
          path: 'settings',
          name: 'admin-settings',
          component: () => import('@/views/admin/AdminSettingsView.vue'),
        },
      ],
    },
    {
      path: '/:pathMatch(.*)*',
      name: 'not-found',
      component: () => import('@/views/NotFoundView.vue'),
    },
  ],
  scrollBehavior() {
    return { top: 0 }
  },
})

router.beforeEach((to) => {
  const token = localStorage.getItem('access_token')

  if (to.meta.requiresAuth && !token) {
    return { name: 'login', query: { redirect: to.fullPath } }
  }

  if (to.path.startsWith('/admin')) {
    if (!token) {
      return { name: 'login', query: { redirect: to.fullPath } }
    }
    try {
      const raw = localStorage.getItem('auth_user')
      const user = raw ? (JSON.parse(raw) as { role?: string }) : null
      if (user?.role !== 'Admin') {
        return { name: 'home' }
      }
    } catch {
      return { name: 'login', query: { redirect: to.fullPath } }
    }
  }

  return true
})

export default router
