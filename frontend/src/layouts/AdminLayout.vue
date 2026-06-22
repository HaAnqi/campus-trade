<script setup lang="ts">
import { computed } from 'vue'
import { RouterView, useRoute, useRouter } from 'vue-router'
import {
  DataAnalysis,
  Grid,
  User,
  Goods,
  List,
  Bell,
  Picture,
  Setting,
} from '@element-plus/icons-vue'

const route = useRoute()
const router = useRouter()

const active = computed(() => route.path)

const menuItems = [
  { path: '/admin', label: '控制台', icon: DataAnalysis },
  { path: '/admin/products', label: '商品审核', icon: Goods },
  { path: '/admin/orders', label: '订单管理', icon: List },
  { path: '/admin/categories', label: '分类管理', icon: Grid },
  { path: '/admin/users', label: '用户管理', icon: User },
  { path: '/admin/notices', label: '公告管理', icon: Bell },
  { path: '/admin/banners', label: '轮播图管理', icon: Picture },
  { path: '/admin/settings', label: '系统设置', icon: Setting },
]
</script>

<template>
  <el-container class="admin">
    <el-aside width="220px" class="admin-aside">
      <div class="aside-title">
        <el-icon><DataAnalysis /></el-icon>
        <span>管理后台</span>
      </div>
      <el-menu :default-active="active" router class="admin-menu">
        <el-menu-item v-for="item in menuItems" :key="item.path" :index="item.path">
          <el-icon><component :is="item.icon" /></el-icon>
          <span>{{ item.label }}</span>
        </el-menu-item>
      </el-menu>
    </el-aside>
    <el-container>
      <el-header class="admin-header">
        <span class="page-title">校园二手交易管理系统</span>
        <el-button link type="primary" @click="router.push({ name: 'home' })">返回前台</el-button>
      </el-header>
      <el-main class="admin-main">
        <RouterView />
      </el-main>
    </el-container>
  </el-container>
</template>

<style scoped>
.admin {
  min-height: 100vh;
}

.admin-aside {
  background: #001529;
}

.aside-title {
  display: flex;
  align-items: center;
  gap: 8px;
  height: 60px;
  padding: 0 20px;
  color: #fff;
  font-weight: 600;
  font-size: 16px;
}

.admin-menu {
  border-right: none;
  background: #001529;
}

.admin-menu :deep(.el-menu-item) {
  color: rgba(255, 255, 255, 0.75);
}

.admin-menu :deep(.el-menu-item.is-active) {
  background: #1890ff !important;
  color: #fff;
}

.admin-menu :deep(.el-menu-item:hover) {
  background: rgba(255, 255, 255, 0.08);
}

.admin-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  background: #fff;
  border-bottom: 1px solid #f0f0f0;
}

.page-title {
  font-weight: 500;
  color: #303133;
}

.admin-main {
  background: #f5f7fa;
}
</style>
