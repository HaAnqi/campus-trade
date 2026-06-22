<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { User, Goods } from '@element-plus/icons-vue'
import { getUserShop } from '@/api/users'
import { resolveMediaUrl } from '@/utils/media'

const route = useRoute()
const router = useRouter()
const userId = computed(() => Number(route.params.id))

const loading = ref(false)
const username = ref('')
const products = ref<
  {
    productId: number
    title: string
    price: number
    mainImageUrl?: string
    views: number
  }[]
>([])

async function loadShop() {
  loading.value = true
  try {
    const shop = await getUserShop(userId.value)
    username.value = shop.username
    products.value = shop.products
  } catch {
    username.value = ''
    products.value = []
  } finally {
    loading.value = false
  }
}

function goProduct(id: number) {
  router.push({ name: 'product-detail', params: { id: String(id) } })
}

onMounted(loadShop)
</script>

<template>
  <div class="ct-page shop-page">
    <el-card shadow="never" class="shop-hero">
      <div class="shop-profile">
        <div class="shop-avatar">
          <el-icon :size="36"><User /></el-icon>
        </div>
        <div>
          <h1 class="shop-name">{{ username || '用户主页' }}</h1>
          <p class="shop-desc">在售商品 {{ products.length }} 件</p>
        </div>
      </div>
    </el-card>

    <el-card shadow="never" class="shop-products">
      <template #header>
        <div class="section-head">
          <el-icon><Goods /></el-icon>
          <span>TA 的在售商品</span>
        </div>
      </template>

      <div v-if="loading">
        <el-skeleton :rows="4" animated />
      </div>

      <div v-else-if="products.length === 0" class="empty">
        <el-empty description="暂无在售商品" />
      </div>

      <div v-else class="product-grid">
        <article
          v-for="p in products"
          :key="p.productId"
          class="product-card"
          @click="goProduct(p.productId)"
        >
          <div class="product-image">
            <img v-if="p.mainImageUrl" :src="resolveMediaUrl(p.mainImageUrl)" :alt="p.title" />
            <div v-else class="no-image">暂无图片</div>
          </div>
          <div class="product-body">
            <h3 class="product-title">{{ p.title }}</h3>
            <div class="product-footer">
              <span class="price">¥{{ p.price.toFixed(2) }}</span>
              <span class="views">{{ p.views }} 浏览</span>
            </div>
          </div>
        </article>
      </div>
    </el-card>
  </div>
</template>

<style scoped>
.shop-page {
  max-width: 1100px;
  margin: 0 auto;
}

.shop-hero {
  margin-bottom: 16px;
  background: linear-gradient(135deg, rgba(147, 197, 253, 0.25), rgba(251, 207, 232, 0.25));
  border: 1px solid rgba(139, 92, 246, 0.12);
}

.shop-profile {
  display: flex;
  align-items: center;
  gap: 16px;
}

.shop-avatar {
  width: 72px;
  height: 72px;
  border-radius: 50%;
  background: linear-gradient(135deg, #60a5fa, #8b5cf6);
  display: flex;
  align-items: center;
  justify-content: center;
  color: #fff;
}

.shop-name {
  margin: 0 0 6px;
  font-size: 22px;
}

.shop-desc {
  margin: 0;
  color: #64748b;
  font-size: 14px;
}

.section-head {
  display: flex;
  align-items: center;
  gap: 8px;
  font-weight: 600;
}

.product-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(220px, 1fr));
  gap: 16px;
}

.product-card {
  border: 1px solid #e2e8f0;
  border-radius: 12px;
  overflow: hidden;
  cursor: pointer;
  transition: transform 0.2s, box-shadow 0.2s;
}

.product-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 8px 24px rgba(139, 92, 246, 0.12);
}

.product-image {
  height: 160px;
  background: #f8fafc;
}

.product-image img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.no-image {
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #94a3b8;
  font-size: 13px;
}

.product-body {
  padding: 12px;
}

.product-title {
  margin: 0 0 8px;
  font-size: 14px;
  line-height: 1.4;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.product-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.price {
  color: #8b5cf6;
  font-weight: 700;
}

.views {
  font-size: 12px;
  color: #94a3b8;
}
</style>
