<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { Delete, View } from '@element-plus/icons-vue'
import { getMyFavorites, toggleFavorite, type FavoriteItem } from '@/api/favorites'

const router = useRouter()
const favorites = ref<FavoriteItem[]>([])
const total = ref(0)
const page = ref(1)
const pageSize = ref(12)
const loading = ref(false)

async function loadFavorites() {
  loading.value = true
  try {
    const res = await getMyFavorites(page.value, pageSize.value)
    favorites.value = res.items
    total.value = res.total
  } catch (err) {
    console.error('加载收藏失败', err)
  } finally {
    loading.value = false
  }
}

async function handleRemove(productId: number) {
  try {
    await toggleFavorite(productId)
    await loadFavorites()
  } catch (err) {
    console.error('取消收藏失败', err)
  }
}

function goDetail(productId: number) {
  router.push({ name: 'product-detail', params: { id: productId } })
}

function handlePageChange(val: number) {
  page.value = val
  loadFavorites()
}

onMounted(loadFavorites)
</script>

<template>
  <div class="favorites-page">
    <el-card shadow="never">
      <template #header>
        <div class="card-header">
          <span class="title">我的收藏</span>
          <span class="count">共 {{ total }} 件</span>
        </div>
      </template>

      <div v-if="loading" class="loading-container">
        <el-skeleton :rows="4" animated />
      </div>

      <div v-else-if="favorites.length === 0" class="empty-container">
        <el-empty description="暂无收藏商品">
          <el-button type="primary" @click="router.push({ name: 'products' })">
            去逛逛
          </el-button>
        </el-empty>
      </div>

      <div v-else class="favorites-grid">
        <div v-for="item in favorites" :key="item.productId" class="favorite-card">
          <div class="card-image" @click="goDetail(item.productId)">
            <img v-if="item.mainImageUrl" :src="item.mainImageUrl" :alt="item.title" />
            <div v-else class="no-image">暂无图片</div>
          </div>
          <div class="card-content">
            <h3 class="card-title" @click="goDetail(item.productId)">{{ item.title }}</h3>
            <div class="card-info">
              <span class="price">¥{{ item.price.toFixed(2) }}</span>
              <span class="views">
                <el-icon><View /></el-icon>
                {{ item.favoritesCount }} 人收藏
              </span>
            </div>
            <div class="card-actions">
              <el-button type="primary" size="small" @click="goDetail(item.productId)">
                查看详情
              </el-button>
              <el-button type="danger" size="small" :icon="Delete" @click="handleRemove(item.productId)">
                取消收藏
              </el-button>
            </div>
          </div>
        </div>
      </div>

      <div v-if="total > pageSize" class="pagination">
        <el-pagination
          v-model:current-page="page"
          :page-size="pageSize"
          :total="total"
          layout="prev, pager, next"
          @current-change="handlePageChange"
        />
      </div>
    </el-card>
  </div>
</template>

<style scoped>
.favorites-page {
  padding: 20px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.title {
  font-size: 18px;
  font-weight: 600;
  color: var(--ct-text-primary);
}

.count {
  font-size: 14px;
  color: var(--ct-text-secondary);
}

.loading-container,
.empty-container {
  padding: 40px 0;
}

.favorites-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
  gap: 20px;
}

.favorite-card {
  background: var(--ct-bg-card);
  border-radius: var(--ct-radius-lg);
  overflow: hidden;
  border: 1px solid var(--ct-border);
  transition: all 0.3s ease;
}

.favorite-card:hover {
  transform: translateY(-4px);
  box-shadow: var(--ct-shadow-lg);
}

.card-image {
  width: 100%;
  height: 200px;
  overflow: hidden;
  cursor: pointer;
  background: #f5f5f5;
}

.card-image img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  transition: transform 0.3s ease;
}

.card-image:hover img {
  transform: scale(1.05);
}

.no-image {
  width: 100%;
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  color: var(--ct-text-muted);
  font-size: 14px;
}

.card-content {
  padding: 16px;
}

.card-title {
  font-size: 15px;
  font-weight: 500;
  color: var(--ct-text-primary);
  margin-bottom: 12px;
  cursor: pointer;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.card-title:hover {
  color: var(--ct-primary);
}

.card-info {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 12px;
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

.card-actions {
  display: flex;
  gap: 8px;
}

.card-actions .el-button {
  flex: 1;
}

.pagination {
  display: flex;
  justify-content: center;
  margin-top: 24px;
}
</style>
