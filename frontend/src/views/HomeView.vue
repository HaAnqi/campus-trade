<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { Search } from '@element-plus/icons-vue'

const router = useRouter()
const keyword = ref('')

const banners = ref([
  { id: 1, title: '校园闲置 · 放心交易', color: '#1890ff' },
  { id: 2, title: '热门推荐 · 按热度排序', color: '#40a9ff' },
])

const categories = ref([
  { id: 1, name: '教材图书' },
  { id: 2, name: '数码电子' },
  { id: 3, name: '生活用品' },
  { id: 4, name: '运动户外' },
])

function goSearch() {
  router.push({ name: 'products', query: { q: keyword.value || undefined } })
}

function goCategory(id: number) {
  router.push({ name: 'products', query: { categoryId: String(id) } })
}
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
        placeholder="搜索商品标题（联调后接真实接口）"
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
        <el-button v-for="c in categories" :key="c.id" class="cat-btn" @click="goCategory(c.id)">
          {{ c.name }}
        </el-button>
      </div>
    </section>

    <section class="section">
      <h2 class="section-title">热门商品（占位）</h2>
      <el-empty description="后端就绪后按热度公式拉取列表" />
    </section>

    <section class="section">
      <h2 class="section-title">最新商品（占位）</h2>
      <el-empty description="后端就绪后按创建时间排序" />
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

.section-title {
  font-size: 16px;
  margin: 0 0 12px;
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
</style>
