<script setup lang="ts">
import { computed, ref, onMounted, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { View, Search } from '@element-plus/icons-vue'
import { getHotProducts, getCategories, type ProductItem } from '@/api/products'
import { ElMessage } from 'element-plus'

const route = useRoute()
const router = useRouter()

const page = ref(1)
const pageSize = ref(12)
const sort = ref<'time' | 'price' | 'price_desc' | 'hot'>('hot')
const products = ref<ProductItem[]>([])
const total = ref(0)
const loading = ref(false)
const categories = ref<{ categoryId: number; name: string }[]>([])

const searchQuery = ref('')
const selectedCategory = ref<number | undefined>(undefined)
const minPrice = ref<number | undefined>(undefined)
const maxPrice = ref<number | undefined>(undefined)
const selectedCondition = ref<string | undefined>(undefined)

const conditions = [
  { label: '全新', value: '全新' },
  { label: '几乎全新', value: '几乎全新' },
  { label: '轻微使用', value: '轻微使用' },
  { label: '使用已久', value: '使用已久' },
  { label: '可接受', value: '可接受' },
]

const q = computed(() => (route.query.q as string) || '')
const categoryId = computed(() => route.query.categoryId ? Number(route.query.categoryId) : undefined)

async function loadCategories() {
  try {
    categories.value = await getCategories()
  } catch (err) {
    console.error('加载分类失败', err)
  }
}

async function loadProducts() {
  loading.value = true
  try {
    const params: Record<string, any> = {
      page: page.value,
      pageSize: pageSize.value,
      sort: sort.value,
    }
    if (searchQuery.value) params.q = searchQuery.value
    if (selectedCategory.value) params.categoryId = selectedCategory.value
    if (minPrice.value !== undefined) params.minPrice = minPrice.value
    if (maxPrice.value !== undefined) params.maxPrice = maxPrice.value
    if (selectedCondition.value) params.condition = selectedCondition.value

    const res = await getHotProducts(params)
    products.value = res.items
    total.value = res.total
  } catch (err) {
    console.error('加载商品失败', err)
    ElMessage.error('加载商品失败')
  } finally {
    loading.value = false
  }
}

function handleSearch() {
  page.value = 1
  loadProducts()
}

function handleReset() {
  searchQuery.value = ''
  selectedCategory.value = undefined
  minPrice.value = undefined
  maxPrice.value = undefined
  selectedCondition.value = undefined
  sort.value = 'hot'
  page.value = 1
  loadProducts()
}

function handleFilterChange() {
  page.value = 1
  loadProducts()
}

function goDetail(id: number) {
  router.push({ name: 'product-detail', params: { id: String(id) } })
}

watch([q, categoryId], () => {
  if (categoryId.value) selectedCategory.value = categoryId.value
  page.value = 1
  loadProducts()
})

onMounted(() => {
  loadCategories()
  if (categoryId.value) selectedCategory.value = categoryId.value
  loadProducts()
})
</script>

<template>
  <div class="ct-page">
    <el-card shadow="never" class="filter-card">
      <div class="filter-header">
        <span class="filter-title">商品筛选</span>
      </div>
      <div class="filter-body">
        <el-input
          v-model="searchQuery"
          placeholder="搜索商品名称或描述..."
          clearable
          style="width: 260px"
          @keyup.enter="handleSearch"
        >
          <template #append>
            <el-button :icon="Search" @click="handleSearch" />
          </template>
        </el-input>

        <el-select
          v-model="selectedCategory"
          placeholder="全部分类"
          clearable
          style="width: 160px"
          @change="handleFilterChange"
        >
          <el-option
            v-for="c in categories"
            :key="c.categoryId"
            :label="c.name"
            :value="c.categoryId"
          />
        </el-select>

        <el-select
          v-model="selectedCondition"
          placeholder="新旧程度"
          clearable
          style="width: 140px"
          @change="handleFilterChange"
        >
          <el-option
            v-for="c in conditions"
            :key="c.value"
            :label="c.label"
            :value="c.value"
          />
        </el-select>
      </div>

      <div class="filter-body">
        <span class="filter-label">价格区间</span>
        <el-input-number
          v-model="minPrice"
          :min="0"
          :precision="2"
          placeholder="最低价"
          style="width: 130px"
          controls-position="right"
          @change="handleFilterChange"
        />
        <span class="price-separator">-</span>
        <el-input-number
          v-model="maxPrice"
          :min="0"
          :precision="2"
          placeholder="最高价"
          style="width: 130px"
          controls-position="right"
          @change="handleFilterChange"
        />

        <span class="filter-label" style="margin-left: 16px">排序</span>
        <el-select v-model="sort" style="width: 140px" @change="handleFilterChange">
          <el-option label="热度优先" value="hot" />
          <el-option label="最新发布" value="time" />
          <el-option label="价格升序" value="price" />
          <el-option label="价格降序" value="price_desc" />
        </el-select>

        <el-button @click="handleReset">重置</el-button>
      </div>
    </el-card>

    <div class="result-info" v-if="!loading && total > 0">
      共找到 <span class="highlight">{{ total }}</span> 件商品
    </div>

    <el-card shadow="never" class="toolbar" v-if="q || selectedCategory">
      <div class="row">
        <span class="label">关键字</span>
        <el-tag v-if="q" type="info" closable @close="() => { router.push({ name: 'products' }) }">{{ q }}</el-tag>
        <el-tag v-else type="info" effect="plain">全部</el-tag>
        <span v-if="selectedCategory" class="label">分类</span>
        <el-tag v-if="selectedCategory" type="warning" closable @close="selectedCategory = undefined; handleFilterChange()">
          {{ categories.find(c => c.categoryId === selectedCategory)?.name }}
        </el-tag>
      </div>
    </el-card>

    <div v-if="loading" class="skeleton-grid">
      <el-card v-for="i in 8" :key="i" class="skeleton-card" shadow="never">
        <el-skeleton animated>
          <template #template>
            <el-skeleton-item variant="image" style="width: 100%; height: 160px" />
            <div style="padding: 14px">
              <el-skeleton-item variant="h3" style="width: 80%" />
              <div style="display: flex; justify-content: space-between; margin-top: 16px">
                <el-skeleton-item variant="text" style="width: 40%" />
                <el-skeleton-item variant="text" style="width: 20%" />
              </div>
            </div>
          </template>
        </el-skeleton>
      </el-card>
    </div>

    <div v-else-if="products.length === 0" class="empty-container">
      <el-empty description="暂无商品">
        <el-button type="primary" @click="router.push({ name: 'publish' })">
          发布商品
        </el-button>
      </el-empty>
    </div>

    <el-row v-else :gutter="16" class="grid">
      <el-col v-for="p in products" :key="p.productId" :xs="24" :sm="12" :md="8" :lg="6">
        <el-card class="card card-hover" shadow="hover" @click="goDetail(p.productId)">
          <div class="card-image">
            <img v-if="p.mainImageUrl" :src="p.mainImageUrl" :alt="p.title" />
            <div v-else class="no-image">
              <span>{{ p.title.slice(0, 1) }}</span>
            </div>
          </div>
          <div class="card-content">
            <h3 class="card-title">{{ p.title }}</h3>
            <div class="card-meta">
              <span class="price">¥{{ p.price.toFixed(2) }}</span>
              <span class="views">
                <el-icon><View /></el-icon>
                {{ p.views }}
              </span>
            </div>
            <div class="card-tags">
              <el-tag v-if="p.condition" size="small" type="info">{{ p.condition }}</el-tag>
              <el-tag size="small" :type="p.status === 'OnShelf' ? 'success' : 'info'">
                {{ p.status === 'OnShelf' ? '在售' : p.status }}
              </el-tag>
            </div>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <div v-if="total > pageSize && !loading" class="pagination-wrapper">
      <el-pagination
        v-model:current-page="page"
        v-model:page-size="pageSize"
        :page-sizes="[12, 24, 48]"
        layout="total, sizes, prev, pager, next"
        :total="total"
        @current-change="loadProducts"
        @size-change="() => { page = 1; loadProducts() }"
      />
    </div>
  </div>
</template>

<style scoped>
.filter-card {
  margin-bottom: 16px;
  border-radius: var(--ct-radius-lg);
}

.filter-header {
  margin-bottom: 12px;
}

.filter-title {
  font-size: 15px;
  font-weight: 600;
  color: var(--ct-text-primary);
}

.filter-body {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 12px;
  margin-bottom: 12px;
}

.filter-body:last-child {
  margin-bottom: 0;
}

.filter-label {
  font-size: 13px;
  color: var(--ct-text-secondary);
  white-space: nowrap;
}

.price-separator {
  color: var(--ct-text-secondary);
}

.result-info {
  margin-bottom: 12px;
  font-size: 14px;
  color: var(--ct-text-secondary);
}

.highlight {
  color: var(--ct-primary);
  font-weight: 600;
}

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

.row:last-child {
  margin-bottom: 0;
}

.label {
  font-size: 12px;
  color: var(--ct-text-secondary);
}

.skeleton-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(250px, 1fr));
  gap: 16px;
}

.skeleton-card {
  border-radius: var(--ct-radius-lg);
}

.empty-container {
  padding: 60px 0;
}

.grid {
  margin-bottom: 24px;
}

.card {
  margin-bottom: 16px;
  cursor: pointer;
  border-radius: var(--ct-radius-lg);
  overflow: hidden;
}

.card-image {
  width: 100%;
  height: 160px;
  overflow: hidden;
  background: linear-gradient(135deg, #f0f7ff 0%, #fdf2f8 100%);
}

.card-image img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  transition: transform 0.3s ease;
}

.card:hover .card-image img {
  transform: scale(1.05);
}

.no-image {
  width: 100%;
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 48px;
  font-weight: 600;
  color: var(--ct-primary);
}

.card-content {
  padding: 12px 0 0;
}

.card-title {
  font-size: 15px;
  font-weight: 500;
  margin-bottom: 8px;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
  line-height: 1.4;
  color: var(--ct-text-primary);
}

.card-meta {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 8px;
}

.price {
  font-size: 18px;
  font-weight: 600;
  color: #ef4444;
}

.views {
  display: flex;
  align-items: center;
  gap: 4px;
  font-size: 12px;
  color: var(--ct-text-secondary);
}

.card-tags {
  display: flex;
  gap: 6px;
  flex-wrap: wrap;
}

.pagination-wrapper {
  display: flex;
  justify-content: center;
  padding: 20px 0;
}
</style>
