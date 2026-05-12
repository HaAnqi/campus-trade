<script setup lang="ts">import { ref, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import { Search } from '@element-plus/icons-vue';
import { getHotProducts, getNewProducts, getCategories, type ProductItem } from '@/api/products';
const router = useRouter();
const keyword = ref('');
const banners = ref([
 { id: 1, title: '校园闲置 · 放心交易', color: '#1890ff' },
 { id: 2, title: '热门推荐 · 按热度排序', color: '#40a9ff' },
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
 getHotProducts(1, 6),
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
        <div class="banner-slide" :style="{ background: b.color }">
          <span>{{ b.title }}</span>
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
      <h2 class="section-title">分类入口</h2>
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
  margin-bottom: 16px;
  border-radius: 8px;
  overflow: hidden;
}

.banner-slide {
  height: 200px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #fff;
  font-size: 20px;
  font-weight: 600;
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
  gap: 10px;
}

.cat-btn {
  min-width: 120px;
}

.product-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(180px, 1fr));
  gap: 16px;
}

.product-card {
  cursor: pointer;
  border-radius: 8px;
  overflow: hidden;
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
</style>