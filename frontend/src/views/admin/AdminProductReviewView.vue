<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Clock, Refresh } from '@element-plus/icons-vue'
import { http } from '@/api/http'
import { formatApiDateTime } from '@/utils/date'

interface ProductItem {
  productId: number
  title: string
  description: string
  price: number
  condition: string
  sellerName: string
  sellerStudentId: string
  mainImageUrl?: string
  createdAt: string
  status: string
}

const products = ref<ProductItem[]>([])
const loading = ref(false)
const statusFilter = ref('pending')

function errorMessage(err: unknown, fallback: string) {
  return err instanceof Error ? err.message : fallback
}

const statusOptions = [
  { label: '待审核', value: 'pending' },
  { label: '已通过', value: 'approved' },
  { label: '已拒绝', value: 'rejected' },
  { label: '全部', value: 'all' }
]

async function loadProducts() {
  loading.value = true
  try {
    const url = statusFilter.value === 'pending' 
      ? '/admin/products/pending' 
      : `/admin/products?status=${statusFilter.value}`
    const res = await http.get(url)
    products.value = res.data
  } catch (err: unknown) {
    ElMessage.error(errorMessage(err, '加载失败'))
  } finally {
    loading.value = false
  }
}

async function handleReview(productId: number, approve: boolean) {
  try {
    await http.post(`/admin/products/${productId}/review`, { approve })
    ElMessage.success(approve ? '审核通过' : '审核拒绝')
    products.value = products.value.filter(p => p.productId !== productId)
  } catch (err: unknown) {
    ElMessage.error(errorMessage(err, '操作失败'))
  }
}

async function approveAll() {
  if (products.value.length === 0) {
    ElMessage.info('没有待审核的商品')
    return
  }
  try {
    await http.post('/admin/products/approve-all')
    ElMessage.success('全部审核通过')
    products.value = []
  } catch (err: unknown) {
    ElMessage.error(errorMessage(err, '操作失败'))
  }
}

onMounted(loadProducts)
</script>

<template>
  <div class="ct-page">
    <el-card shadow="never">
      <div class="card-header admin-page-header">
        <h2 class="title">商品审核</h2>
        <div class="header-actions">
          <el-select 
            v-model="statusFilter" 
            :options="statusOptions" 
            placeholder="选择状态"
            class="status-select"
            @change="loadProducts"
          />
          <el-button type="primary" @click="approveAll" :disabled="products.length === 0" v-if="statusFilter === 'pending'">
            全部通过
          </el-button>
          <el-button @click="loadProducts" :loading="loading">
            <el-icon><Refresh /></el-icon>
            刷新
          </el-button>
        </div>
      </div>

      <div v-if="loading" class="loading">
        <el-skeleton animated :rows="5" />
      </div>

      <div v-else-if="products.length === 0" class="empty-state">
        <Clock class="empty-icon" />
        <p>暂无待审核商品</p>
      </div>

      <el-table v-else :data="products" border>
        <el-table-column prop="productId" label="ID" width="80" />
        <el-table-column label="商品图片" width="120">
          <template #default="scope">
            <img 
              v-if="scope.row.mainImageUrl" 
              :src="scope.row.mainImageUrl" 
              class="product-image"
              alt="商品图片"
            />
            <span v-else class="no-image">暂无图片</span>
          </template>
        </el-table-column>
        <el-table-column prop="title" label="商品标题" />
        <el-table-column prop="price" label="价格" width="100">
          <template #default="scope">
            ¥{{ scope.row.price.toFixed(2) }}
          </template>
        </el-table-column>
        <el-table-column prop="condition" label="新旧程度" width="120" />
        <el-table-column prop="sellerName" label="卖家" width="120" />
        <el-table-column label="发布时间" width="160">
          <template #default="scope">
            {{ formatApiDateTime(scope.row.createdAt) }}
          </template>
        </el-table-column>
        <el-table-column label="操作" width="160">
          <template #default="scope">
            <el-button 
              type="success" 
              size="small" 
              icon="Check"
              @click="handleReview(scope.row.productId, true)"
            >
              通过
            </el-button>
            <el-button 
              type="danger" 
              size="small" 
              icon="X"
              @click="handleReview(scope.row.productId, false)"
            >
              拒绝
            </el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>
  </div>
</template>

<style scoped>
.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 16px;
}

.title {
  margin: 0;
  font-size: 18px;
}

.header-actions {
  display: flex;
  gap: 12px;
  align-items: center;
}

.status-select {
  width: 120px;
}

.loading {
  padding: 20px;
}

.empty-state {
  text-align: center;
  padding: 60px 20px;
  color: #909399;
}

.empty-icon {
  font-size: 48px;
  margin-bottom: 16px;
  color: #dcdfe6;
}

.product-image {
  width: 80px;
  height: 80px;
  object-fit: cover;
  border-radius: 8px;
}

.no-image {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 80px;
  height: 80px;
  background: #f5f7fa;
  border-radius: 8px;
  font-size: 12px;
  color: #909399;
}
</style>
