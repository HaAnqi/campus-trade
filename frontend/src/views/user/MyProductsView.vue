<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { View, Delete } from '@element-plus/icons-vue'
import { getMyProducts, deleteProduct, type ProductItem } from '@/api/products'
import { resolveMediaUrl } from '@/utils/media'

const router = useRouter()
const products = ref<ProductItem[]>([])
const loading = ref(false)

const statusMap: Record<string, { label: string; type: 'info' | 'success' | 'warning' | 'danger' }> = {
  PendingReview: { label: '待审核', type: 'warning' },
  OnShelf: { label: '已上架', type: 'success' },
  OffShelf: { label: '已下架', type: 'info' },
  SoldOut: { label: '已售出', type: 'danger' },
}

async function loadProducts() {
  loading.value = true
  try {
    products.value = await getMyProducts()
  } catch (err) {
    console.error('加载商品失败', err)
  } finally {
    loading.value = false
  }
}

async function handleDelete(productId: number) {
  try {
    await ElMessageBox.confirm('确定主动下架该商品吗？下架后买家将无法搜索到。', '主动下架', { type: 'warning' })
    await deleteProduct(productId)
    ElMessage.success('商品已下架')
    await loadProducts()
  } catch {
    /* cancelled or failed */
  }
}

function goPublish() {
  router.push({ name: 'publish' })
}

onMounted(loadProducts)
</script>

<template>
  <el-card shadow="never">
    <div class="head">
      <h2 class="title">我发布的商品</h2>
      <el-button type="primary" @click="goPublish">发布新商品</el-button>
    </div>

    <div v-if="loading">
      <el-skeleton :rows="4" animated />
    </div>

    <el-table v-else-if="products.length > 0" :data="products">
      <el-table-column prop="productId" label="ID" width="70" />
      <el-table-column label="图片" width="100">
        <template #default="{ row }">
          <img v-if="row.mainImageUrl" :src="resolveMediaUrl(row.mainImageUrl)" class="thumb" alt="" />
          <span v-else class="no-img">无图</span>
        </template>
      </el-table-column>
      <el-table-column prop="title" label="标题" min-width="160" />
      <el-table-column label="价格" width="100">
        <template #default="{ row }">¥{{ row.price.toFixed(2) }}</template>
      </el-table-column>
      <el-table-column label="状态" width="100">
        <template #default="{ row }">
          <el-tag :type="statusMap[row.status]?.type ?? 'info'" size="small">
            {{ statusMap[row.status]?.label ?? row.status }}
          </el-tag>
        </template>
      </el-table-column>
      <el-table-column prop="views" label="浏览" width="80" />
      <el-table-column label="操作" width="200">
        <template #default="{ row }">
          <el-button size="small" class="action-view" @click="router.push({ name: 'product-detail', params: { id: row.productId } })">
            <el-icon><View /></el-icon>
            详情
          </el-button>
          <el-button
            v-if="row.status === 'OnShelf' || row.status === 'PendingReview'"
            size="small"
            type="danger"
            plain
            @click="handleDelete(row.productId)"
          >
            <el-icon><Delete /></el-icon>
            下架
          </el-button>
        </template>
      </el-table-column>
    </el-table>

    <el-empty v-else description="还没有发布商品">
      <el-button type="primary" @click="goPublish">去发布</el-button>
    </el-empty>
  </el-card>
</template>

<style scoped>
.head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16px;
}

.title {
  margin: 0;
  font-size: 18px;
}

.thumb {
  width: 60px;
  height: 60px;
  object-fit: cover;
  border-radius: 6px;
}

.no-img {
  font-size: 12px;
  color: #909399;
}

.action-view {
  border-color: #c7d2fe;
  color: #4338ca;
}

.action-view:hover {
  background: #eef2ff;
  border-color: #a5b4fc;
  color: #3730a3;
}
</style>
