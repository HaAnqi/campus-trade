<script setup lang="ts">
import { useRouter } from 'vue-router'

const router = useRouter()
</script>

<template>
  <div class="ct-page">
    <el-card shadow="never">
      <div class="head">
        <h2 class="title">我的订单</h2>
        <el-text type="info" size="small">状态：待确认 / 交易中 / 已完成 / 已取消（PRD）</el-text>
      </div>
      <el-table :data="[]" style="width: 100%">
        <el-table-column prop="orderId" label="订单号" width="100" />
        <el-table-column prop="product" label="商品" />
        <el-table-column prop="status" label="状态" width="120" />
        <el-table-column label="操作" width="140">
          <template #default>
            <el-button
              link
              type="primary"
              @click="router.push({ name: 'order-detail', params: { id: '1' } })"
            >
              详情（示例）
            </el-button>
          </template>
        </el-table-column>
      </el-table>
      <el-empty description="待接订单列表 API" />
    </el-card>
  </div>
</template>

<style scoped>
.head {
  display: flex;
  align-items: baseline;
  justify-content: space-between;
  margin-bottom: 12px;
}

.title {
  margin: 0;
  font-size: 18px;
}
</style>
