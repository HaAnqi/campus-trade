<script setup lang="ts">
import { computed, ref } from 'vue'
import { useRoute, useRouter, RouterView } from 'vue-router'
import { House, Goods, Plus, User, List, Message, Bell, ArrowDown } from '@element-plus/icons-vue'

const route = useRoute()
const router = useRouter()

const authed = computed(() => !!localStorage.getItem('access_token'))
const showDropdown = ref(false)

function logout() {
  localStorage.removeItem('access_token')
  localStorage.removeItem('auth_user')
  router.push({ name: 'login' })
}

const active = computed(() => {
  const p = route.path
  if (p.startsWith('/products')) return '/products'
  if (p.startsWith('/orders')) return '/orders'
  if (p.startsWith('/publish')) return '/publish'
  if (p.startsWith('/profile')) return '/profile'
  return p === '/' ? '/' : p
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
        <el-menu-item v-if="authed" index="/publish">
          <el-icon class="nav-icon"><Plus /></el-icon>
          <span>发布商品</span>
        </el-menu-item>
        <el-menu-item v-if="authed" index="/orders">
          <el-icon class="nav-icon"><List /></el-icon>
          <span>我的订单</span>
        </el-menu-item>
      </el-menu>
      <div class="actions">
        <template v-if="!authed">
          <el-button type="text" class="action-btn" @click="router.push({ name: 'login' })">登录</el-button>
          <el-button class="register-btn" @click="router.push({ name: 'register' })">注册</el-button>
        </template>
        <template v-else>
          <div class="action-icons">
            <el-button
              type="text"
              class="icon-btn"
              @click="router.push({ name: 'profile-messages' })"
            >
              <Message class="icon" />
              <el-badge :value="2" class="badge" />
            </el-button>
            <el-button type="text" class="icon-btn">
              <Bell class="icon" />
            </el-button>
            <el-dropdown trigger="click" @visible-change="showDropdown = $event">
              <el-button type="text" class="user-btn">
                <div class="user-avatar">
                  <User class="avatar-icon" />
                </div>
                <span class="user-text">个人中心</span>
                <el-icon class="arrow-icon"><ArrowDown /></el-icon>
              </el-button>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item @click="router.push({ name: 'profile' })">
                    <User class="dropdown-icon" />
                    <span>个人信息</span>
                  </el-dropdown-item>
                  <el-dropdown-item @click="router.push({ name: 'profile-messages' })">
                    <Message class="dropdown-icon" />
                    <span>私信</span>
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
      <RouterView />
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
  color: rgba(255, 255, 255, 0.85);
  padding: 10px 22px;
  font-weight: 500;
  border-radius: 20px;
  transition: all 0.3s ease;
}

.action-btn:hover {
  background: rgba(255, 255, 255, 0.1);
  color: #ffffff;
}

.register-btn {
  background: rgba(255, 255, 255, 0.15);
  border: 1px solid rgba(255, 255, 255, 0.3);
  color: #ffffff;
  padding: 10px 24px;
  font-weight: 500;
  border-radius: 20px;
  backdrop-filter: blur(10px);
  transition: all 0.3s ease;
}

.register-btn:hover {
  background: rgba(255, 255, 255, 0.25);
  transform: translateY(-2px);
  box-shadow: 0 4px 15px rgba(0, 0, 0, 0.2);
}

.action-icons {
  display: flex;
  align-items: center;
  gap: 8px;
}

.icon-btn {
  width: 42px;
  height: 42px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  transition: all 0.3s ease;
  background: rgba(255, 255, 255, 0.08);
}

.icon-btn:hover {
  background: rgba(255, 255, 255, 0.15);
}

.icon-btn .icon {
  font-size: 19px;
  color: rgba(255, 255, 255, 0.9);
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
  padding: 8px 14px;
  border-radius: 25px;
  background: rgba(255, 255, 255, 0.1);
  transition: all 0.3s ease;
}

.user-btn:hover {
  background: rgba(255, 255, 255, 0.2);
}

.user-avatar {
  width: 36px;
  height: 36px;
  border-radius: 50%;
  background: linear-gradient(135deg, #60a5fa 0%, #3b82f6 100%);
  display: flex;
  align-items: center;
  justify-content: center;
}

.avatar-icon {
  font-size: 18px;
  color: white;
}

.user-text {
  font-size: 14px;
  font-weight: 500;
  color: rgba(255, 255, 255, 0.95);
}

.arrow-icon {
  font-size: 14px;
  color: rgba(255, 255, 255, 0.6);
}

.dropdown-icon {
  font-size: 14px;
  margin-right: 8px;
}

.main {
  flex: 1;
  padding: 24px;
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
</style>
