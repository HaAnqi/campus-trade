<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import { Search, Star } from '@element-plus/icons-vue';
import { getHotProducts, getNewProducts, getCategories, type ProductItem } from '@/api/products';
const router = useRouter();
const keyword = ref('');
const banners = ref([
 { id: 1, title: '校园闲置 · 放心交易', gradient: 'linear-gradient(135deg, #93c5fd 0%, #c4b5fd 30%, #ddd6fe 50%, #fbcfe8 70%, #fce7f3 100%)' },
 { id: 2, title: '热门推荐 · 按热度排序', gradient: 'linear-gradient(135deg, #fce7f3 0%, #fbcfe8 30%, #ddd6fe 50%, #c4b5fd 70%, #93c5fd 100%)' },
]);
const categories = ref<{
 categoryId: number;
 name: string;
}[]>([]);
const hotProducts = ref<ProductItem[]>([]);
const newProducts = ref<ProductItem[]>([]);
const loading = ref(false);
function goSearch() {
 router.push({ name: 'products', query: { q: keyword.value || undefined } });
}
function goCategory(id: number) {
 router.push({ name: 'products', query: { categoryId: String(id) } });
}
function goProductDetail(id: number) {
 router.push({ name: 'product-detail', params: { id: String(id) } });
}
async function loadData() {
 loading.value = true;
 try {
 const [cats, hot, latest] = await Promise.all([
 getCategories(),
 getHotProducts({ page: 1, pageSize: 6, sort: 'hot' }),
 getNewProducts(1, 6),
 ]);
 categories.value = cats;
 hotProducts.value = hot.items;
 newProducts.value = latest.items;
 }
 catch (err) {
 console.error('加载数据失败', err);
 }
 finally {
 loading.value = false;
 }
}
onMounted(loadData);
</script>

<template>
  <div class="ct-page">
    <el-carousel height="200px" class="banner" indicator-position="outside">
      <el-carousel-item v-for="b in banners" :key="b.id">
        <div class="banner-slide" :style="{ background: b.gradient }">
          <div class="banner-content">
            <Star class="banner-icon" />
            <span>{{ b.title }}</span>
          </div>
          <div class="banner-decoration"></div>
        </div>
      </el-carousel-item>
    </el-carousel>

    <el-card class="search-card" shadow="never">
      <el-input
        v-model="keyword"
        placeholder="搜索商品标题"
        clearable
        @keyup.enter="goSearch"
      >
        <template #append>
          <el-button type="primary" :icon="Search" @click="goSearch">搜索</el-button>
        </template>
      </el-input>
    </el-card>

    <section class="section">
      <h2 class="section-title">全部分类</h2>
      <div class="cat-grid">
        <el-button
          v-for="c in categories"
          :key="c.categoryId"
          class="cat-btn"
          @click="goCategory(c.categoryId)"
        >
          {{ c.name }}
        </el-button>
      </div>
    </section>

    <section class="section">
      <div class="section-header">
        <h2 class="section-title">热门商品</h2>
        <el-button text @click="router.push({ name: 'products', query: { sort: 'hot' } })">
          查看更多
        </el-button>
      </div>
      <div v-if="loading">
        <el-skeleton :rows="6" animated />
      </div>
      <div v-else-if="hotProducts.length > 0" class="product-grid">
        <el-card
          v-for="p in hotProducts"
          :key="p.productId"
          class="product-card"
          hover
          @click="goProductDetail(p.productId)"
        >
          <div class="product-image-wrapper">
            <img
              v-if="p.mainImageUrl"
              :src="p.mainImageUrl"
              :alt="p.title"
              class="product-image"
            />
            <div v-else class="product-image-placeholder">
              <span class="text-gray-400">暂无图片</span>
            </div>
          </div>
          <div class="product-info">
            <h3 class="product-title">{{ p.title }}</h3>
            <div class="product-price">¥{{ p.price.toFixed(2) }}</div>
            <div class="product-meta">
              <span>浏览 {{ p.views }}</span>
            </div>
          </div>
        </el-card>
      </div>
      <el-empty v-else description="暂无热门商品" />
    </section>

    <section class="section">
      <div class="section-header">
        <h2 class="section-title">最新发布</h2>
        <el-button text @click="router.push({ name: 'products', query: { sort: 'time' } })">
          查看更多
        </el-button>
      </div>
      <div v-if="loading">
        <el-skeleton :rows="6" animated />
      </div>
      <div v-else-if="newProducts.length > 0" class="product-grid">
        <el-card
          v-for="p in newProducts"
          :key="p.productId"
          class="product-card"
          hover
          @click="goProductDetail(p.productId)"
        >
          <div class="product-image-wrapper">
            <img
              v-if="p.mainImageUrl"
              :src="p.mainImageUrl"
              :alt="p.title"
              class="product-image"
            />
            <div v-else class="product-image-placeholder">
              <span class="text-gray-400">暂无图片</span>
            </div>
          </div>
          <div class="product-info">
            <h3 class="product-title">{{ p.title }}</h3>
            <div class="product-price">¥{{ p.price.toFixed(2) }}</div>
            <div class="product-meta">
              <span>{{ new Date(p.createdAt).toLocaleDateString() }}</span>
            </div>
          </div>
        </el-card>
      </div>
      <el-empty v-else description="暂无最新商品" />
    </section>
  </div>
</template>

<style scoped>
.banner {
  margin-bottom: 20px;
  border-radius: 16px;
  overflow: hidden;
  box-shadow: 0 8px 30px rgba(59, 130, 246, 0.2);
}

.banner-slide {
  height: 200px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #fff;
  font-size: 26px;
  font-weight: 700;
  position: relative;
  overflow: hidden;
}

.banner-content {
  display: flex;
  align-items: center;
  position: relative;
  z-index: 2;
  white-space: nowrap;
}

.banner-icon {
  font-size: 22px;
  animation: shimmer 2s ease-in-out infinite;
  margin-right: 10px;
}

@keyframes shimmer {
  0%, 100% {
    opacity: 0.8;
    transform: scale(1);
  }
  50% {
    opacity: 1;
    transform: scale(1.1);
  }
}

.banner-decoration {
  position: absolute;
  inset: 0;
  pointer-events: none;
  overflow: hidden;
}

.banner-decoration::before {
  content: '';
  position: absolute;
  top: -100%;
  left: -100%;
  width: 300%;
  height: 300%;
  background: repeating-linear-gradient(
    45deg,
    transparent,
    transparent 30px,
    rgba(255, 255, 255, 0.02) 30px,
    rgba(255, 255, 255, 0.02) 60px
  );
  animation: move-lines 20s linear infinite;
}

.banner-decoration::after {
  content: '';
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: radial-gradient(
    ellipse at 20% 30%,
    rgba(96, 165, 250, 0.15) 0%,
    transparent 50%
  ),
  radial-gradient(
    ellipse at 80% 70%,
    rgba(147, 197, 253, 0.1) 0%,
    transparent 50%
  );
}

@keyframes move-lines {
  0% {
    transform: translate(0, 0);
  }
  100% {
    transform: translate(42.42px, 42.42px);
  }
}

.search-card {
  margin-bottom: 16px;
}

.section {
  margin-bottom: 24px;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 12px;
}

.section-title {
  font-size: 16px;
  margin: 0;
  font-weight: 600;
}

.cat-grid {
  display: flex;
  flex-wrap: wrap;
  gap: 12px;
}

.cat-btn {
  min-width: 100px;
  background: rgba(255, 255, 255, 0.9);
  border: 1px solid rgba(59, 130, 246, 0.2);
  border-radius: 12px;
  padding: 10px 20px;
  font-weight: 500;
  color: #1e3a5f;
  transition: all 0.3s ease;
}

.cat-btn:hover {
  background: linear-gradient(135deg, #3b82f6 0%, #60a5fa 100%);
  border-color: transparent;
  color: white;
  transform: translateY(-2px);
  box-shadow: 0 6px 20px rgba(59, 130, 246, 0.3);
}

.product-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(180px, 1fr));
  gap: 20px;
}

.product-card {
  cursor: pointer;
  border-radius: 16px;
  overflow: hidden;
  border: 1px solid rgba(59, 130, 246, 0.1);
  transition: all 0.4s cubic-bezier(0.4, 0, 0.2, 1);
}

.product-card:hover {
  transform: translateY(-6px) scale(1.02);
  box-shadow: 0 12px 40px rgba(59, 130, 246, 0.15);
  border-color: rgba(59, 130, 246, 0.3);
}

.product-image-wrapper {
  height: 140px;
  overflow: hidden;
  background: #f5f5f5;
}

.product-image {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.product-image-placeholder {
  width: 100%;
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
}

.product-info {
  padding: 12px;
}

.product-title {
  font-size: 14px;
  margin: 0 0 8px;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.product-price {
  font-size: 18px;
  font-weight: 600;
  color: #ff4d4f;
  margin-bottom: 8px;
}

.product-meta {
  font-size: 12px;
  color: #999;
}

@media (max-width: 768px) {
 .banner-slide {
   font-size: 18px;
   height: 160px;
 }
 .product-grid {
   grid-template-columns: repeat(2, 1fr);
   gap: 12px;
 }
 .cat-btn {
   min-width: 80px;
   padding: 8px 14px;
   font-size: 13px;
 }
}
</style>
