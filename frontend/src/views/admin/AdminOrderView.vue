<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { getAdminOrders, getOrderStatusLabel, type AdminOrderItem } from '@/api/orders'
import { formatApiDateTime } from '@/utils/date'

const router = useRouter()
const orders = ref<AdminOrderItem[]>([])
const loading = ref(false)
const statusFilter = ref('')

const statusOptions = [
  { label: '全部', value: '' },
  { label: '待确认', value: 'PendingConfirm' },
  { label: '交易中', value: 'InProgress' },
  { label: '已完成', value: 'Completed' },
  { label: '已取消', value: 'Cancelled' },
]

async function loadOrders() {
  loading.value = true
  try {
    orders.value = await getAdminOrders(statusFilter.value || undefined)
  } catch (err) {
    console.error('加载订单失败', err)
  } finally {
    loading.value = false
  }
}

onMounted(loadOrders)
</script>

<template>
  <div class="ct-page">
    <el-card shadow="never">
      <div class="card-header admin-page-header">
        <h2 class="title">订单管理</h2>
        <div class="header-actions">
          <el-select
            v-model="statusFilter"
            placeholder="筛选状态"
            clearable
            style="width: 140px"
            @change="loadOrders"
          >
            <el-option
              v-for="opt in statusOptions"
              :key="opt.value"
              :label="opt.label"
              :value="opt.value"
            />
          </el-select>
          <el-button :loading="loading" @click="loadOrders">刷新</el-button>
        </div>
      </div>

      <div v-if="loading">
        <el-skeleton :rows="5" animated />
      </div>

      <el-table v-else :data="orders" border>
        <el-table-column prop="orderId" label="订单号" width="90" />
        <el-table-column prop="productTitle" label="商品" min-width="160" />
        <el-table-column prop="buyerName" label="买家" width="120" />
        <el-table-column prop="sellerName" label="卖家" width="120" />
        <el-table-column label="金额" width="100">
          <template #default="{ row }">¥{{ row.totalAmount.toFixed(2) }}</template>
        </el-table-column>
        <el-table-column label="状态" width="100">
          <template #default="{ row }">
            <el-tag size="small">{{ getOrderStatusLabel(row.status) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="创建时间" width="170">
          <template #default="{ row }">{{ formatApiDateTime(row.createdAt) }}</template>
        </el-table-column>
      </el-table>
    </el-card>
  </div>
</template>

<style scoped>
.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 16px;
}

.title {
  margin: 0;
  font-size: 18px;
}

.header-actions {
  display: flex;
  gap: 12px;
}
</style>
