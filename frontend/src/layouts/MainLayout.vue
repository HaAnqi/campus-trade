<script setup lang="ts">
import { computed } from 'vue'
import { useRoute, useRouter, RouterView } from 'vue-router'
import { House, Goods, Plus, User, List } from '@element-plus/icons-vue'

const route = useRoute()
const router = useRouter()

const authed = computed(() => !!localStorage.getItem('access_token'))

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
    <el-header class="header" height="56px">
      <div class="brand" @click="router.push({ name: 'home' })">
        <span class="brand-title">校园二手</span>
        <span class="brand-sub">交易系统</span>
      </div>
      <el-menu
        class="nav"
        mode="horizontal"
        :ellipsis="false"
        :default-active="active"
        router
        background-color="transparent"
        text-color="#303133"
        active-text-color="#1890ff"
      >
        <el-menu-item index="/">
          <el-icon><House /></el-icon>
          <span>首页</span>
        </el-menu-item>
        <el-menu-item index="/products">
          <el-icon><Goods /></el-icon>
          <span>商品</span>
        </el-menu-item>
        <el-menu-item v-if="authed" index="/publish">
          <el-icon><Plus /></el-icon>
          <span>发布商品</span>
        </el-menu-item>
        <el-menu-item v-if="authed" index="/orders">
          <el-icon><List /></el-icon>
          <span>我的订单</span>
        </el-menu-item>
        <el-menu-item v-if="authed" index="/profile">
          <el-icon><User /></el-icon>
          <span>个人中心</span>
        </el-menu-item>
      </el-menu>
      <div class="actions">
        <template v-if="!authed">
          <el-button type="primary" link @click="router.push({ name: 'login' })">登录</el-button>
          <el-button type="primary" @click="router.push({ name: 'register' })">注册</el-button>
        </template>
        <template v-else>
          <el-button type="danger" link @click="logout">退出</el-button>
        </template>
      </div>
    </el-header>
    <el-main class="main">
      <RouterView />
    </el-main>
    <el-footer class="footer" height="48px">校园二手交易管理系统 · 前端（Vue 3）</el-footer>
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
  gap: 16px;
  background: #fff;
  border-bottom: 1px solid #ebeef5;
  padding: 0 20px;
}

.brand {
  display: flex;
  align-items: baseline;
  gap: 6px;
  cursor: pointer;
  flex-shrink: 0;
}

.brand-title {
  font-size: 18px;
  font-weight: 600;
  color: #1890ff;
}

.brand-sub {
  font-size: 12px;
  color: #909399;
}

.nav {
  flex: 1;
  border-bottom: none !important;
}

.actions {
  display: flex;
  align-items: center;
  gap: 8px;
  flex-shrink: 0;
}

.main {
  flex: 1;
  padding: 0;
}

.footer {
  text-align: center;
  color: #909399;
  font-size: 12px;
  border-top: 1px solid #ebeef5;
  background: #fff;
}
</style>
