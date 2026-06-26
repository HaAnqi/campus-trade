<script setup lang="ts">
import { computed, ref, onMounted } from 'vue'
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
  Service,
} from '@element-plus/icons-vue'
import { getPendingSupportTicketCount } from '@/api/support'

const route = useRoute()
const router = useRouter()
const pendingTickets = ref(0)

const active = computed(() => route.path)

const menuItems = [
  { path: '/admin', label: '控制台', icon: DataAnalysis },
  { path: '/admin/products', label: '商品审核', icon: Goods },
  { path: '/admin/orders', label: '订单管理', icon: List },
  { path: '/admin/support', label: '反馈申诉', icon: Service, badge: true },
  { path: '/admin/categories', label: '分类管理', icon: Grid },
  { path: '/admin/users', label: '用户管理', icon: User },
  { path: '/admin/notices', label: '公告管理', icon: Bell },
  { path: '/admin/banners', label: '轮播图管理', icon: Picture },
  { path: '/admin/settings', label: '系统设置', icon: Setting },
]

const pageTitle = computed(() => {
  const item = menuItems.find((m) => m.path === route.path)
  return item?.label ?? '管理后台'
})

async function loadPendingCount() {
  try {
    pendingTickets.value = await getPendingSupportTicketCount()
  } catch {
    pendingTickets.value = 0
  }
}

onMounted(loadPendingCount)
</script>

<template>
  <el-container class="admin">
    <el-aside width="232px" class="admin-aside">
      <div class="aside-brand">
        <div class="brand-logo">CT</div>
        <div>
          <div class="brand-title">管理后台</div>
          <div class="brand-sub">Campus Trade</div>
        </div>
      </div>
      <el-menu :default-active="active" router class="admin-menu">
        <el-menu-item v-for="item in menuItems" :key="item.path" :index="item.path">
          <el-icon><component :is="item.icon" /></el-icon>
          <span>{{ item.label }}</span>
          <el-badge
            v-if="item.badge && pendingTickets > 0"
            :value="pendingTickets"
            class="menu-badge"
          />
        </el-menu-item>
      </el-menu>
    </el-aside>
    <el-container class="admin-right">
      <el-header class="admin-header">
        <div>
          <span class="page-title">{{ pageTitle }}</span>
          <span class="page-sub">校园二手交易管理系统</span>
        </div>
        <el-button type="primary" plain @click="router.push({ name: 'home' })">返回前台</el-button>
      </el-header>
      <el-main class="admin-main">
        <div class="admin-content">
          <RouterView v-slot="{ Component }">
            <Transition name="route-fade" mode="out-in">
              <component :is="Component" :key="route.path" />
            </Transition>
          </RouterView>
        </div>
      </el-main>
    </el-container>
  </el-container>
</template>

<style scoped>
.admin {
  min-height: 100vh;
}

.admin-aside {
  background: linear-gradient(180deg, #0f172a 0%, #1e293b 100%);
  box-shadow: 2px 0 12px rgba(0, 0, 0, 0.08);
}

.aside-brand {
  display: flex;
  align-items: center;
  gap: 12px;
  height: 72px;
  padding: 0 20px;
  border-bottom: 1px solid rgba(255, 255, 255, 0.08);
}

.brand-logo {
  width: 40px;
  height: 40px;
  border-radius: 10px;
  background: linear-gradient(135deg, #4f46e5, #6366f1);
  color: #fff;
  font-weight: 800;
  font-size: 14px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.brand-title {
  color: #fff;
  font-weight: 600;
  font-size: 15px;
}

.brand-sub {
  color: rgba(255, 255, 255, 0.45);
  font-size: 11px;
}

.admin-menu {
  border-right: none;
  background: transparent;
  padding: 8px;
}

.admin-menu :deep(.el-menu-item) {
  height: 44px;
  margin-bottom: 4px;
  border-radius: 8px;
  color: rgba(255, 255, 255, 0.72);
}

.admin-menu :deep(.el-menu-item.is-active) {
  background: linear-gradient(135deg, #6366f1, #8b5cf6) !important;
  color: #fff;
}

.admin-menu :deep(.el-menu-item:hover) {
  background: rgba(255, 255, 255, 0.08);
}

.menu-badge {
  margin-left: auto;
}

.menu-badge :deep(.el-badge__content) {
  border: none;
}

.admin-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  background: #fff;
  border-bottom: 1px solid #e2e8f0;
  height: 64px;
  padding: 0 28px;
}

.page-title {
  display: block;
  font-weight: 600;
  font-size: 18px;
  color: #1e293b;
}

.page-sub {
  font-size: 12px;
  color: #94a3b8;
}

.admin-main {
  background: #f1f5f9;
  padding: 20px 28px;
}

.admin-content {
  min-height: calc(100vh - 104px);
}

.admin-content :deep(.el-card) {
  border-radius: 12px;
  border: 1px solid #e2e8f0;
}
</style>
