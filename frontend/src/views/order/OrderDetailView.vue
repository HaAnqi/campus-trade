<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'

const route = useRoute()
const id = computed(() => route.params.id as string)
</script>

<template>
  <div class="ct-page">
    <el-card shadow="never">
      <h2 class="title">订单详情</h2>
      <p class="muted">OrderId: {{ id }}</p>
      <el-descriptions :column="1" border>
        <el-descriptions-item label="订单状态">待接 API</el-descriptions-item>
        <el-descriptions-item label="支付状态">未支付 / 已支付（PRD）</el-descriptions-item>
        <el-descriptions-item label="交易地点">—</el-descriptions-item>
        <el-descriptions-item label="约定时间">—</el-descriptions-item>
      </el-descriptions>
      <div class="actions">
        <el-button disabled>取消订单（库存回退）</el-button>
        <el-button type="primary" disabled>确认完成</el-button>
      </div>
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
</style>
