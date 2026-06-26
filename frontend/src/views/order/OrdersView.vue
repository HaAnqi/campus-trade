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
const roleFilter = ref<'all' | 'buy' | 'sell'>('all')
const hidingId = ref<number | null>(null)

const roleTabs = [
  { label: '全部', value: 'all' as const },
  { label: '我买的', value: 'buy' as const },
  { label: '我出售的', value: 'sell' as const },
]

const statusTabs = [
  { label: '全部', value: 'all', status: '' },
  { label: '待确认', value: 'PendingConfirm', status: 'PendingConfirm' },
  { label: '交易中', value: 'InProgress', status: 'InProgress' },
  { label: '已完成', value: 'Completed', status: 'Completed' },
  { label: '已取消', value: 'Cancelled', status: 'Cancelled' },
]

const ordersByRole = computed(() => {
  if (roleFilter.value === 'buy') return allOrders.value.filter((o) => o.isBuyer)
  if (roleFilter.value === 'sell') return allOrders.value.filter((o) => !o.isBuyer)
  return allOrders.value
})

const orders = computed(() => {
  if (statusFilter.value === 'all') return ordersByRole.value
  return ordersByRole.value.filter((o) => o.status === statusFilter.value)
})

const analytics = computed(() => {
  const list = allOrders.value
  const statusKeys = ['PendingConfirm', 'InProgress', 'Completed', 'Cancelled'] as const
  const statusLabels: Record<string, string> = {
    PendingConfirm: '待确认',
    InProgress: '交易中',
    Completed: '已完成',
    Cancelled: '已取消',
  }
  const statusColors = ['#6366f1', '#06b6d4', '#10b981', '#94a3b8']

  const byStatus = statusKeys.map((s) => ({
    key: s,
    label: statusLabels[s],
    count: list.filter((o) => o.status === s).length,
  }))

  const buyCount = list.filter((o) => o.isBuyer).length
  const sellCount = list.length - buyCount
  const completed = list.filter((o) => o.status === 'Completed')
  const buySpent = completed.filter((o) => o.isBuyer).reduce((s, o) => s + o.totalAmount, 0)
  const sellEarned = completed.filter((o) => !o.isBuyer).reduce((s, o) => s + o.totalAmount, 0)

  const total = list.length || 1
  const maxStatus = Math.max(1, ...byStatus.map((x) => x.count))

  const donutStyle = (() => {
    if (list.length === 0) return 'conic-gradient(#e2e8f0 0deg 360deg)'
    let acc = 0
    const parts: string[] = []
    const roleData = [
      { count: buyCount, color: '#3b82f6' },
      { count: sellCount, color: '#10b981' },
    ]
    roleData.forEach(({ count, color }) => {
      const deg = (count / total) * 360
      parts.push(`${color} ${acc}deg ${acc + deg}deg`)
      acc += deg
    })
    return `conic-gradient(${parts.join(', ')})`
  })()

  return {
    byStatus,
    statusColors,
    maxStatus,
    buyCount,
    sellCount,
    buySpent,
    sellEarned,
    completedCount: completed.length,
    donutStyle,
    total,
  }
})

function statusBarWidth(count: number) {
  const max = analytics.value.maxStatus
  return `${Math.max(count > 0 ? 8 : 0, (count / max) * 100)}%`
}

function roleTabCount(role: 'all' | 'buy' | 'sell') {
  if (role === 'buy') return allOrders.value.filter((o) => o.isBuyer).length
  if (role === 'sell') return allOrders.value.filter((o) => !o.isBuyer).length
  return allOrders.value.length
}

function tabCount(status: string) {
  if (!status) return ordersByRole.value.length
  return ordersByRole.value.filter((o) => o.status === status).length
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

const emptyDescription = computed(() => {
  if (allOrders.value.length === 0) return '暂无订单'
  if (roleFilter.value === 'buy') return '暂无买入订单'
  if (roleFilter.value === 'sell') return '暂无出售订单'
  if (statusFilter.value !== 'all') return '该状态下暂无订单'
  return '暂无订单'
})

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

      <div class="role-filter">
        <button
          v-for="tab in roleTabs"
          :key="tab.value"
          type="button"
          class="role-btn"
          :class="{ active: roleFilter === tab.value }"
          @click="roleFilter = tab.value"
        >
          {{ tab.label }}
          <span class="role-count">{{ roleTabCount(tab.value) }}</span>
        </button>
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
        <el-table-column v-if="roleFilter === 'all'" label="角色" width="80">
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

      <el-empty v-else :description="emptyDescription">
        <el-button type="primary" @click="router.push({ name: 'products' })">去逛逛</el-button>
      </el-empty>

      <section v-if="!loading && allOrders.length > 0" class="order-analytics">
        <div class="analytics-head">
          <h3>交易分析</h3>
          <span class="analytics-sub">基于全部 {{ analytics.total }} 笔订单统计</span>
        </div>

        <div class="summary-row">
          <div class="summary-card buy">
            <span class="summary-num">{{ analytics.buyCount }}</span>
            <span class="summary-label">买入订单</span>
            <span class="summary-extra">已完成支出 ¥{{ analytics.buySpent.toFixed(2) }}</span>
          </div>
          <div class="summary-card sell">
            <span class="summary-num">{{ analytics.sellCount }}</span>
            <span class="summary-label">卖出订单</span>
            <span class="summary-extra">已完成收入 ¥{{ analytics.sellEarned.toFixed(2) }}</span>
          </div>
          <div class="summary-card done">
            <span class="summary-num">{{ analytics.completedCount }}</span>
            <span class="summary-label">已完成</span>
            <span class="summary-extra">成交总额 ¥{{ (analytics.buySpent + analytics.sellEarned).toFixed(2) }}</span>
          </div>
        </div>

        <div class="charts-row">
          <div class="chart-panel">
            <h4>订单状态分布</h4>
            <div class="status-bars">
              <div
                v-for="(item, idx) in analytics.byStatus"
                :key="item.key"
                class="status-bar-row"
              >
                <span class="bar-label">{{ item.label }}</span>
                <div class="bar-track">
                  <div
                    class="bar-fill"
                    :style="{
                      width: statusBarWidth(item.count),
                      background: analytics.statusColors[idx],
                    }"
                  />
                </div>
                <span class="bar-count">{{ item.count }}</span>
              </div>
            </div>
          </div>

          <div class="chart-panel">
            <h4>买入 / 卖出占比</h4>
            <div class="donut-wrap">
              <div class="donut" :style="{ background: analytics.donutStyle }">
                <div class="donut-hole">
                  <strong>{{ analytics.total }}</strong>
                  <small>总订单</small>
                </div>
              </div>
              <ul class="legend">
                <li>
                  <i class="dot buy" />
                  买入 {{ analytics.buyCount }} 笔
                  <em>{{ analytics.total ? Math.round((analytics.buyCount / analytics.total) * 100) : 0 }}%</em>
                </li>
                <li>
                  <i class="dot sell" />
                  卖出 {{ analytics.sellCount }} 笔
                  <em>{{ analytics.total ? Math.round((analytics.sellCount / analytics.total) * 100) : 0 }}%</em>
                </li>
              </ul>
            </div>
          </div>
        </div>
      </section>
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

.role-filter {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
  margin-bottom: 16px;
}

.role-btn {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  padding: 8px 18px;
  border: 1px solid #e2e8f0;
  border-radius: 999px;
  background: #fff;
  color: #64748b;
  font-size: 14px;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s ease;
}

.role-btn:hover {
  border-color: #c7d2fe;
  color: #4338ca;
}

.role-btn.active {
  background: #eef2ff;
  border-color: #818cf8;
  color: #4338ca;
  font-weight: 600;
}

.role-count {
  min-width: 20px;
  padding: 0 6px;
  border-radius: 999px;
  background: rgba(99, 102, 241, 0.12);
  font-size: 12px;
  line-height: 20px;
  text-align: center;
}

.role-btn.active .role-count {
  background: #6366f1;
  color: #fff;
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

.order-analytics {
  margin-top: 28px;
  padding-top: 24px;
  border-top: 1px solid #e2e8f0;
}

.analytics-head {
  display: flex;
  align-items: baseline;
  gap: 12px;
  margin-bottom: 20px;
}

.analytics-head h3 {
  margin: 0;
  font-size: 16px;
  font-weight: 600;
  color: #1e293b;
}

.analytics-sub {
  font-size: 12px;
  color: #94a3b8;
}

.summary-row {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 14px;
  margin-bottom: 20px;
}

.summary-card {
  padding: 16px 18px;
  border-radius: 14px;
  border: 1px solid #e2e8f0;
  background: #f8fafc;
}

.summary-card.buy {
  background: linear-gradient(135deg, #eff6ff, #dbeafe);
  border-color: rgba(59, 130, 246, 0.2);
}

.summary-card.sell {
  background: linear-gradient(135deg, #ecfdf5, #d1fae5);
  border-color: rgba(16, 185, 129, 0.2);
}

.summary-card.done {
  background: linear-gradient(135deg, #f5f3ff, #ede9fe);
  border-color: rgba(139, 92, 246, 0.2);
}

.summary-num {
  display: block;
  font-size: 28px;
  font-weight: 700;
  color: #1e293b;
  line-height: 1.2;
}

.summary-label {
  display: block;
  font-size: 13px;
  color: #64748b;
  margin: 4px 0 8px;
}

.summary-extra {
  font-size: 12px;
  color: #475569;
}

.charts-row {
  display: grid;
  grid-template-columns: 1.2fr 1fr;
  gap: 16px;
}

.chart-panel {
  padding: 18px;
  border-radius: 14px;
  border: 1px solid #e2e8f0;
  background: #fff;
}

.chart-panel h4 {
  margin: 0 0 16px;
  font-size: 14px;
  font-weight: 600;
  color: #334155;
}

.status-bars {
  display: flex;
  flex-direction: column;
  gap: 14px;
}

.status-bar-row {
  display: grid;
  grid-template-columns: 64px 1fr 32px;
  align-items: center;
  gap: 10px;
}

.bar-label {
  font-size: 13px;
  color: #64748b;
}

.bar-track {
  height: 10px;
  background: #f1f5f9;
  border-radius: 999px;
  overflow: hidden;
}

.bar-fill {
  height: 100%;
  border-radius: 999px;
  transition: width 0.4s ease;
}

.bar-count {
  text-align: right;
  font-size: 13px;
  font-weight: 600;
  color: #1e293b;
}

.donut-wrap {
  display: flex;
  align-items: center;
  gap: 24px;
  flex-wrap: wrap;
}

.donut {
  width: 120px;
  height: 120px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.donut-hole {
  width: 76px;
  height: 76px;
  border-radius: 50%;
  background: #fff;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  box-shadow: inset 0 0 0 1px #f1f5f9;
}

.donut-hole strong {
  font-size: 20px;
  color: #1e293b;
}

.donut-hole small {
  font-size: 11px;
  color: #94a3b8;
}

.legend {
  list-style: none;
  padding: 0;
  margin: 0;
  flex: 1;
  min-width: 140px;
}

.legend li {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 12px;
  font-size: 13px;
  color: #475569;
}

.legend li em {
  margin-left: auto;
  font-style: normal;
  font-weight: 600;
  color: #1e293b;
}

.legend .dot {
  width: 10px;
  height: 10px;
  border-radius: 50%;
  flex-shrink: 0;
}

.legend .dot.buy {
  background: #3b82f6;
}

.legend .dot.sell {
  background: #10b981;
}

@media (max-width: 768px) {
  .summary-row {
    grid-template-columns: 1fr;
  }
  .charts-row {
    grid-template-columns: 1fr;
  }
}
</style>
