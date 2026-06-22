<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import { Search, Star, Goods, ShoppingBag, TrendCharts, Plus } from '@element-plus/icons-vue';
import AuthIllustration from '@/components/auth/AuthIllustration.vue';
import { getHotProducts, getNewProducts, getCategories, getBanners, getNotices, type ProductItem } from '@/api/products';
import { resolveMediaUrl } from '@/utils/media';
const router = useRouter();
const keyword = ref('');
const banners = ref<{ bannerId: number; imageUrl: string; linkUrl?: string; title?: string; gradient?: string }[]>([]);
const notices = ref<{ noticeId: number; title: string; content: string }[]>([]);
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
 const [cats, hot, latest, bannerList, noticeList] = await Promise.all([
 getCategories(),
 getHotProducts({ page: 1, pageSize: 6, sort: 'hot' }),
 getNewProducts(1, 6),
 getBanners().catch(() => []),
 getNotices().catch(() => []),
 ]);
 categories.value = cats;
 hotProducts.value = hot.items;
 newProducts.value = latest.items;
 notices.value = noticeList.slice(0, 3);
 if (bannerList.length > 0) {
 banners.value = bannerList;
 } else {
 banners.value = [
 { bannerId: 1, imageUrl: '', title: '校园闲置 · 放心交易', gradient: 'linear-gradient(135deg, #93c5fd 0%, #c4b5fd 30%, #ddd6fe 50%, #fbcfe8 70%, #fce7f3 100%)' },
 { bannerId: 2, imageUrl: '', title: '热门推荐 · 按热度排序', gradient: 'linear-gradient(135deg, #fce7f3 0%, #fbcfe8 30%, #ddd6fe 50%, #c4b5fd 70%, #93c5fd 100%)' },
 ];
 }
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
  <div class="ct-page home-page">
    <!-- 装饰背景 -->
    <div class="home-deco" aria-hidden="true">
      <span class="deco-circle c1" />
      <span class="deco-circle c2" />
      <span class="deco-shape s1">📚</span>
      <span class="deco-shape s2">🎧</span>
      <span class="deco-shape s3">☕</span>
    </div>

    <section class="home-hero">
      <div class="hero-grid" aria-hidden="true" />
      <div class="hero-inner">
        <div class="hero-copy">
          <span class="hero-badge">Campus Trade · 校园二手</span>
          <h1 class="hero-title">让闲置找到<br />新主人</h1>
          <p class="hero-desc">学号实名 · 校内面交 · 私信沟通 · 订单状态实时提醒</p>
          <div class="hero-actions">
            <el-button type="primary" size="large" @click="router.push({ name: 'products' })">
              开始逛好物
            </el-button>
            <el-button size="large" plain @click="router.push({ name: 'publish' })">
              发布闲置
            </el-button>
          </div>
          <div class="hero-chips">
            <span>📚 教材</span>
            <span>🎧 数码</span>
            <span>☕ 生活</span>
            <span>⚽ 运动</span>
          </div>
        </div>
        <div class="hero-visual">
          <AuthIllustration />
        </div>
      </div>
    </section>

    <el-carousel height="200px" class="banner" indicator-position="outside">
      <el-carousel-item v-for="b in banners" :key="b.bannerId">
        <div
          class="banner-slide"
          :style="b.imageUrl ? {} : { background: b.gradient }"
          @click="b.linkUrl && router.push(b.linkUrl)"
        >
          <img v-if="b.imageUrl" :src="b.imageUrl" class="banner-image" alt="" />
          <div v-else class="banner-content">
            <el-icon class="banner-icon"><Star /></el-icon>
            <span>{{ b.title }}</span>
          </div>
        </div>
      </el-carousel-item>
    </el-carousel>

    <el-alert
      v-for="n in notices"
      :key="n.noticeId"
      class="notice-item"
      :title="n.title"
      :description="n.content"
      type="info"
      show-icon
      :closable="false"
    />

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

    <section class="quick-nav">
      <button type="button" class="quick-item" @click="router.push({ name: 'products' })">
        <el-icon><Goods /></el-icon>
        <span>逛好物</span>
      </button>
      <button type="button" class="quick-item" @click="router.push({ name: 'products' })">
        <el-icon><ShoppingBag /></el-icon>
        <span>{{ categories.length }} 分类</span>
      </button>
      <button type="button" class="quick-item" @click="router.push({ name: 'publish' })">
        <el-icon><Plus /></el-icon>
        <span>发布闲置</span>
      </button>
      <button type="button" class="quick-item" @click="router.push({ name: 'orders' })">
        <el-icon><TrendCharts /></el-icon>
        <span>我的订单</span>
      </button>
    </section>

    <section class="trust-strip">
      <div class="trust-card">
        <span class="trust-icon">🛡️</span>
        <div>
          <strong>校园实名</strong>
          <p>学号认证，交易更安心</p>
        </div>
      </div>
      <div class="trust-card">
        <span class="trust-icon">⚡</span>
        <div>
          <strong>同城面交</strong>
          <p>校内约定地点，零物流等待</p>
        </div>
      </div>
      <div class="trust-card">
        <span class="trust-icon">🔔</span>
        <div>
          <strong>交易提醒</strong>
          <p>订单状态变更实时通知</p>
        </div>
      </div>
      <div class="trust-card">
        <span class="trust-icon">💬</span>
        <div>
          <strong>私信沟通</strong>
          <p>下单前可先聊细节再决定</p>
        </div>
      </div>
    </section>

    <section class="stats-banner">
      <div class="stat-item">
        <span class="stat-num">{{ categories.length }}+</span>
        <span class="stat-label">商品分类</span>
      </div>
      <div class="stat-divider" />
      <div class="stat-item">
        <span class="stat-num">{{ hotProducts.length + newProducts.length }}</span>
        <span class="stat-label">精选好物</span>
      </div>
      <div class="stat-divider" />
      <div class="stat-item">
        <span class="stat-num">100%</span>
        <span class="stat-label">校内交易</span>
      </div>
    </section>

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
              :src="resolveMediaUrl(p.mainImageUrl)"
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
              :src="resolveMediaUrl(p.mainImageUrl)"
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
.home-page {
  position: relative;
}

.home-hero {
  position: relative;
  margin-bottom: 24px;
  padding: 32px 28px;
  border-radius: 24px;
  overflow: hidden;
  background: linear-gradient(135deg, #eef2ff 0%, #fdf2f8 45%, #faf5ff 100%);
  border: 1px solid rgba(167, 139, 250, 0.25);
  box-shadow: 0 20px 60px rgba(99, 102, 241, 0.12);
}

.hero-grid {
  position: absolute;
  inset: 0;
  background-image: radial-gradient(circle, rgba(99, 102, 241, 0.12) 1px, transparent 1px);
  background-size: 24px 24px;
  opacity: 0.6;
}

.hero-inner {
  position: relative;
  display: grid;
  grid-template-columns: 1fr 280px;
  gap: 24px;
  align-items: center;
}

.hero-badge {
  display: inline-block;
  padding: 6px 14px;
  margin-bottom: 12px;
  border-radius: 999px;
  font-size: 12px;
  font-weight: 600;
  color: #6366f1;
  background: rgba(255, 255, 255, 0.8);
  border: 1px solid rgba(99, 102, 241, 0.2);
}

.hero-title {
  margin: 0 0 12px;
  font-size: clamp(28px, 4vw, 40px);
  font-weight: 800;
  line-height: 1.15;
  background: linear-gradient(135deg, #4338ca, #db2777);
  -webkit-background-clip: text;
  background-clip: text;
  color: transparent;
}

.hero-desc {
  margin: 0 0 20px;
  font-size: 15px;
  color: #64748b;
  line-height: 1.6;
}

.hero-actions {
  display: flex;
  flex-wrap: wrap;
  gap: 12px;
  margin-bottom: 16px;
}

.hero-chips {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

.hero-chips span {
  padding: 6px 12px;
  border-radius: 999px;
  font-size: 12px;
  background: rgba(255, 255, 255, 0.75);
  border: 1px solid rgba(167, 139, 250, 0.2);
}

.hero-visual {
  display: flex;
  justify-content: center;
}

@media (max-width: 768px) {
  .hero-inner {
    grid-template-columns: 1fr;
  }

  .hero-visual {
    display: none;
  }
}

.home-page > :not(.home-deco) {
  position: relative;
  z-index: 1;
}

.home-deco {
  position: absolute;
  inset: 0;
  pointer-events: none;
  overflow: hidden;
  z-index: 0;
}

.home-deco .deco-circle {
  position: absolute;
  border-radius: 50%;
  opacity: 0.35;
}

.home-deco .c1 {
  width: 200px;
  height: 200px;
  background: #bfdbfe;
  top: -60px;
  right: 5%;
}

.home-deco .c2 {
  width: 140px;
  height: 140px;
  background: #fbcfe8;
  bottom: 20%;
  left: -30px;
}

.home-deco .deco-shape {
  position: absolute;
  font-size: 28px;
  opacity: 0.25;
  animation: float-deco 6s ease-in-out infinite;
}

.home-deco .s1 { top: 15%; left: 8%; }
.home-deco .s2 { top: 45%; right: 6%; animation-delay: -2s; }
.home-deco .s3 { bottom: 10%; left: 20%; animation-delay: -4s; }

@keyframes float-deco {
  0%, 100% { transform: translateY(0); }
  50% { transform: translateY(-8px); }
}

.hero-stats {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 12px;
  margin-bottom: 20px;
  position: relative;
  z-index: 1;
}

.quick-nav {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 10px;
  margin-bottom: 20px;
}

.trust-strip {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 12px;
  margin-bottom: 20px;
}

.trust-card {
  display: flex;
  align-items: flex-start;
  gap: 12px;
  padding: 16px;
  border-radius: 14px;
  background: rgba(255, 255, 255, 0.75);
  border: 1px solid rgba(139, 92, 246, 0.1);
  box-shadow: 0 4px 20px rgba(139, 92, 246, 0.06);
  backdrop-filter: blur(8px);
}

.trust-icon {
  font-size: 24px;
  line-height: 1;
}

.trust-card strong {
  display: block;
  font-size: 14px;
  color: #1e293b;
  margin-bottom: 4px;
}

.trust-card p {
  margin: 0;
  font-size: 12px;
  color: #64748b;
  line-height: 1.4;
}

.stats-banner {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 32px;
  padding: 20px 24px;
  margin-bottom: 24px;
  border-radius: 16px;
  background: linear-gradient(135deg, rgba(96, 165, 250, 0.15), rgba(139, 92, 246, 0.12), rgba(251, 207, 232, 0.15));
  border: 1px solid rgba(139, 92, 246, 0.12);
}

.stat-item {
  text-align: center;
}

.stat-num {
  display: block;
  font-size: 24px;
  font-weight: 700;
  color: #7c3aed;
}

.stat-label {
  font-size: 12px;
  color: #64748b;
}

.stat-divider {
  width: 1px;
  height: 36px;
  background: rgba(139, 92, 246, 0.2);
}

.quick-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 8px;
  padding: 16px 10px;
  border: 1px solid rgba(167, 139, 250, 0.18);
  border-radius: 16px;
  background: rgba(255, 255, 255, 0.82);
  backdrop-filter: blur(8px);
  cursor: pointer;
  transition: all 0.25s ease;
  color: #6366f1;
  font-size: 13px;
  font-weight: 600;
}

.quick-item:hover {
  transform: translateY(-3px);
  box-shadow: 0 10px 28px rgba(99, 102, 241, 0.15);
  border-color: rgba(99, 102, 241, 0.35);
  background: #fff;
}

.quick-item .el-icon {
  font-size: 26px;
}

.stat-card {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 16px;
  background: rgba(255, 255, 255, 0.85);
  border: 1px solid rgba(167, 139, 250, 0.15);
  border-radius: 14px;
  box-shadow: 0 4px 16px rgba(139, 92, 246, 0.06);
}

.stat-icon {
  font-size: 28px;
  color: #818cf8;
}

.stat-card strong {
  display: block;
  font-size: 18px;
  color: #4338ca;
}

.stat-card span {
  font-size: 12px;
  color: #94a3b8;
}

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

.banner-slide {
  height: 200px;
  cursor: pointer;
  overflow: hidden;
}

.banner-image {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.notice-item {
  margin-bottom: 12px;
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
  border-radius: 18px;
  border: 1px solid rgba(167, 139, 250, 0.15);
  background: rgba(255, 255, 255, 0.85);
  backdrop-filter: blur(10px);
  box-shadow: 0 8px 32px rgba(99, 102, 241, 0.08);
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
 .quick-nav {
   grid-template-columns: repeat(2, 1fr);
 }
 .trust-strip {
   grid-template-columns: repeat(2, 1fr);
 }
 .stats-banner {
   flex-wrap: wrap;
   gap: 16px;
 }
 .stat-divider {
   display: none;
 }
 .hero-stats {
   grid-template-columns: repeat(2, 1fr);
 }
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
