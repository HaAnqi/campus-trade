<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { View, Delete } from '@element-plus/icons-vue'
import { getOrders, hideOrder, getOrderStatusLabel, type OrderListItem } from '@/api/orders'
import { formatApiDateTime } from '@/utils/date'

const router = useRouter()
const allOrders = ref<OrderListItem[]>([])
const loading = ref(false)
const statusFilter = ref('all')
const hidingId = ref<number | null>(null)

const statusTabs = [
  { label: '全部', value: 'all', status: '' },
  { label: '待确认', value: 'PendingConfirm', status: 'PendingConfirm' },
  { label: '交易中', value: 'InProgress', status: 'InProgress' },
  { label: '已完成', value: 'Completed', status: 'Completed' },
  { label: '已取消', value: 'Cancelled', status: 'Cancelled' },
]

const orders = computed(() => {
  if (statusFilter.value === 'all') return allOrders.value
  return allOrders.value.filter((o) => o.status === statusFilter.value)
})

function tabCount(status: string) {
  if (!status) return allOrders.value.length
  return allOrders.value.filter((o) => o.status === status).length
}

function canHide(status: string) {
  return status === 'Completed' || status === 'Cancelled'
}

function formatTime(time: string) {
  return formatApiDateTime(time)
}

function roleLabel(row: OrderListItem) {
  return row.isBuyer ? '买入' : '卖出'
}

async function loadOrders() {
  loading.value = true
  try {
    allOrders.value = await getOrders()
  } catch (err) {
    console.error('加载订单失败', err)
  } finally {
    loading.value = false
  }
}

function goDetail(orderId: number) {
  router.push({ name: 'order-detail', params: { id: String(orderId) } })
}

async function handleHide(orderId: number) {
  try {
    await ElMessageBox.confirm('确定从列表中移除该订单吗？', '移除订单', {
      type: 'warning',
      confirmButtonText: '移除',
      cancelButtonText: '取消',
    })
  } catch {
    return
  }
  hidingId.value = orderId
  try {
    await hideOrder(orderId)
    ElMessage.success('订单已移除')
    await loadOrders()
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '移除失败')
  } finally {
    hidingId.value = null
  }
}

function onTradeUpdated() {
  loadOrders()
}

onMounted(() => {
  loadOrders()
  window.addEventListener('trade-updated', onTradeUpdated)
})

onUnmounted(() => {
  window.removeEventListener('trade-updated', onTradeUpdated)
})
</script>

<template>
  <div class="ct-page">
    <el-card shadow="never">
      <div class="head">
        <h2 class="title">我的订单</h2>
      </div>

      <el-tabs v-model="statusFilter" class="order-tabs">
        <el-tab-pane
          v-for="tab in statusTabs"
          :key="tab.value"
          :name="tab.value"
          :label="`${tab.label}${tabCount(tab.status) ? ` (${tabCount(tab.status)})` : ''}`"
        />
      </el-tabs>

      <div v-if="loading">
        <el-skeleton :rows="5" animated />
      </div>

      <el-table v-else-if="orders.length > 0" :data="orders" style="width: 100%">
        <el-table-column prop="orderId" label="订单号" width="90" />
        <el-table-column prop="productTitle" label="商品" min-width="140" />
        <el-table-column label="角色" width="80">
          <template #default="{ row }">
            <el-tag size="small" :type="row.isBuyer ? 'primary' : 'success'">{{ roleLabel(row) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="对方" width="100">
          <template #default="{ row }">{{ row.counterpartyName || '—' }}</template>
        </el-table-column>
        <el-table-column label="金额" width="100">
          <template #default="{ row }">¥{{ row.totalAmount.toFixed(2) }}</template>
        </el-table-column>
        <el-table-column label="状态" width="100">
          <template #default="{ row }">
            <el-tag size="small">{{ getOrderStatusLabel(row.status) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="下单时间" width="170">
          <template #default="{ row }">{{ formatTime(row.createdAt) }}</template>
        </el-table-column>
        <el-table-column label="操作" width="200" fixed="right">
          <template #default="{ row }">
            <el-button size="small" class="action-view" @click="goDetail(row.orderId)">
              <el-icon><View /></el-icon>
              详情
            </el-button>
            <el-button
              v-if="canHide(row.status)"
              size="small"
              type="danger"
              plain
              :loading="hidingId === row.orderId"
              @click="handleHide(row.orderId)"
            >
              <el-icon><Delete /></el-icon>
              移除
            </el-button>
          </template>
        </el-table-column>
      </el-table>

      <el-empty v-else :description="statusFilter === 'all' ? '暂无订单' : '该分类下暂无订单'">
        <el-button type="primary" @click="router.push({ name: 'products' })">去逛逛</el-button>
      </el-empty>
    </el-card>
  </div>
</template>

<style scoped>
.head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 8px;
}

.title {
  margin: 0;
  font-size: 18px;
}

.order-tabs {
  margin-bottom: 16px;
}

.order-tabs :deep(.el-tabs__header) {
  margin-bottom: 0;
}

.action-view {
  border-color: #c7d2fe;
  color: #4338ca;
}

.action-view:hover {
  background: #eef2ff;
  border-color: #a5b4fc;
  color: #3730a3;
}
</style>
