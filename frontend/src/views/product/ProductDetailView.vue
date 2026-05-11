<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'

const route = useRoute()
const id = computed(() => route.params.id as string)
</script>

<template>
  <div class="ct-page">
    <el-row :gutter="16">
      <el-col :xs="24" :md="12">
        <el-card shadow="never">
          <el-empty description="商品图片轮播（待接详情接口与图片列表）" />
        </el-card>
      </el-col>
      <el-col :xs="24" :md="12">
        <el-card shadow="never">
          <h2 class="title">商品详情</h2>
          <p class="muted">ProductId: {{ id }}</p>
          <p>标题、价格、库存、发布者、收藏、下单等区块在后端就绪后补齐。</p>
          <div class="actions">
            <el-button type="primary" disabled>收藏（待接 API）</el-button>
            <el-button type="success" disabled>下单（待接 API）</el-button>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <el-card class="mt" shadow="never">
      <h3 class="sub">留言区（含回复）</h3>
      <el-empty description="待接 GET/POST 留言接口" />
    </el-card>
  </div>
</template>

<style scoped>
.title {
  margin: 0 0 8px;
  font-size: 18px;
}

.muted {
  color: #909399;
  font-size: 12px;
}

.actions {
  margin-top: 16px;
  display: flex;
  gap: 8px;
}

.sub {
  margin: 0 0 12px;
  font-size: 16px;
}

.mt {
  margin-top: 16px;
}
</style>
