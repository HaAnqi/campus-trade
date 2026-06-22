<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { User, ShoppingBag, Goods, List } from '@element-plus/icons-vue'
import { getDashboard } from '@/api/admin'

const stats = ref({
  userCount: 0,
  pendingProducts: 0,
  pendingOrders: 0,
  productCount: 0,
})

const loading = ref(true)

async function loadStats() {
  try {
    stats.value = await getDashboard()
  } catch (err) {
    console.error('加载统计数据失败', err)
  } finally {
    loading.value = false
  }
}

onMounted(loadStats)
</script>

<template>
  <div class="ct-page">
    <div v-if="loading">
      <el-skeleton animated />
    </div>
    <el-row v-else :gutter="16">
        <el-col :xs="24" :sm="12" :md="6">
          <el-card shadow="hover" class="stat-card">
            <div class="stat-icon user-icon">
              <User />
            </div>
            <div class="stat-info">
              <div class="stat-label">用户总数</div>
              <div class="stat-value">{{ stats.userCount }}</div>
            </div>
          </el-card>
        </el-col>
        <el-col :xs="24" :sm="12" :md="6">
          <el-card shadow="hover" class="stat-card">
            <div class="stat-icon pending-icon">
              <List />
            </div>
            <div class="stat-info">
              <div class="stat-label">待审核商品</div>
              <div class="stat-value">{{ stats.pendingProducts }}</div>
            </div>
          </el-card>
        </el-col>
        <el-col :xs="24" :sm="12" :md="6">
          <el-card shadow="hover" class="stat-card">
            <div class="stat-icon order-icon">
              <ShoppingBag />
            </div>
            <div class="stat-info">
              <div class="stat-label">待处理订单</div>
              <div class="stat-value">{{ stats.pendingOrders }}</div>
            </div>
          </el-card>
        </el-col>
        <el-col :xs="24" :sm="12" :md="6">
          <el-card shadow="hover" class="stat-card">
            <div class="stat-icon product-icon">
              <Goods />
            </div>
            <div class="stat-info">
              <div class="stat-label">商品总数</div>
              <div class="stat-value">{{ stats.productCount }}</div>
            </div>
          </el-card>
        </el-col>
      </el-row>

      <el-card class="mt" shadow="never">
        <h3 class="card-title">快捷操作</h3>
        <div class="quick-actions">
          <el-button type="primary" @click="$router.push('/admin/products')">
            商品审核
          </el-button>
          <el-button type="primary" @click="$router.push('/admin/orders')">
            订单管理
          </el-button>
          <el-button type="primary" @click="$router.push('/admin/categories')">
            分类管理
          </el-button>
          <el-button type="success" @click="$router.push('/admin/users')">
            用户管理
          </el-button>
          <el-button type="warning" @click="$router.push('/admin/notices')">
            公告管理
          </el-button>
          <el-button type="info" @click="$router.push('/admin/banners')">
            轮播图管理
          </el-button>
        </div>
      </el-card>
  </div>
</template>

<style scoped>
.stat-card {
  display: flex;
  align-items: center;
  gap: 16px;
}

.stat-icon {
  width: 50px;
  height: 50px;
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 24px;
  color: #fff;
}

.user-icon {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
}

.pending-icon {
  background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
}

.order-icon {
  background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
}

.product-icon {
  background: linear-gradient(135deg, #43e97b 0%, #38f9d7 100%);
}

.stat-info {
  flex: 1;
}

.stat-label {
  font-size: 12px;
  color: #909399;
}

.stat-value {
  margin-top: 4px;
  font-size: 24px;
  font-weight: 600;
  color: #303133;
}

.card-title {
  margin: 0 0 16px;
  font-size: 16px;
  font-weight: 600;
}

.quick-actions {
  display: flex;
  flex-wrap: wrap;
  gap: 12px;
}

.mt {
  margin-top: 16px;
}
</style>