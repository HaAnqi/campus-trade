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
          :total="0"
          @current-change="applyFilters"
        />
      </div>
    </el-card>

    <el-empty description="商品列表待接 GET /api/products（分页、筛选、排序）" />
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
</style>
