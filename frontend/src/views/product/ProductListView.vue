<script setup lang="ts">
import { computed, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'

const route = useRoute()
const router = useRouter()

const page = ref(1)
const pageSize = ref(12)
const sort = ref<'time' | 'price' | 'hot'>('hot')

const q = computed(() => (route.query.q as string) || '')
const categoryId = computed(() => (route.query.categoryId as string) || '')

/** 前端演示数据，对接 GET /api/products 后删除 */
const demoProducts = ref([
  { productId: 1, title: '高等数学教材（示例）', price: 18.0, status: '已上架' as const },
  { productId: 2, title: '蓝牙耳机（示例）', price: 89.0, status: '已上架' as const },
  { productId: 3, title: '台灯（示例）', price: 25.0, status: '已上架' as const },
])

function applyFilters() {
  router.push({
    name: 'products',
    query: {
      ...route.query,
      page: String(page.value),
      sort: sort.value,
    },
  })
}
</script>

<template>
  <div class="ct-page">
    <el-card shadow="never" class="toolbar">
      <div class="row">
        <span class="label">关键字</span>
        <el-tag v-if="q" type="info">{{ q }}</el-tag>
        <el-tag v-else type="info" effect="plain">全部</el-tag>
        <span v-if="categoryId" class="label">分类 ID</span>
        <el-tag v-if="categoryId" type="warning">{{ categoryId }}</el-tag>
      </div>
      <div class="row">
        <span class="label">排序</span>
        <el-select v-model="sort" style="width: 160px" @change="applyFilters">
          <el-option label="热度（PRD）" value="hot" />
          <el-option label="时间" value="time" />
          <el-option label="价格" value="price" />
        </el-select>
        <el-pagination
          v-model:current-page="page"
          v-model:page-size="pageSize"
          layout="total, prev, pager, next"
          :total="demoProducts.length"
          @current-change="applyFilters"
        />
      </div>
    </el-card>

    <el-alert
      class="demo-tip"
      type="info"
      :closable="false"
      show-icon
      title="当前为前端示例卡片；联调后由接口返回分页数据并驱动排序/筛选。"
    />

    <el-row :gutter="16" class="grid">
      <el-col v-for="p in demoProducts" :key="p.productId" :xs="24" :sm="12" :md="8" :lg="6">
        <el-card
          class="card"
          shadow="hover"
          @click="router.push({ name: 'product-detail', params: { id: String(p.productId) } })"
        >
          <div class="ph">{{ p.title.slice(0, 1) }}</div>
          <div class="card-title">{{ p.title }}</div>
          <div class="card-meta">
            <span class="price">¥{{ p.price.toFixed(2) }}</span>
            <el-tag size="small">{{ p.status }}</el-tag>
          </div>
        </el-card>
      </el-col>
    </el-row>
  </div>
</template>

<style scoped>
.toolbar {
  margin-bottom: 16px;
}

.row {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 12px;
  margin-bottom: 8px;
}

.label {
  font-size: 12px;
  color: #909399;
}

.demo-tip {
  margin-bottom: 16px;
}

.grid {
  margin-bottom: 24px;
}

.card {
  margin-bottom: 16px;
  cursor: pointer;
}

.ph {
  height: 120px;
  background: linear-gradient(135deg, #e6f4ff, #f5f5f5);
  border-radius: 6px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 36px;
  color: #1890ff;
  margin-bottom: 10px;
}

.card-title {
  font-weight: 600;
  margin-bottom: 8px;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.card-meta {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.price {
  color: #f56c6c;
  font-weight: 600;
}
</style>
