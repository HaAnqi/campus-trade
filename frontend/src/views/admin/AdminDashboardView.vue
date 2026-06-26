<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { User, ShoppingBag, Goods, List, TrendCharts, Service, ChatDotRound } from '@element-plus/icons-vue'
import { getDashboard, type DashboardAnalytics, type StatusCount } from '@/api/admin'

const stats = ref({
  userCount: 0,
  pendingProducts: 0,
  pendingOrders: 0,
  productCount: 0,
})

const analytics = ref<DashboardAnalytics>({
  ordersByStatus: [],
  productsByStatus: [],
  supportTicketsByStatus: [],
  wantedPostsByStatus: [],
  ordersLast7Days: [],
  completedOrders: 0,
  cancelledOrders: 0,
  completedTradeAmount: 0,
  openWantedPosts: 0,
  pendingSupportTickets: 0,
})

const loading = ref(true)

const ORDER_LABELS: Record<string, string> = {
  PendingConfirm: '待确认',
  InProgress: '进行中',
  Completed: '已完成',
  Cancelled: '已取消',
}

const PRODUCT_LABELS: Record<string, string> = {
  PendingReview: '待审核',
  OnShelf: '已上架',
  SoldOut: '已售罄',
  OffShelf: '已下架',
}

const SUPPORT_LABELS: Record<string, string> = {
  Pending: '待处理',
  Processing: '处理中',
  Resolved: '已解决',
  Rejected: '已驳回',
}

const WANTED_LABELS: Record<string, string> = {
  Open: '进行中',
  Closed: '已关闭',
  Fulfilled: '已成交',
}

const ORDER_COLORS = ['#6366f1', '#06b6d4', '#10b981', '#94a3b8']
const PRODUCT_COLORS = ['#f59e0b', '#4f46e5', '#ef4444', '#64748b']
const SUPPORT_COLORS = ['#f97316', '#3b82f6', '#22c55e', '#94a3b8']
const WANTED_COLORS = ['#8b5cf6', '#64748b', '#10b981']

function labelOf(status: string, map: Record<string, string>) {
  return map[status] ?? status
}

function withLabels(items: StatusCount[], map: Record<string, string>) {
  return items.map((i) => ({ ...i, label: labelOf(i.status, map) }))
}

function buildDonutStyle(items: StatusCount[], colors: string[]) {
  const total = items.reduce((s, i) => s + i.count, 0)
  if (total === 0) return 'conic-gradient(#e2e8f0 0deg 360deg)'
  let acc = 0
  const parts: string[] = []
  items.forEach((item, idx) => {
    const deg = (item.count / total) * 360
    const start = acc
    acc += deg
    parts.push(`${colors[idx % colors.length]} ${start}deg ${acc}deg`)
  })
  return `conic-gradient(${parts.join(', ')})`
}

function barHeight(count: number, max: number) {
  if (max <= 0) return '8%'
  return `${Math.max(8, (count / max) * 100)}%`
}

const orderItems = computed(() => withLabels(analytics.value.ordersByStatus, ORDER_LABELS))
const productItems = computed(() => withLabels(analytics.value.productsByStatus, PRODUCT_LABELS))
const supportItems = computed(() => withLabels(analytics.value.supportTicketsByStatus, SUPPORT_LABELS))
const wantedItems = computed(() => withLabels(analytics.value.wantedPostsByStatus, WANTED_LABELS))

const orderDonutStyle = computed(() => ({
  background: buildDonutStyle(analytics.value.ordersByStatus, ORDER_COLORS),
}))

const maxDailyOrders = computed(() =>
  Math.max(1, ...analytics.value.ordersLast7Days.map((d) => d.orderCount)),
)

const maxDailyAmount = computed(() =>
  Math.max(1, ...analytics.value.ordersLast7Days.map((d) => d.tradeAmount)),
)

const orderTotal = computed(() =>
  analytics.value.ordersByStatus.reduce((s, i) => s + i.count, 0),
)

async function loadStats() {
  try {
    const data = await getDashboard()
    stats.value = {
      userCount: data.userCount,
      pendingProducts: data.pendingProducts,
      pendingOrders: data.pendingOrders,
      productCount: data.productCount,
    }
    analytics.value = data.analytics
  } catch (err) {
    console.error('加载统计数据失败', err)
  } finally {
    loading.value = false
  }
}

onMounted(loadStats)
</script>

<template>
  <div class="ct-page admin-dashboard">
    <div v-if="loading">
      <el-skeleton animated :rows="8" />
    </div>

    <template v-else>
      <el-row :gutter="16" class="stat-row">
        <el-col :xs="24" :sm="12" :md="6">
          <el-card shadow="hover" class="stat-card admin-stat-card card-hover">
            <div class="stat-icon user-icon"><User /></div>
            <div class="stat-info">
              <div class="stat-label">用户总数</div>
              <div class="stat-value">{{ stats.userCount }}</div>
            </div>
          </el-card>
        </el-col>
        <el-col :xs="24" :sm="12" :md="6">
          <el-card shadow="hover" class="stat-card admin-stat-card card-hover">
            <div class="stat-icon pending-icon"><List /></div>
            <div class="stat-info">
              <div class="stat-label">待审核商品</div>
              <div class="stat-value">{{ stats.pendingProducts }}</div>
            </div>
          </el-card>
        </el-col>
        <el-col :xs="24" :sm="12" :md="6">
          <el-card shadow="hover" class="stat-card admin-stat-card card-hover">
            <div class="stat-icon order-icon"><ShoppingBag /></div>
            <div class="stat-info">
              <div class="stat-label">待处理订单</div>
              <div class="stat-value">{{ stats.pendingOrders }}</div>
            </div>
          </el-card>
        </el-col>
        <el-col :xs="24" :sm="12" :md="6">
          <el-card shadow="hover" class="stat-card admin-stat-card card-hover">
            <div class="stat-icon product-icon"><Goods /></div>
            <div class="stat-info">
              <div class="stat-label">商品总数</div>
              <div class="stat-value">{{ stats.productCount }}</div>
            </div>
          </el-card>
        </el-col>
      </el-row>

      <el-row :gutter="16" class="trade-summary-row">
        <el-col :xs="24" :sm="8">
          <div class="summary-pill">
            <el-icon><TrendCharts /></el-icon>
            <div>
              <strong>¥{{ analytics.completedTradeAmount.toFixed(2) }}</strong>
              <span>累计成交总额</span>
            </div>
          </div>
        </el-col>
        <el-col :xs="24" :sm="8">
          <div class="summary-pill green">
            <el-icon><ShoppingBag /></el-icon>
            <div>
              <strong>{{ analytics.completedOrders }}</strong>
              <span>已完成订单</span>
            </div>
          </div>
        </el-col>
        <el-col :xs="24" :sm="8">
          <div class="summary-pill amber">
            <el-icon><Service /></el-icon>
            <div>
              <strong>{{ analytics.pendingSupportTickets }}</strong>
              <span>待处理工单</span>
            </div>
          </div>
        </el-col>
      </el-row>

      <h3 class="section-head">数据可视化</h3>

      <el-row :gutter="16">
        <el-col :xs="24" :lg="14">
          <el-card shadow="never" class="chart-card">
            <div class="chart-head">
              <h4>近 7 日交易趋势</h4>
              <span class="chart-sub">订单量与成交额</span>
            </div>
            <div class="trend-chart">
              <div
                v-for="day in analytics.ordersLast7Days"
                :key="day.date"
                class="trend-col"
              >
                <div class="trend-bars">
                  <div
                    class="bar orders"
                    :style="{ height: barHeight(day.orderCount, maxDailyOrders) }"
                    :title="`订单 ${day.orderCount}`"
                  />
                  <div
                    class="bar amount"
                    :style="{ height: barHeight(day.tradeAmount, maxDailyAmount) }"
                    :title="`成交额 ¥${day.tradeAmount.toFixed(0)}`"
                  />
                </div>
                <span class="trend-label">{{ day.date }}</span>
              </div>
            </div>
            <div class="chart-legend">
              <span><i class="dot indigo" /> 订单数</span>
              <span><i class="dot green" /> 成交额</span>
            </div>
          </el-card>
        </el-col>

        <el-col :xs="24" :lg="10">
          <el-card shadow="never" class="chart-card">
            <div class="chart-head">
              <h4>订单状态分布</h4>
              <span class="chart-sub">共 {{ orderTotal }} 笔</span>
            </div>
            <div class="donut-wrap">
              <div class="donut" :style="orderDonutStyle">
                <div class="donut-hole">
                  <strong>{{ orderTotal }}</strong>
                  <small>总订单</small>
                </div>
              </div>
              <ul class="legend-list">
                <li v-for="(item, idx) in orderItems" :key="item.status">
                  <i :style="{ background: ORDER_COLORS[idx % ORDER_COLORS.length] }" />
                  <span>{{ item.label }}</span>
                  <em>{{ item.count }}</em>
                </li>
              </ul>
            </div>
          </el-card>
        </el-col>
      </el-row>

      <el-row :gutter="16" class="mt">
        <el-col :xs="24" :md="12">
          <el-card shadow="never" class="chart-card">
            <div class="chart-head">
              <h4>商品状态</h4>
            </div>
            <div class="bar-list">
              <div v-for="(item, idx) in productItems" :key="item.status" class="bar-row">
                <span class="bar-label">{{ item.label }}</span>
                <div class="bar-track">
                  <div
                    class="bar-fill"
                    :style="{
                      width: `${stats.productCount ? (item.count / stats.productCount) * 100 : 0}%`,
                      background: PRODUCT_COLORS[idx % PRODUCT_COLORS.length],
                    }"
                  />
                </div>
                <span class="bar-count">{{ item.count }}</span>
              </div>
              <el-empty v-if="!productItems.length" description="暂无商品数据" :image-size="64" />
            </div>
          </el-card>
        </el-col>

        <el-col :xs="24" :md="12">
          <el-card shadow="never" class="chart-card">
            <div class="chart-head">
              <h4>运营概况</h4>
            </div>
            <div class="ops-grid">
              <div class="ops-block">
                <div class="ops-title"><el-icon><Service /></el-icon> 反馈申诉</div>
                <div v-for="(item, idx) in supportItems" :key="item.status" class="mini-bar-row">
                  <span>{{ item.label }}</span>
                  <div class="mini-track">
                    <div
                      class="mini-fill"
                      :style="{
                        width: `${supportItems.reduce((s, x) => s + x.count, 0) ? (item.count / supportItems.reduce((s, x) => s + x.count, 0)) * 100 : 0}%`,
                        background: SUPPORT_COLORS[idx % SUPPORT_COLORS.length],
                      }"
                    />
                  </div>
                  <em>{{ item.count }}</em>
                </div>
                <el-empty v-if="!supportItems.length" description="暂无工单" :image-size="48" />
              </div>
              <div class="ops-block">
                <div class="ops-title"><el-icon><ChatDotRound /></el-icon> 求购广场</div>
                <div class="wanted-highlight">
                  <strong>{{ analytics.openWantedPosts }}</strong>
                  <span>进行中求购</span>
                </div>
                <div v-for="(item, idx) in wantedItems" :key="item.status" class="mini-bar-row">
                  <span>{{ item.label }}</span>
                  <div class="mini-track">
                    <div
                      class="mini-fill"
                      :style="{
                        width: `${wantedItems.reduce((s, x) => s + x.count, 0) ? (item.count / wantedItems.reduce((s, x) => s + x.count, 0)) * 100 : 0}%`,
                        background: WANTED_COLORS[idx % WANTED_COLORS.length],
                      }"
                    />
                  </div>
                  <em>{{ item.count }}</em>
                </div>
                <el-empty v-if="!wantedItems.length" description="暂无求购" :image-size="48" />
              </div>
            </div>
          </el-card>
        </el-col>
      </el-row>

      <el-card class="mt card-hover" shadow="never">
        <h3 class="card-title text-title">快捷操作</h3>
        <div class="quick-actions">
          <el-button type="primary" @click="$router.push('/admin/products')">商品审核</el-button>
          <el-button type="primary" @click="$router.push('/admin/orders')">订单管理</el-button>
          <el-button type="primary" @click="$router.push('/admin/categories')">分类管理</el-button>
          <el-button type="success" @click="$router.push('/admin/users')">用户管理</el-button>
          <el-button type="warning" @click="$router.push('/admin/notices')">公告管理</el-button>
          <el-button type="info" @click="$router.push('/admin/banners')">轮播图管理</el-button>
        </div>
      </el-card>
    </template>
  </div>
</template>

<style scoped>
.stat-row {
  margin-bottom: 16px;
}

.user-icon {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
}

.pending-icon {
  background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
}

.order-icon {
  background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
}

.product-icon {
  background: linear-gradient(135deg, #43e97b 0%, #38f9d7 100%);
}

.trade-summary-row {
  margin-bottom: 20px;
}

.summary-pill {
  display: flex;
  align-items: center;
  gap: 14px;
  padding: 18px 20px;
  border-radius: 14px;
  background: linear-gradient(135deg, #eef2ff, #e0e7ff);
  border: 1px solid rgba(79, 70, 229, 0.15);
  margin-bottom: 12px;
}

.summary-pill.green {
  background: linear-gradient(135deg, #ecfdf5, #d1fae5);
  border-color: rgba(16, 185, 129, 0.2);
}

.summary-pill.amber {
  background: linear-gradient(135deg, #fffbeb, #fef3c7);
  border-color: rgba(245, 158, 11, 0.2);
}

.summary-pill .el-icon {
  font-size: 28px;
  color: #4f46e5;
}

.summary-pill.green .el-icon {
  color: #10b981;
}

.summary-pill.amber .el-icon {
  color: #f59e0b;
}

.summary-pill strong {
  display: block;
  font-size: 22px;
  color: #1e293b;
}

.summary-pill span {
  font-size: 12px;
  color: #64748b;
}

.section-head {
  margin: 0 0 14px;
  font-size: 16px;
  font-weight: 600;
  color: #334155;
}

.chart-card {
  border-radius: 14px;
  margin-bottom: 16px;
  border: 1px solid #e2e8f0;
}

.chart-head {
  display: flex;
  justify-content: space-between;
  align-items: baseline;
  margin-bottom: 20px;
}

.chart-head h4 {
  margin: 0;
  font-size: 15px;
  color: #1e293b;
}

.chart-sub {
  font-size: 12px;
  color: #94a3b8;
}

.trend-chart {
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 8px;
  height: 180px;
  padding: 0 8px;
}

.trend-col {
  flex: 1;
  display: flex;
  flex-direction: column;
  align-items: center;
  height: 100%;
}

.trend-bars {
  flex: 1;
  width: 100%;
  max-width: 48px;
  display: flex;
  align-items: flex-end;
  justify-content: center;
  gap: 4px;
}

.trend-bars .bar {
  width: 14px;
  border-radius: 6px 6px 2px 2px;
  min-height: 6px;
  transition: height 0.4s ease;
}

.trend-bars .bar.orders {
  background: linear-gradient(180deg, #818cf8, #4f46e5);
}

.trend-bars .bar.amount {
  background: linear-gradient(180deg, #34d399, #10b981);
}

.trend-label {
  margin-top: 8px;
  font-size: 11px;
  color: #64748b;
}

.chart-legend {
  display: flex;
  gap: 20px;
  margin-top: 16px;
  font-size: 12px;
  color: #64748b;
}

.chart-legend .dot {
  display: inline-block;
  width: 10px;
  height: 10px;
  border-radius: 3px;
  margin-right: 6px;
  vertical-align: middle;
}

.chart-legend .dot.indigo {
  background: #4f46e5;
}

.chart-legend .dot.green {
  background: #10b981;
}

.donut-wrap {
  display: flex;
  align-items: center;
  gap: 24px;
  flex-wrap: wrap;
}

.donut {
  width: 140px;
  height: 140px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.donut-hole {
  width: 88px;
  height: 88px;
  border-radius: 50%;
  background: #fff;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  box-shadow: inset 0 0 0 1px #f1f5f9;
}

.donut-hole strong {
  font-size: 22px;
  color: #1e293b;
}

.donut-hole small {
  font-size: 11px;
  color: #94a3b8;
}

.legend-list {
  list-style: none;
  padding: 0;
  margin: 0;
  flex: 1;
  min-width: 140px;
}

.legend-list li {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 10px;
  font-size: 13px;
  color: #475569;
}

.legend-list li i {
  width: 10px;
  height: 10px;
  border-radius: 50%;
  flex-shrink: 0;
}

.legend-list li em {
  margin-left: auto;
  font-style: normal;
  font-weight: 600;
  color: #1e293b;
}

.bar-list {
  display: flex;
  flex-direction: column;
  gap: 14px;
}

.bar-row {
  display: grid;
  grid-template-columns: 72px 1fr 36px;
  align-items: center;
  gap: 10px;
}

.bar-label {
  font-size: 13px;
  color: #475569;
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

.ops-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 20px;
}

.ops-block {
  padding: 12px;
  border-radius: 12px;
  background: #f8fafc;
}

.ops-title {
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 13px;
  font-weight: 600;
  color: #334155;
  margin-bottom: 12px;
}

.wanted-highlight {
  text-align: center;
  padding: 12px;
  margin-bottom: 12px;
  border-radius: 10px;
  background: linear-gradient(135deg, #ede9fe, #ddd6fe);
}

.wanted-highlight strong {
  display: block;
  font-size: 28px;
  color: #5b21b6;
}

.wanted-highlight span {
  font-size: 12px;
  color: #7c3aed;
}

.mini-bar-row {
  display: grid;
  grid-template-columns: 56px 1fr 28px;
  align-items: center;
  gap: 8px;
  margin-bottom: 8px;
  font-size: 12px;
  color: #64748b;
}

.mini-track {
  height: 6px;
  background: #e2e8f0;
  border-radius: 999px;
  overflow: hidden;
}

.mini-fill {
  height: 100%;
  border-radius: 999px;
}

.mini-bar-row em {
  font-style: normal;
  font-weight: 600;
  color: #334155;
  text-align: right;
}

.card-title {
  margin: 0 0 var(--ct-space-3);
}

.quick-actions {
  display: flex;
  flex-wrap: wrap;
  gap: var(--ct-space-2);
}

.mt {
  margin-top: var(--ct-space-3);
}

@media (max-width: 768px) {
  .ops-grid {
    grid-template-columns: 1fr;
  }
}
</style>
