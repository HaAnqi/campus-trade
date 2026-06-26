<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import { Search, Goods, ShoppingBag, TrendCharts, Plus } from '@element-plus/icons-vue';
import AuthIllustration from '@/components/auth/AuthIllustration.vue';
import { getHotProducts, getNewProducts, getCategories, getBanners, getNotices, type ProductItem } from '@/api/products';
import { resolveMediaUrl } from '@/utils/media';
import { formatApiDate } from '@/utils/date';
const router = useRouter();
const keyword = ref('');
interface HomeBanner {
  bannerId: number
  imageUrl: string
  linkUrl?: string
  title?: string
  subtitle?: string
  badge?: string
  gradient?: string
  emoji?: string
  floatEmojis?: string[]
  tags?: string[]
}

const banners = ref<HomeBanner[]>([]);
const notices = ref<{ noticeId: number; title: string; content: string }[]>([]);
const categories = ref<{
 categoryId: number;
 name: string;
}[]>([]);
const hotProducts = ref<ProductItem[]>([]);
const newProducts = ref<ProductItem[]>([]);
const loading = ref(true);
const loadError = ref('');

const DEFAULT_BANNERS: HomeBanner[] = [
  {
    bannerId: 1,
    imageUrl: '',
    title: '校园闲置 · 放心交易',
    subtitle: '学号实名认证 · 校内面交 · 零物流等待',
    badge: 'Campus Trade',
    gradient: 'linear-gradient(135deg, #eef2ff 0%, #e0e7ff 50%, #f5f3ff 100%)',
    emoji: '📦',
    floatEmojis: ['📚', '🎧', '☕', '⚽'],
    tags: ['教材低价', '数码好物', '同城面交'],
  },
  {
    bannerId: 2,
    imageUrl: '',
    title: '热门推荐 · 按热度排序',
    subtitle: '浏览量高、成交快的优质闲置都在这里',
    badge: 'Hot Picks',
    gradient: 'linear-gradient(135deg, #f0fdfa 0%, #ecfdf5 45%, #e0f2fe 100%)',
    emoji: '🔥',
    floatEmojis: ['⭐', '💡', '🏷️', '✨'],
    tags: ['高浏览', '快速成交', '精选好物'],
  },
];

banners.value = DEFAULT_BANNERS;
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
 loadError.value = '';
 try {
 const [catsRes, hotRes, latestRes, bannerRes, noticeRes] = await Promise.allSettled([
 getCategories(),
 getHotProducts({ page: 1, pageSize: 6, sort: 'hot' }),
 getNewProducts(1, 6),
 getBanners(),
 getNotices(),
 ]);

 if (catsRes.status === 'fulfilled') {
 categories.value = catsRes.value;
 } else {
 console.error('加载分类失败', catsRes.reason);
 }

 if (hotRes.status === 'fulfilled') {
 hotProducts.value = hotRes.value.items;
 } else {
 console.error('加载热门商品失败', hotRes.reason);
 }

 if (latestRes.status === 'fulfilled') {
 newProducts.value = latestRes.value.items;
 } else {
 console.error('加载最新商品失败', latestRes.reason);
 }

 if (bannerRes.status === 'fulfilled' && bannerRes.value.length > 0) {
 banners.value = bannerRes.value.map((b, idx) => ({
   bannerId: b.bannerId,
   imageUrl: b.imageUrl,
   linkUrl: b.linkUrl,
   ...(b.imageUrl ? {} : DEFAULT_BANNERS[idx % DEFAULT_BANNERS.length]),
 }));
 }

 if (noticeRes.status === 'fulfilled') {
 notices.value = noticeRes.value.slice(0, 3);
 }

 const failed = [catsRes, hotRes, latestRes].filter((r) => r.status === 'rejected').length;
 if (failed === 3) {
 loadError.value = '无法连接后端，请先运行 backend\\start-backend.bat';
 }
 } catch (err) {
 console.error('加载数据失败', err);
 loadError.value = '加载失败，请确认后端已启动';
 } finally {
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

    <el-alert
      v-if="loadError"
      class="load-error"
      :title="loadError"
      type="warning"
      show-icon
      :closable="false"
    />

    <el-carousel height="260px" class="banner" indicator-position="outside">
      <el-carousel-item v-for="b in banners" :key="b.bannerId">
        <div
          class="banner-slide"
          :class="{ 'banner-rich': !b.imageUrl }"
          :style="b.imageUrl ? {} : { background: b.gradient }"
          @click="b.linkUrl && router.push(b.linkUrl)"
        >
          <img v-if="b.imageUrl" :src="resolveMediaUrl(b.imageUrl)" class="banner-image" alt="" />
          <template v-else>
            <div class="banner-glow g1" aria-hidden="true" />
            <div class="banner-glow g2" aria-hidden="true" />
            <div class="banner-inner">
              <div class="banner-visual">
                <span class="banner-emoji-main">{{ b.emoji }}</span>
                <span
                  v-for="(fe, fi) in b.floatEmojis"
                  :key="fi"
                  class="banner-float-emoji"
                  :class="`f${fi + 1}`"
                >{{ fe }}</span>
              </div>
              <div class="banner-copy">
                <span v-if="b.badge" class="banner-badge">{{ b.badge }}</span>
                <h3 class="banner-title">{{ b.title }}</h3>
                <p v-if="b.subtitle" class="banner-subtitle">{{ b.subtitle }}</p>
                <div v-if="b.tags?.length" class="banner-tags">
                  <span v-for="tag in b.tags" :key="tag">{{ tag }}</span>
                </div>
              </div>
            </div>
          </template>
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
        <el-button link @click="router.push({ name: 'products', query: { sort: 'hot' } })">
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
        <el-button link @click="router.push({ name: 'products', query: { sort: 'time' } })">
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
              <span>{{ formatApiDate(p.createdAt) }}</span>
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
  border-radius: 20px;
  overflow: hidden;
  border: 1px solid rgba(167, 139, 250, 0.15);
  box-shadow: 0 8px 28px rgba(99, 102, 241, 0.08);
}

.banner-slide {
  height: 260px;
  cursor: pointer;
  overflow: hidden;
  position: relative;
}

.banner-rich {
  color: #334155;
}

.banner-image {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.banner-inner {
  position: relative;
  z-index: 2;
  display: flex;
  align-items: center;
  justify-content: space-between;
  height: 100%;
  padding: 28px 40px;
  gap: 24px;
}

.banner-visual {
  position: relative;
  width: 140px;
  height: 140px;
  flex-shrink: 0;
}

.banner-emoji-main {
  position: absolute;
  left: 50%;
  top: 50%;
  transform: translate(-50%, -50%);
  font-size: 72px;
  filter: drop-shadow(0 8px 24px rgba(0, 0, 0, 0.2));
  animation: banner-float 4s ease-in-out infinite;
}

.banner-float-emoji {
  position: absolute;
  font-size: 28px;
  opacity: 0.85;
  animation: banner-orbit 6s ease-in-out infinite;
}

.banner-float-emoji.f1 { top: 0; left: 10%; animation-delay: 0s; }
.banner-float-emoji.f2 { top: 8%; right: 0; animation-delay: -1.5s; }
.banner-float-emoji.f3 { bottom: 8%; left: 0; animation-delay: -3s; }
.banner-float-emoji.f4 { bottom: 0; right: 12%; animation-delay: -4.5s; }

@keyframes banner-float {
  0%, 100% { transform: translate(-50%, -50%) translateY(0); }
  50% { transform: translate(-50%, -50%) translateY(-10px); }
}

@keyframes banner-orbit {
  0%, 100% { transform: translateY(0) scale(1); opacity: 0.85; }
  50% { transform: translateY(-6px) scale(1.08); opacity: 1; }
}

.banner-copy {
  flex: 1;
  min-width: 0;
}

.banner-badge {
  display: inline-block;
  padding: 4px 12px;
  margin-bottom: 10px;
  border-radius: 999px;
  font-size: 11px;
  font-weight: 700;
  letter-spacing: 0.04em;
  text-transform: uppercase;
  color: #6366f1;
  background: rgba(255, 255, 255, 0.75);
  border: 1px solid rgba(99, 102, 241, 0.2);
  backdrop-filter: blur(6px);
}

.banner-title {
  margin: 0 0 8px;
  font-size: clamp(22px, 3vw, 32px);
  font-weight: 800;
  line-height: 1.2;
  color: #1e293b;
}

.banner-subtitle {
  margin: 0 0 14px;
  font-size: 14px;
  color: #64748b;
  line-height: 1.5;
}

.banner-tags {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

.banner-tags span {
  padding: 5px 12px;
  border-radius: 999px;
  font-size: 12px;
  font-weight: 600;
  color: #475569;
  background: rgba(255, 255, 255, 0.7);
  border: 1px solid rgba(148, 163, 184, 0.25);
}

.banner-glow {
  position: absolute;
  border-radius: 50%;
  filter: blur(40px);
  opacity: 0.5;
  pointer-events: none;
}

.banner-glow.g1 {
  width: 200px;
  height: 200px;
  top: -60px;
  right: 10%;
  background: rgba(199, 210, 254, 0.45);
}

.banner-glow.g2 {
  width: 160px;
  height: 160px;
  bottom: -40px;
  left: 5%;
  background: rgba(167, 243, 208, 0.4);
}

.notice-item {
  margin-bottom: 12px;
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

.load-error {
  margin-bottom: var(--ct-space-3);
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
   height: 220px;
 }
 .banner-inner {
   padding: 20px 24px;
 }
 .banner-visual {
   width: 90px;
   height: 90px;
 }
 .banner-emoji-main {
   font-size: 48px;
 }
 .banner-float-emoji {
   font-size: 18px;
 }
 .banner-title {
   font-size: 18px;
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
