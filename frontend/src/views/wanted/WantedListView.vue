<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { Plus, Location, ChatLineRound } from '@element-plus/icons-vue'
import { getWantedPosts, formatWantedBudget, type WantedListItem } from '@/api/wanted'
import { campusOptions } from '@/api/products'
import { resolveMediaUrl } from '@/utils/media'
import { formatApiDate } from '@/utils/date'

const router = useRouter()
const list = ref<WantedListItem[]>([])
const loading = ref(false)
const campusFilter = ref('')

async function load() {
  loading.value = true
  try {
    list.value = await getWantedPosts(campusFilter.value || undefined)
  } finally {
    loading.value = false
  }
}

onMounted(load)
</script>

<template>
  <div class="ct-page wanted-page">
    <div class="hero">
      <div class="hero-text">
        <h1>求购广场</h1>
        <p>发布你想买的物品，卖家应标后可快速成交</p>
      </div>
      <el-button type="primary" size="large" :icon="Plus" @click="router.push({ name: 'wanted-create' })">
        发布求购
      </el-button>
    </div>

    <el-card shadow="never" class="list-card">
      <div class="filters">
        <el-select v-model="campusFilter" placeholder="全部校区" clearable style="width: 220px" @change="load">
          <el-option v-for="c in campusOptions" :key="c.value" :label="c.label" :value="c.value" />
        </el-select>
      </div>

      <el-skeleton v-if="loading" :rows="4" animated />
      <div v-else class="grid">
        <div
          v-for="item in list"
          :key="item.wantedPostId"
          class="wanted-card"
          @click="router.push({ name: 'wanted-detail', params: { id: String(item.wantedPostId) } })"
        >
          <div v-if="item.imageUrl" class="card-thumb">
            <img :src="resolveMediaUrl(item.imageUrl)" alt="" />
          </div>
          <div v-else class="card-thumb placeholder">
            <span>暂无参考图</span>
          </div>
          <div class="card-body">
            <h3>{{ item.title }}</h3>
            <p class="desc">{{ item.description }}</p>
            <div class="meta">
              <el-tag size="small" type="info" effect="plain">
                <el-icon><Location /></el-icon>
                {{ item.campus.replace('天津大学', '') }}
              </el-tag>
              <span class="budget">{{ formatWantedBudget(item) }}</span>
            </div>
            <div class="foot">
              <span>{{ item.username }}</span>
              <span><el-icon><ChatLineRound /></el-icon> {{ item.quoteCount }} 应标</span>
              <span>{{ formatApiDate(item.createdAt) }}</span>
            </div>
          </div>
        </div>
        <el-empty v-if="!list.length" description="暂无求购帖，来发布第一条吧" class="empty-full" />
      </div>
    </el-card>
  </div>
</template>

<style scoped>
.wanted-page {
  max-width: 1100px;
  margin: 0 auto;
}
.hero {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
  padding: 28px 32px;
  border-radius: 20px;
  background: linear-gradient(135deg, #ffffff 0%, #f0fdfa 45%, #ecfdf5 100%);
  border: 1px solid rgba(20, 184, 166, 0.18);
  box-shadow: 0 8px 32px rgba(15, 118, 110, 0.08);
  color: #134e4a;
  position: relative;
  overflow: hidden;
}
.hero::before {
  content: '';
  position: absolute;
  right: -40px;
  top: -40px;
  width: 180px;
  height: 180px;
  border-radius: 50%;
  background: radial-gradient(circle, rgba(45, 212, 191, 0.25) 0%, transparent 70%);
  pointer-events: none;
}
.hero .el-button {
  position: relative;
  z-index: 1;
  background: linear-gradient(135deg, #14b8a6 0%, #0d9488 100%);
  color: #fff;
  border: none;
  font-weight: 600;
  box-shadow: 0 4px 14px rgba(13, 148, 136, 0.35);
}
.hero .el-button:hover {
  background: linear-gradient(135deg, #0d9488 0%, #0f766e 100%);
  color: #fff;
}
.hero h1 {
  position: relative;
  z-index: 1;
  margin: 0 0 6px;
  font-size: 26px;
  font-weight: 700;
  color: #115e59;
}
.hero p {
  position: relative;
  z-index: 1;
  margin: 0;
  color: #64748b;
  font-size: 14px;
  line-height: 1.5;
}
.list-card {
  border-radius: 16px;
}
.filters {
  margin-bottom: 16px;
}
.grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
  gap: 16px;
}
.wanted-card {
  display: flex;
  gap: 14px;
  padding: 14px;
  border-radius: 14px;
  border: 1px solid #e2e8f0;
  cursor: pointer;
  transition: box-shadow 0.2s, transform 0.2s;
  background: #fff;
}
.wanted-card:hover {
  box-shadow: 0 8px 24px rgba(13, 148, 136, 0.12);
  transform: translateY(-2px);
}
.card-thumb {
  width: 88px;
  height: 88px;
  border-radius: 10px;
  overflow: hidden;
  flex-shrink: 0;
}
.card-thumb img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}
.card-thumb.placeholder {
  display: flex;
  align-items: center;
  justify-content: center;
  background: #f1f5f9;
  font-size: 11px;
  color: #94a3b8;
  text-align: center;
  padding: 4px;
}
.card-body {
  flex: 1;
  min-width: 0;
}
.card-body h3 {
  margin: 0 0 6px;
  font-size: 15px;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}
.desc {
  margin: 0 0 8px;
  font-size: 12px;
  color: #64748b;
  line-height: 1.5;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}
.meta {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  align-items: center;
  margin-bottom: 6px;
}
.budget {
  font-size: 13px;
  font-weight: 600;
  color: #0d9488;
}
.foot {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
  font-size: 11px;
  color: #94a3b8;
}
.foot span {
  display: inline-flex;
  align-items: center;
  gap: 2px;
}
.empty-full {
  grid-column: 1 / -1;
}
</style>
