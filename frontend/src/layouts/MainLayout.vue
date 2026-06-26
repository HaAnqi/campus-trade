<script setup lang="ts">
import { computed, ref, onMounted, onUnmounted, watch } from 'vue'
import { useRoute, useRouter, RouterView } from 'vue-router'
import { House, Goods, Plus, User, List, Message, Bell, ArrowDown, Service } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import {
  getUnreadCount,
} from '@/api/messages'
import {
  getOrderNotifications,
  getOrderNotificationUnreadCount,
  markTradeNotificationsReadLocal,
  type OrderNotificationItem,
} from '@/api/orders'
import { resolveMediaUrl } from '@/utils/media'
import { formatApiTime } from '@/utils/date'
import { getMyProfile, pingActive } from '@/api/users'

const route = useRoute()
const router = useRouter()

const authed = computed(() => !!localStorage.getItem('access_token'))

const isAdmin = computed(() => {
  try {
    const raw = localStorage.getItem('auth_user')
    if (!raw) return false
    const user = JSON.parse(raw) as { role?: string }
    return user.role === 'Admin'
  } catch {
    return false
  }
})

const userDisplayName = computed(() => {
  try {
    const raw = localStorage.getItem('auth_user')
    if (!raw) return '个人中心'
    const user = JSON.parse(raw) as { username?: string }
    const name = user.username?.trim()
    if (!name) return '个人中心'
    return name.length > 8 ? `${name.slice(0, 8)}…` : name
  } catch {
    return '个人中心'
  }
})

const showDropdown = ref(false)
const unreadCount = ref(0)
const tradeUnreadCount = ref(0)
const tradeNotifications = ref<OrderNotificationItem[]>([])
const tradePanelOpen = ref(false)
const tradeLoading = ref(false)
const userAvatarUrl = ref('')

function loadUserAvatar() {
  try {
    const raw = localStorage.getItem('auth_user')
    if (!raw) {
      userAvatarUrl.value = ''
      return
    }
    const user = JSON.parse(raw) as { avatar?: string }
    userAvatarUrl.value = user.avatar ? resolveMediaUrl(user.avatar) : ''
  } catch {
    userAvatarUrl.value = ''
  }
}

function onProfileUpdated() {
  loadUserAvatar()
}

async function loadUnreadCount() {
  if (!authed.value) {
    unreadCount.value = 0
    return
  }
  try {
    unreadCount.value = await getUnreadCount()
  } catch {
    unreadCount.value = 0
  }
}

async function loadTradeUnreadCount() {
  if (!authed.value) {
    tradeUnreadCount.value = 0
    return
  }
  try {
    tradeUnreadCount.value = await getOrderNotificationUnreadCount()
  } catch {
    tradeUnreadCount.value = 0
  }
}

async function openTradePanel() {
  if (!authed.value) return
  tradePanelOpen.value = true
  tradeLoading.value = true
  try {
    tradeNotifications.value = await getOrderNotifications()
    markTradeNotificationsReadLocal()
    tradeUnreadCount.value = 0
  } catch {
    ElMessage.error('加载交易提醒失败，请确认后端已重启')
  } finally {
    tradeLoading.value = false
  }
}

function formatTradeTime(time: string) {
  return formatApiTime(time)
}

function onMessagesRead() {
  loadUnreadCount()
}

function onTradeRead() {
  loadTradeUnreadCount()
}

function onTradeUpdated() {
  loadTradeUnreadCount()
}

let tradePollTimer: ReturnType<typeof setInterval> | null = null
let activeHeartbeatTimer: ReturnType<typeof setInterval> | null = null

function startActiveHeartbeat() {
  if (activeHeartbeatTimer) clearInterval(activeHeartbeatTimer)
  if (!localStorage.getItem('access_token')) return
  void pingActive().catch(() => {})
  activeHeartbeatTimer = setInterval(() => {
    if (localStorage.getItem('access_token')) {
      void pingActive().catch(() => {})
    }
  }, 60000)
}

function stopActiveHeartbeat() {
  if (activeHeartbeatTimer) {
    clearInterval(activeHeartbeatTimer)
    activeHeartbeatTimer = null
  }
}

function logout() {
  stopActiveHeartbeat()
  localStorage.removeItem('access_token')
  localStorage.removeItem('auth_user')
  unreadCount.value = 0
  tradeUnreadCount.value = 0
  router.push({ name: 'login' })
}

const active = computed(() => {
  const p = route.path
  if (p.startsWith('/products') && !p.startsWith('/profile/products')) return '/products'
  if (p.startsWith('/wanted')) return '/wanted'
  if (p.startsWith('/support')) return '/support/chat'
  if (p.startsWith('/orders')) return '/orders'
  if (p.startsWith('/publish')) return '/publish'
  if (p.startsWith('/profile/products')) return '/profile/products'
  if (p.startsWith('/profile')) return '/profile'
  return p === '/' ? '/' : p
})

onMounted(() => {
  loadUserAvatar()
  if (authed.value && !userAvatarUrl.value) {
    getMyProfile()
      .then((p) => {
        if (p.avatar) {
          userAvatarUrl.value = resolveMediaUrl(p.avatar)
          try {
            const raw = localStorage.getItem('auth_user')
            if (raw) {
              const user = JSON.parse(raw) as Record<string, unknown>
              user.avatar = p.avatar
              localStorage.setItem('auth_user', JSON.stringify(user))
            }
          } catch {
            /* ignore */
          }
        }
      })
      .catch(() => {})
  }
  loadUnreadCount()
  loadTradeUnreadCount()
  startActiveHeartbeat()
  tradePollTimer = setInterval(loadTradeUnreadCount, 15000)
  window.addEventListener('messages-read', onMessagesRead)
  window.addEventListener('trade-read', onTradeRead)
  window.addEventListener('trade-updated', onTradeUpdated)
  window.addEventListener('profile-updated', onProfileUpdated)
})

onUnmounted(() => {
  if (tradePollTimer) clearInterval(tradePollTimer)
  stopActiveHeartbeat()
  window.removeEventListener('messages-read', onMessagesRead)
  window.removeEventListener('trade-read', onTradeRead)
  window.removeEventListener('trade-updated', onTradeUpdated)
  window.removeEventListener('profile-updated', onProfileUpdated)
})

watch(authed, (loggedIn) => {
  if (loggedIn) startActiveHeartbeat()
  else stopActiveHeartbeat()
})

watch(() => route.path, () => {
  loadUnreadCount()
  loadTradeUnreadCount()
})
</script>

<template>
  <el-container class="layout">
    <el-header class="header" height="70px">
      <div class="brand" @click="router.push({ name: 'home' })">
        <div class="brand-icon">
          <Goods />
        </div>
        <div class="brand-text">
          <span class="brand-title">校园二手</span>
          <span class="brand-sub">交易平台</span>
        </div>
      </div>
      <el-menu
        class="nav"
        mode="horizontal"
        :ellipsis="false"
        :default-active="active"
        router
        background-color="transparent"
        text-color="rgba(255,255,255,0.85)"
        active-text-color="#ffffff"
      >
        <el-menu-item index="/">
          <el-icon class="nav-icon"><House /></el-icon>
          <span>首页</span>
        </el-menu-item>
        <el-menu-item index="/products">
          <el-icon class="nav-icon"><Goods /></el-icon>
          <span>商品</span>
        </el-menu-item>
        <el-menu-item index="/wanted">
          <el-icon class="nav-icon"><List /></el-icon>
          <span>求购</span>
        </el-menu-item>
        <el-menu-item index="/support/chat">
          <el-icon class="nav-icon"><Service /></el-icon>
          <span>常见问题</span>
        </el-menu-item>
        <el-menu-item v-if="authed" index="/publish">
          <el-icon class="nav-icon"><Plus /></el-icon>
          <span>发布商品</span>
        </el-menu-item>
        <el-menu-item v-if="authed" index="/orders">
          <el-icon class="nav-icon"><List /></el-icon>
          <span>我的订单</span>
        </el-menu-item>
        <el-menu-item v-if="authed" index="/profile/products">
          <el-icon class="nav-icon"><Goods /></el-icon>
          <span>已发布商品</span>
        </el-menu-item>
      </el-menu>
      <div class="actions">
        <template v-if="!authed">
          <el-button link class="action-btn" @click="router.push({ name: 'login' })">登录</el-button>
          <el-button class="register-btn" @click="router.push({ name: 'register' })">注册</el-button>
        </template>
        <template v-else>
          <div class="action-icons">
            <el-button
              link
              class="icon-btn"
              @click="router.push({ name: 'profile-messages' })"
            >
              <el-badge
                :value="unreadCount"
                :hidden="unreadCount === 0"
                :max="99"
                class="msg-badge"
              >
                <el-icon :size="19"><Message /></el-icon>
              </el-badge>
            </el-button>
            <el-popover
              placement="bottom-end"
              :width="360"
              trigger="click"
              @show="openTradePanel"
            >
              <template #reference>
                <el-button link class="icon-btn" title="交易提醒">
                  <el-badge
                    :value="tradeUnreadCount"
                    :hidden="tradeUnreadCount === 0"
                    :max="99"
                    class="msg-badge"
                  >
                    <el-icon :size="19"><Bell /></el-icon>
                  </el-badge>
                </el-button>
              </template>
              <div class="trade-panel">
                <div class="trade-panel-head">
                  <span class="trade-panel-title">交易提醒</span>
                  <span class="trade-panel-sub">订单状态变更通知</span>
                </div>
                <div v-if="tradeLoading" class="trade-panel-loading">
                  <el-skeleton :rows="3" animated />
                </div>
                <div v-else-if="tradeNotifications.length === 0" class="trade-panel-empty">
                  暂无交易提醒
                </div>
                <ul v-else class="trade-list">
                  <li
                    v-for="item in tradeNotifications"
                    :key="item.notificationId"
                    class="trade-item"
                    @click="router.push({ name: 'order-detail', params: { id: String(item.orderId) } }); tradePanelOpen = false"
                  >
                    <p class="trade-content">{{ item.content.replace('[交易] ', '') }}</p>
                    <span class="trade-meta">{{ formatTradeTime(item.createdAt) }}</span>
                  </li>
                </ul>
              </div>
            </el-popover>
            <el-dropdown trigger="click" @visible-change="showDropdown = $event">
              <el-button link class="user-btn">
                <div class="user-avatar">
                  <img v-if="userAvatarUrl" :src="userAvatarUrl" alt="" class="user-avatar-img" />
                  <User v-else class="avatar-icon" />
                </div>
                <span class="user-text">{{ userDisplayName }}</span>
                <el-icon class="arrow-icon"><ArrowDown /></el-icon>
              </el-button>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item @click="router.push({ name: 'profile' })">
                    <el-icon class="dropdown-icon"><User /></el-icon>
                    <span>个人信息</span>
                  </el-dropdown-item>
                  <el-dropdown-item @click="router.push({ name: 'profile-messages' })">
                    <el-icon class="dropdown-icon"><Message /></el-icon>
                    <span>私信</span>
                  </el-dropdown-item>
                  <el-dropdown-item @click="router.push({ name: 'profile-favorites' })">
                    <span>我的收藏</span>
                  </el-dropdown-item>
                  <el-dropdown-item @click="router.push({ name: 'profile-products' })">
                    <span>我发布的商品</span>
                  </el-dropdown-item>
                  <el-dropdown-item @click="router.push({ name: 'orders' })">
                    <span>我的订单</span>
                  </el-dropdown-item>
                  <el-dropdown-item @click="router.push({ name: 'support-feedback' })">
                    <span>反馈申诉</span>
                  </el-dropdown-item>
                  <el-dropdown-item v-if="isAdmin" @click="router.push({ name: 'admin-dashboard' })">
                    <span>管理后台</span>
                  </el-dropdown-item>
                  <el-dropdown-item divided @click="logout">
                    <span>退出登录</span>
                  </el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
          </div>
        </template>
      </div>
    </el-header>
    <el-main class="main">
      <RouterView v-slot="{ Component }">
        <Transition name="route-fade" mode="out-in">
          <component :is="Component" :key="route.path" />
        </Transition>
      </RouterView>
    </el-main>
    <el-footer class="footer" height="60px">
      <div class="footer-content">
        <span class="footer-text">校园二手交易管理系统</span>
        <span class="footer-separator">·</span>
        <span class="footer-tech">Vue 3 + .NET 10</span>
      </div>
    </el-footer>
  </el-container>
</template>

<style scoped>
.layout {
  min-height: 100%;
  flex-direction: column;
}

.header {
  display: flex;
  align-items: center;
  gap: 32px;
  background: linear-gradient(135deg, #60a5fa 0%, #8b5cf6 30%, #e9d5ff 60%, #fbcfe8 100%);
  border-bottom: none;
  padding: 0 40px;
  box-shadow: 0 4px 20px rgba(139, 92, 246, 0.25);
  position: sticky;
  top: 0;
  z-index: 1000;
}

.brand {
  display: flex;
  align-items: center;
  gap: 14px;
  cursor: pointer;
  flex-shrink: 0;
}

.brand-icon {
  width: 44px;
  height: 44px;
  background: rgba(255, 255, 255, 0.15);
  backdrop-filter: blur(10px);
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-size: 22px;
  transition: all 0.3s ease;
  border: 1px solid rgba(255, 255, 255, 0.2);
}

.brand:hover .brand-icon {
  background: rgba(255, 255, 255, 0.25);
  transform: scale(1.05);
}

.brand-text {
  display: flex;
  flex-direction: column;
}

.brand-title {
  font-size: 20px;
  font-weight: 700;
  color: #ffffff;
  letter-spacing: -0.5px;
}

.brand-sub {
  font-size: 11px;
  color: rgba(255, 255, 255, 0.6);
  letter-spacing: 1.5px;
}

.nav {
  flex: 1;
  border-bottom: none !important;
}

.nav :deep(.el-menu-item) {
  margin: 0 8px;
  padding: 0 20px;
  height: 70px;
  line-height: 70px;
  border-radius: 10px;
  transition: all 0.3s ease;
}

.nav :deep(.el-menu-item:hover) {
  background: rgba(255, 255, 255, 0.1);
}

.nav :deep(.el-menu-item.is-active) {
  background: rgba(255, 255, 255, 0.15);
  box-shadow: 0 4px 15px rgba(0, 0, 0, 0.2);
}

.nav-icon {
  font-size: 17px;
  margin-right: 8px;
}

.actions {
  display: flex;
  align-items: center;
  gap: 12px;
  flex-shrink: 0;
}

.action-btn {
  color: rgba(255, 255, 255, 0.9) !important;
  padding: 10px 18px;
  font-weight: 500;
  border-radius: var(--ct-radius-md);
}

.action-btn:hover {
  background: rgba(255, 255, 255, 0.1) !important;
  color: #ffffff !important;
}

.register-btn {
  background: rgba(255, 255, 255, 0.15);
  border: 1px solid rgba(255, 255, 255, 0.3);
  color: #ffffff;
  padding: 10px 22px;
  font-weight: 500;
  border-radius: var(--ct-radius-md);
  backdrop-filter: blur(10px);
  transition:
    transform var(--ct-duration-fast) var(--ct-ease-out),
    background-color var(--ct-duration-fast) ease,
    box-shadow var(--ct-duration-normal) ease;
}

.register-btn:hover {
  background: rgba(255, 255, 255, 0.22);
  transform: translateY(-1px);
  box-shadow: var(--ct-shadow-sm);
}

.action-icons {
  display: flex;
  align-items: center;
  gap: 8px;
}

.icon-btn {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  background: rgba(255, 255, 255, 0.08);
  color: rgba(255, 255, 255, 0.92) !important;
  transition: background-color var(--ct-duration-fast) ease;
}

.icon-btn:hover {
  background: rgba(255, 255, 255, 0.16) !important;
}

.msg-badge :deep(.el-badge__content) {
  font-size: 10px;
  height: 16px;
  min-width: 16px;
  line-height: 16px;
  padding: 0 4px;
  border: 2px solid rgba(139, 92, 246, 0.35);
  transform: translateY(-2px) translateX(2px);
}

.badge {
  --el-badge-font-size: 10px;
  --el-badge-padding: 0 4px;
  --el-badge-bg-color: #ef4444;
}

.user-btn {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 6px 12px 6px 6px;
  border-radius: 999px;
  background: rgba(255, 255, 255, 0.1);
  color: #fff !important;
  transition: background-color var(--ct-duration-fast) ease;
}

.user-btn:hover {
  background: rgba(255, 255, 255, 0.18) !important;
}

.user-avatar {
  width: 34px;
  height: 34px;
  border-radius: 50%;
  background: linear-gradient(135deg, #60a5fa 0%, #8b5cf6 100%);
  display: flex;
  align-items: center;
  justify-content: center;
  overflow: hidden;
  flex-shrink: 0;
}

.user-avatar-img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.avatar-icon {
  font-size: 17px;
  color: white;
}

.user-text {
  font-size: 14px;
  font-weight: 500;
  color: rgba(255, 255, 255, 0.95);
  max-width: 96px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.arrow-icon {
  font-size: 14px;
  color: rgba(255, 255, 255, 0.65);
}

.dropdown-icon {
  margin-right: 8px;
  font-size: 14px;
  width: 14px;
  height: 14px;
  vertical-align: -2px;
}

.main {
  flex: 1;
  padding: var(--ct-space-4);
}

.footer {
  background: linear-gradient(135deg, #0f172a 0%, #1e293b 100%);
  border-top: 1px solid rgba(255, 255, 255, 0.05);
  display: flex;
  align-items: center;
  justify-content: center;
}

.footer-content {
  display: flex;
  align-items: center;
  gap: 14px;
}

.footer-text {
  font-size: 13px;
  color: rgba(255, 255, 255, 0.6);
}

.footer-separator {
  color: rgba(255, 255, 255, 0.2);
}

.footer-tech {
  font-size: 12px;
  color: rgba(255, 255, 255, 0.4);
}

.trade-panel-head {
  margin-bottom: 12px;
}

.trade-panel-title {
  display: block;
  font-size: 15px;
  font-weight: 600;
  color: #1e293b;
}

.trade-panel-sub {
  font-size: 12px;
  color: #94a3b8;
}

.trade-panel-empty {
  padding: 24px 0;
  text-align: center;
  color: #94a3b8;
  font-size: 13px;
}

.trade-list {
  list-style: none;
  margin: 0;
  padding: 0;
  max-height: 320px;
  overflow-y: auto;
}

.trade-item {
  padding: 10px 0;
  border-bottom: 1px solid #f1f5f9;
  cursor: pointer;
  transition: background 0.15s;
}

.trade-item:hover {
  background: #f8fafc;
  margin: 0 -8px;
  padding-left: 8px;
  padding-right: 8px;
  border-radius: 8px;
}

.trade-item:last-child {
  border-bottom: none;
}

.trade-content {
  margin: 0 0 4px;
  font-size: 13px;
  color: #334155;
  line-height: 1.5;
}

.trade-meta {
  font-size: 11px;
  color: #94a3b8;
}
</style>
