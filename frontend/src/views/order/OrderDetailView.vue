<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { Document, ChatDotRound, Star } from '@element-plus/icons-vue'
import { 
  getOrderDetail, 
  cancelOrder, 
  sellerConfirm, 
  buyerComplete,
  sellerCompleteOrder,
  submitReview as submitOrderReview,
  getProductStatusLabel,
  type OrderDetail 
} from '@/api/orders'
import { getUserBrief } from '@/api/users'
import { formatApiDateTime } from '@/utils/date'
import { ElMessage } from 'element-plus'
import { getUserIdFromToken } from '@/utils/jwt'

const route = useRoute()
const router = useRouter()
const id = computed(() => Number(route.params.id))

const order = ref<OrderDetail | null>(null)
const loading = ref(false)
const submitting = ref(false)

const showReviewDialog = ref(false)
const showConfirmDialog = ref(false)
const reviewForm = ref({
  rating: 5,
  content: '',
})

const currentUserId = getUserIdFromToken()

const statusMap: Record<string, { label: string; color: string; step: number }> = {
  PendingConfirm: { label: '待确认', color: '#f59e0b', step: 1 },
  InProgress: { label: '交易中', color: '#3b82f6', step: 2 },
  Completed: { label: '已完成', color: '#10b981', step: 3 },
  Cancelled: { label: '已取消', color: '#6b7280', step: -1 },
}

const paymentStatusMap: Record<string, { label: string; color: string }> = {
  Unpaid: { label: '未支付', color: '#f59e0b' },
  Paid: { label: '已支付', color: '#10b981' },
}

const paymentMethodMap: Record<string, string> = {
  Offline: '线下交易',
  Alipay: '支付宝',
  WeChatPay: '微信支付',
  BankTransfer: '银行转账',
}

const productStatusMap: Record<string, { label: string; type: 'success' | 'info' | 'warning' | 'danger' }> = {
  PendingReview: { label: '待审核', type: 'warning' },
  OnShelf: { label: '在售', type: 'success' },
  OffShelf: { label: '已下架', type: 'info' },
  SoldOut: { label: '已售出', type: 'danger' },
}

function getOrderStatus() {
  if (!order.value) return ''
  return order.value.status
}

const currentStep = computed(() => {
  if (!order.value) return 0
  const status = getOrderStatus()
  if (status === 'PendingConfirm') return 1
  if (status === 'InProgress') {
    if (order.value.buyerCompleteConfirmed || order.value.sellerCompleteConfirmed) return 3
    return 2
  }
  if (status === 'Completed') return 4
  return 0
})

const statusText = computed(() => {
  if (!order.value) return ''
  const status = getOrderStatus()
  return statusMap[status]?.label || status
})

const statusColor = computed(() => {
  if (!order.value) return '#6b7280'
  const status = getOrderStatus()
  return statusMap[status]?.color || '#6b7288'
})

const isBuyer = computed(() => order.value != null && order.value.buyerId === currentUserId)

const isSeller = computed(() => order.value != null && order.value.sellerId === currentUserId)

const canCancel = computed(() => {
  if (!order.value) return false
  const status = getOrderStatus()
  return isBuyer.value && (status === 'PendingConfirm' || status === 'InProgress')
})

const canConfirm = computed(() => {
  if (!order.value) return false
  const status = getOrderStatus()
  return isSeller.value && status === 'PendingConfirm'
})

const canBuyerComplete = computed(() => {
  if (!order.value) return false
  return isBuyer.value && getOrderStatus() === 'InProgress' && !order.value.buyerCompleteConfirmed
})

const canSellerComplete = computed(() => {
  if (!order.value) return false
  return isSeller.value && getOrderStatus() === 'InProgress' && !order.value.sellerCompleteConfirmed
})

const canReview = computed(() => {
  if (!order.value) return false
  return getOrderStatus() === 'Completed' && !order.value.hasReviewed
})

const reviewTargetName = computed(() => {
  if (!order.value) return ''
  return isBuyer.value ? order.value.sellerName : order.value.buyerName
})

const reviewTargetId = computed(() => {
  if (!order.value) return 0
  return isBuyer.value ? order.value.sellerId : order.value.buyerId
})

const reviewQuickTags = ['交易顺利', '描述相符', '态度友好', '发货及时', '沟通顺畅']

const tradeFlowSteps = [
  { icon: '📝', title: '提交订单', desc: '买家填写交易地点并下单' },
  { icon: '✅', title: '卖家确认', desc: '卖家接单后进入交易中' },
  { icon: '🤝', title: '校内面交', desc: '按约定时间地点当面交易' },
  { icon: '🎉', title: '双方确认', desc: '买家与卖家均确认后订单结束' },
]

const completeStatusText = computed(() => {
  if (!order.value || getOrderStatus() !== 'InProgress') return ''
  const b = order.value.buyerCompleteConfirmed
  const s = order.value.sellerCompleteConfirmed
  if (b && s) return '双方已确认，订单即将完成'
  if (b && !s) return '买家已确认完成，等待卖家确认'
  if (!b && s) return '卖家已确认完成，等待买家确认'
  return '面交完成后，请买卖双方分别点击「确认完成」'
})

async function loadOrder(silent = false) {
  if (!silent) loading.value = true
  try {
    const prevStatus = order.value?.status
    const detail = await getOrderDetail(id.value)
    if (!detail.buyerName || !detail.sellerName) {
      try {
        const [buyer, seller] = await Promise.all([
          detail.buyerName ? null : getUserBrief(detail.buyerId),
          detail.sellerName ? null : getUserBrief(detail.sellerId),
        ])
        if (buyer) {
          detail.buyerName = buyer.username
          detail.buyerStudentId = buyer.studentId
        }
        if (seller) {
          detail.sellerName = seller.username
          detail.sellerStudentId = seller.studentId
        }
      } catch {
        /* fallback optional */
      }
    }
    order.value = detail
    if (silent && prevStatus && order.value && prevStatus !== order.value.status) {
      ElMessage.success(`订单状态已更新为：${statusMap[order.value.status]?.label || order.value.status}`)
    }
  } catch (err) {
    console.error('加载订单失败', err)
    if (!silent) ElMessage.error('加载订单失败')
  } finally {
    if (!silent) loading.value = false
  }
}

async function handleCancel() {
  if (!confirm('确定要取消此订单吗？')) return
  submitting.value = true
  try {
    await cancelOrder(id.value)
    ElMessage.success('订单已取消')
    await loadOrder()
    window.dispatchEvent(new CustomEvent('trade-updated'))
  } catch (err) {
    console.error('取消订单失败', err)
    ElMessage.error('取消订单失败')
  } finally {
    submitting.value = false
  }
}

async function handleSellerConfirm() {
  showConfirmDialog.value = true
}

async function confirmSellerAccept() {
  submitting.value = true
  try {
    await sellerConfirm(id.value)
    showConfirmDialog.value = false
    ElMessage.success('接单成功！订单已进入交易中，请与买家联系安排交易')
    await loadOrder()
    window.dispatchEvent(new CustomEvent('trade-updated'))
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '接单失败')
  } finally {
    submitting.value = false
  }
}

async function handleBuyerComplete() {
  if (!confirm('确认您已完成面交？确认后还需等待卖家确认，双方均确认后订单才会结束。')) return
  submitting.value = true
  try {
    await buyerComplete(id.value)
    ElMessage.success('您已确认完成，等待卖家确认')
    await loadOrder()
    window.dispatchEvent(new CustomEvent('trade-updated'))
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '确认失败')
  } finally {
    submitting.value = false
  }
}

async function handleSellerComplete() {
  if (!confirm('确认您已完成面交？确认后还需等待买家确认，双方均确认后订单才会结束。')) return
  submitting.value = true
  try {
    await sellerCompleteOrder(id.value)
    ElMessage.success('您已确认完成，等待买家确认')
    await loadOrder()
    window.dispatchEvent(new CustomEvent('trade-updated'))
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '确认失败')
  } finally {
    submitting.value = false
  }
}

function appendReviewTag(tag: string) {
  if (reviewForm.value.content.includes(tag)) return
  reviewForm.value.content = reviewForm.value.content
    ? `${reviewForm.value.content}，${tag}`
    : tag
}

function openReviewDialog() {
  if (order.value?.hasReviewed) {
    ElMessage.info('您已评价过此订单')
    return
  }
  reviewForm.value = { rating: 5, content: '' }
  showReviewDialog.value = true
}

async function handleSubmitReview() {
  if (!order.value) return
  submitting.value = true
  try {
    await submitOrderReview(id.value, {
      revieweeId: reviewTargetId.value,
      rating: Math.round(reviewForm.value.rating),
      content: reviewForm.value.content,
    })
    ElMessage.success('评价成功')
    showReviewDialog.value = false
    if (order.value) order.value.hasReviewed = true
    await loadOrder()
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '提交评价失败')
  } finally {
    submitting.value = false
  }
}

function goProduct() {
  if (order.value) {
    router.push({ name: 'product-detail', params: { id: (order.value as any).ProductId || order.value.productId } })
  }
}

function goMessages() {
  if (order.value) {
    const targetUserId = isBuyer.value 
      ? ((order.value as any).SellerId || order.value.sellerId)
      : ((order.value as any).BuyerId || order.value.buyerId)
    router.push({ name: 'profile-messages', query: { userId: targetUserId } })
  }
}

function onTradeUpdated() {
  loadOrder(true)
}

function onVisibilityChange() {
  if (document.visibilityState === 'visible') {
    loadOrder(true)
  }
}

let pollTimer: ReturnType<typeof setInterval> | null = null

onMounted(() => {
  loadOrder()
  window.addEventListener('trade-updated', onTradeUpdated)
  document.addEventListener('visibilitychange', onVisibilityChange)
  pollTimer = setInterval(() => {
    if (!order.value) return
    const status = order.value.status
    if (status === 'PendingConfirm' || status === 'InProgress') {
      loadOrder(true)
    }
  }, 3000)
})

onUnmounted(() => {
  window.removeEventListener('trade-updated', onTradeUpdated)
  document.removeEventListener('visibilitychange', onVisibilityChange)
  if (pollTimer) clearInterval(pollTimer)
})
</script>

<template>
  <div class="order-detail-page">
    <div class="page-deco" aria-hidden="true">
      <span class="deco-blob b1" />
      <span class="deco-blob b2" />
      <span class="deco-float">📦</span>
      <span class="deco-float f2">🤝</span>
    </div>

    <el-card v-if="loading" shadow="never" class="slide-up">
      <el-skeleton :rows="8" animated />
    </el-card>

    <template v-else-if="order">
      <el-card shadow="never" class="status-card slide-up" :key="getOrderStatus()">
        <div class="status-header">
          <div class="status-info">
            <span class="status-label">订单状态</span>
            <span class="status-value" :style="{ color: statusColor }">{{ statusText }}</span>
          </div>
          <el-tag :color="statusColor" effect="dark" size="large">
            {{ statusText }}
          </el-tag>
        </div>

        <div class="status-timeline">
          <el-steps :active="currentStep" finish-status="success" align-center>
            <el-step title="提交订单" description="买家下单" />
            <el-step title="卖家确认" description="等待接单" />
            <el-step title="面交交易" description="约定交易" />
            <el-step title="双方确认" description="共同确认完成" />
          </el-steps>
        </div>
        <el-alert
          v-if="getOrderStatus() === 'InProgress'"
          type="success"
          show-icon
          :closable="false"
          title="交易进行中"
          :description="completeStatusText"
          class="status-alert"
        />
        <div v-if="getOrderStatus() === 'InProgress'" class="confirm-status-row">
          <el-tag :type="order.buyerCompleteConfirmed ? 'success' : 'info'" effect="plain">
            买家确认：{{ order.buyerCompleteConfirmed ? '已完成' : '待确认' }}
          </el-tag>
          <el-tag :type="order.sellerCompleteConfirmed ? 'success' : 'info'" effect="plain">
            卖家确认：{{ order.sellerCompleteConfirmed ? '已完成' : '待确认' }}
          </el-tag>
        </div>
      </el-card>

      <el-card shadow="never" class="info-row trade-flow-card slide-up delay-1">
        <template #header>
          <span class="card-title">交易流程 · 校内面交</span>
        </template>
        <p class="flow-tip">本平台暂不支持真实线上支付，请按以下步骤完成校内二手交易。</p>
        <div class="flow-grid">
          <div
            v-for="(step, idx) in tradeFlowSteps"
            :key="step.title"
            :class="['flow-step', { active: currentStep >= idx + 1, current: currentStep === idx + 1 }]"
          >
            <span class="flow-icon">{{ step.icon }}</span>
            <strong>{{ step.title }}</strong>
            <span class="flow-desc">{{ step.desc }}</span>
          </div>
        </div>
      </el-card>

      <el-row :gutter="16" class="info-row slide-up delay-2">
        <el-col :span="14">
          <el-card shadow="never">
            <template #header>
              <span class="card-title">商品信息</span>
            </template>
            <div class="product-info" @click="goProduct">
              <div class="product-image">
                <el-icon :size="48"><Document /></el-icon>
              </div>
              <div class="product-details">
                <h3 class="product-name">{{ (order as any).ProductTitle || order.productTitle }}</h3>
                <div class="product-meta">
                  <span class="price">¥{{ ((order as any).Price || order.price).toFixed(2) }}</span>
                  <span class="quantity">x {{ (order as any).Quantity || order.quantity }}</span>
                  <el-tag
                    v-if="order.productStatus"
                    size="small"
                    :type="productStatusMap[order.productStatus]?.type ?? 'info'"
                  >
                    商品：{{ getProductStatusLabel(order.productStatus) }}
                  </el-tag>
                </div>
              </div>
            </div>
          </el-card>
        </el-col>

        <el-col :span="10">
          <el-card shadow="never">
            <template #header>
              <span class="card-title">订单信息</span>
            </template>
            <el-descriptions :column="1" border size="small">
              <el-descriptions-item label="订单编号">
                #{{ (order as any).OrderId || order.orderId }}
              </el-descriptions-item>
              <el-descriptions-item label="创建时间">
                {{ formatApiDateTime(String((order as Record<string, unknown>).CreatedAt || order.createdAt || '')) }}
              </el-descriptions-item>
              <el-descriptions-item label="订单金额">
                <span class="total-amount">¥{{ ((order as any).TotalAmount || order.totalAmount).toFixed(2) }}</span>
              </el-descriptions-item>
              <el-descriptions-item label="支付状态">
                <el-tag :color="paymentStatusMap[(order as any).PaymentStatus || order.paymentStatus]?.color || 'gray'">
                  {{ paymentStatusMap[(order as any).PaymentStatus || order.paymentStatus]?.label || ((order as any).PaymentStatus || order.paymentStatus) }}
                </el-tag>
              </el-descriptions-item>
              <el-descriptions-item label="支付方式">
                {{ paymentMethodMap[((order as any).PaymentMethod || order.paymentMethod)] || ((order as any).PaymentMethod || order.paymentMethod) }}
              </el-descriptions-item>
            </el-descriptions>
          </el-card>
        </el-col>
      </el-row>

      <el-row :gutter="16" class="info-row slide-up delay-2">
        <el-col :span="12">
          <el-card shadow="never">
            <template #header>
              <span class="card-title">{{ isBuyer ? '我是买家' : '买家信息' }}</span>
            </template>
            <el-descriptions :column="1" border size="small">
              <el-descriptions-item label="用户名">{{ order.buyerName || '—' }}</el-descriptions-item>
              <el-descriptions-item label="学号">{{ order.buyerStudentId || '—' }}</el-descriptions-item>
            </el-descriptions>
          </el-card>
        </el-col>

        <el-col :span="12">
          <el-card shadow="never">
            <template #header>
              <span class="card-title">{{ isSeller ? '我是卖家' : '卖家信息' }}</span>
            </template>
            <el-descriptions :column="1" border size="small">
              <el-descriptions-item label="用户名">{{ order.sellerName || '—' }}</el-descriptions-item>
              <el-descriptions-item label="学号">{{ order.sellerStudentId || '—' }}</el-descriptions-item>
            </el-descriptions>
            <div class="contact-btn">
              <el-button type="primary" :icon="ChatDotRound" size="small" @click="goMessages">
                联系对方
              </el-button>
            </div>
          </el-card>
        </el-col>
      </el-row>

      <el-card shadow="never">
        <template #header>
          <span class="card-title">交易信息</span>
        </template>
        <el-descriptions :column="2" border size="small">
          <el-descriptions-item label="交易地点">
            {{ (order as any).TradeLocation || order.tradeLocation || '未指定' }}
          </el-descriptions-item>
          <el-descriptions-item label="交易时间">
            {{ (order.tradeTime || (order as Record<string, unknown>).TradeTime) ? formatApiDateTime(String(order.tradeTime || (order as Record<string, unknown>).TradeTime)) : '未指定' }}
          </el-descriptions-item>
          <el-descriptions-item label="备注" :span="2">
            {{ ((order as any).Remark || order.remark) || '无' }}
          </el-descriptions-item>
          <template v-if="isSeller && (order.contactQq || order.contactWeChat || order.contactPhone)">
            <el-descriptions-item label="买家 QQ">
              {{ order.contactQq || '—' }}
            </el-descriptions-item>
            <el-descriptions-item label="买家微信">
              {{ order.contactWeChat || '—' }}
            </el-descriptions-item>
            <el-descriptions-item label="买家电话" :span="2">
              {{ order.contactPhone || '—' }}
            </el-descriptions-item>
          </template>
        </el-descriptions>
      </el-card>

      <el-card v-if="getOrderStatus() === 'Completed'" shadow="never" class="review-card slide-up delay-3">
        <div class="review-card-head">
          <div>
            <h3 class="review-card-title">交易评价</h3>
            <p class="review-card-desc">为本次交易的{{ isBuyer ? '卖家' : '买家' }}「{{ reviewTargetName }}」打个分吧，好评会提升对方信用分（百分制）</p>
          </div>
          <el-rate :model-value="5" disabled />
        </div>
        <div class="review-card-actions">
          <el-button type="primary" size="large" @click="openReviewDialog">
            <el-icon><Star /></el-icon>
            评价交易
          </el-button>
        </div>
      </el-card>

      <el-card shadow="never" class="actions-card slide-up delay-3">
        <div class="actions">
          <el-button 
            v-if="canCancel" 
            type="danger" 
            :loading="submitting"
            @click="handleCancel"
          >
            取消订单
          </el-button>
          <el-button
            v-if="canConfirm"
            type="primary"
            :loading="submitting"
            @click="handleSellerConfirm"
          >
            确认接单
          </el-button>
          <el-button
            v-if="canBuyerComplete"
            type="primary"
            :loading="submitting"
            @click="handleBuyerComplete"
          >
            买家确认完成
          </el-button>
          <el-button
            v-if="canSellerComplete"
            type="primary"
            :loading="submitting"
            @click="handleSellerComplete"
          >
            卖家确认完成
          </el-button>
          <el-button
            v-if="canReview"
            type="primary"
            plain
            @click="openReviewDialog"
          >
            <el-icon><Star /></el-icon>
            评价
          </el-button>
          <el-tag
            v-if="getOrderStatus() === 'Completed' && order?.hasReviewed"
            type="info"
            effect="plain"
          >
            您已评价过此订单
          </el-tag>
          <el-tag v-if="getOrderStatus() === 'Completed'" type="success" effect="plain">
            交易已完成
          </el-tag>
          <el-button 
            v-if="getOrderStatus() === 'Cancelled'" 
            disabled
          >
            订单已取消
          </el-button>
        </div>
      </el-card>
    </template>

    <el-dialog v-model="showReviewDialog" title="交易评价" width="480px" class="review-dialog">
      <div class="review-target">
        <span>评价对象</span>
        <strong>{{ reviewTargetName }}</strong>
        <el-tag size="small" type="info">{{ isBuyer ? '卖家' : '买家' }}</el-tag>
      </div>
      <el-form label-width="70px">
        <el-form-item label="评分">
          <el-rate v-model="reviewForm.rating" allow-half show-text :texts="['很差', '较差', '一般', '满意', '非常满意']" />
        </el-form-item>
        <el-form-item label="快捷语">
          <div class="review-tags">
            <el-tag
              v-for="tag in reviewQuickTags"
              :key="tag"
              class="review-tag"
              effect="plain"
              @click="appendReviewTag(tag)"
            >
              {{ tag }}
            </el-tag>
          </div>
        </el-form-item>
        <el-form-item label="评价内容">
          <el-input
            v-model="reviewForm.content"
            type="textarea"
            :rows="4"
            placeholder="请分享您的交易体验..."
            maxlength="200"
            show-word-limit
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showReviewDialog = false">取消</el-button>
        <el-button type="primary" :loading="submitting" @click="handleSubmitReview">提交评价</el-button>
      </template>
    </el-dialog>

    <el-dialog
      v-model="showConfirmDialog"
      title="确认接单"
      width="440px"
      class="confirm-dialog"
      align-center
    >
      <p class="confirm-text">
        确认接受此订单？接单后请与买家联系，安排线下或线上交易。
      </p>
      <template #footer>
        <el-button @click="showConfirmDialog = false">再想想</el-button>
        <el-button type="primary" :loading="submitting" @click="confirmSellerAccept">确认接单</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
.order-detail-page {
  padding: 20px;
  max-width: 1100px;
  margin: 0 auto;
}

.confirm-text {
  margin: 0;
  line-height: 1.7;
  color: #475569;
  font-size: 15px;
}

:deep(.confirm-dialog .el-dialog) {
  border-radius: 16px;
}

:deep(.confirm-dialog .el-dialog__header) {
  padding-bottom: 8px;
}

:deep(.confirm-dialog .el-dialog__title) {
  font-weight: 600;
  color: #1e293b;
}

.status-card {
  margin-bottom: 16px;
  background: var(--ct-gradient-card);
  border: 1px solid var(--ct-border);
  box-shadow: var(--ct-shadow-lg);
  border-radius: var(--ct-radius-lg);
}

.info-row :deep(.el-card) {
  background: rgba(255, 255, 255, 0.92);
  border: 1px solid var(--ct-border);
  border-radius: var(--ct-radius-md);
  box-shadow: var(--ct-shadow-md);
  transition: box-shadow 0.2s;
}

.info-row :deep(.el-card:hover) {
  box-shadow: var(--ct-shadow-lg);
}

.card-title {
  font-weight: 600;
  color: var(--ct-primary-dark);
}

.status-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 24px;
}

.status-info {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.status-label {
  font-size: 14px;
  color: var(--ct-text-secondary);
}

.status-value {
  font-size: 24px;
  font-weight: 600;
}

.status-timeline {
  padding: 20px 0 8px;
}

.status-alert {
  margin-top: 16px;
}

.confirm-status-row {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
  margin-top: 12px;
}

.card-title {
  font-size: 16px;
  font-weight: 600;
  color: var(--ct-text-primary);
}

.info-row {
  margin-bottom: 16px;
}

.product-info {
  display: flex;
  gap: 16px;
  cursor: pointer;
  padding: 12px;
  border-radius: var(--ct-radius-md);
  transition: background 0.2s;
}

.product-info:hover {
  background: var(--ct-bg-hover);
}

.product-image {
  width: 80px;
  height: 80px;
  background: linear-gradient(135deg, #f0f7ff 0%, #fdf2f8 100%);
  border-radius: var(--ct-radius-md);
  display: flex;
  align-items: center;
  justify-content: center;
  color: var(--ct-primary);
}

.product-details {
  flex: 1;
}

.product-name {
  font-size: 16px;
  font-weight: 500;
  color: var(--ct-text-primary);
  margin: 0 0 8px 0;
}

.product-meta {
  display: flex;
  gap: 16px;
  align-items: baseline;
}

.price {
  font-size: 18px;
  font-weight: 600;
  color: #ef4444;
}

.quantity {
  font-size: 14px;
  color: var(--ct-text-secondary);
}

.total-amount {
  font-size: 16px;
  font-weight: 600;
  color: #ef4444;
}

.contact-btn {
  margin-top: 12px;
}

.review-card {
  margin-top: 16px;
  background: linear-gradient(135deg, rgba(255, 251, 235, 0.95), rgba(255, 255, 255, 0.98));
  border: 1px solid rgba(251, 191, 36, 0.25);
}

.review-card-head {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: 16px;
  margin-bottom: 16px;
}

.review-card-title {
  margin: 0 0 6px;
  font-size: 18px;
  color: #92400e;
}

.review-card-desc {
  margin: 0;
  font-size: 13px;
  color: #78716c;
  line-height: 1.6;
}

.review-card-actions {
  display: flex;
  justify-content: flex-end;
}

.review-target {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 16px;
  padding: 12px 14px;
  border-radius: 12px;
  background: #f8fafc;
  color: #64748b;
  font-size: 13px;
}

.review-target strong {
  color: #1e293b;
}

.review-tags {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

.review-tag {
  cursor: pointer;
}

.actions-card {
  margin-top: 16px;
}

.actions {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
}

.order-detail-page {
  position: relative;
  overflow: hidden;
}

.page-deco {
  position: absolute;
  inset: 0;
  pointer-events: none;
  z-index: 0;
  overflow: hidden;
}

.order-detail-page > :not(.page-deco) {
  position: relative;
  z-index: 1;
}

.deco-blob {
  position: absolute;
  border-radius: 50%;
  filter: blur(40px);
  opacity: 0.35;
}

.deco-blob.b1 {
  width: 220px;
  height: 220px;
  background: #c4b5fd;
  top: -40px;
  right: 10%;
}

.deco-blob.b2 {
  width: 180px;
  height: 180px;
  background: #fbcfe8;
  bottom: 10%;
  left: -40px;
}

.deco-float {
  position: absolute;
  font-size: 32px;
  opacity: 0.2;
  animation: float-soft 6s ease-in-out infinite;
}

.deco-float.f2 {
  right: 8%;
  bottom: 25%;
  animation-delay: -3s;
}

@keyframes float-soft {
  0%, 100% { transform: translateY(0) rotate(0deg); }
  50% { transform: translateY(-12px) rotate(6deg); }
}

@keyframes slide-up-in {
  from { opacity: 0; transform: translateY(18px); }
  to { opacity: 1; transform: translateY(0); }
}

.slide-up {
  animation: slide-up-in 0.55s cubic-bezier(0.22, 1, 0.36, 1) both;
}

.delay-1 { animation-delay: 0.08s; }
.delay-2 { animation-delay: 0.16s; }
.delay-3 { animation-delay: 0.24s; }

.trade-flow-card {
  margin-bottom: 16px;
}

.flow-tip {
  margin: 0 0 16px;
  color: #64748b;
  font-size: 13px;
}

.flow-grid {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 12px;
}

.flow-step {
  padding: 14px 12px;
  border-radius: 14px;
  border: 1px solid rgba(139, 92, 246, 0.15);
  background: rgba(255, 255, 255, 0.6);
  text-align: center;
  transition: transform 0.25s, box-shadow 0.25s, border-color 0.25s;
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.flow-step.active {
  border-color: rgba(139, 92, 246, 0.45);
  background: linear-gradient(145deg, rgba(237, 233, 254, 0.8), rgba(255, 255, 255, 0.95));
}

.flow-step.current {
  transform: translateY(-4px);
  box-shadow: var(--ct-shadow-md);
}

.flow-icon {
  font-size: 28px;
}

.flow-step strong {
  font-size: 13px;
  color: #4338ca;
}

.flow-desc {
  font-size: 11px;
  color: #94a3b8;
  line-height: 1.4;
}

@media (max-width: 768px) {
  .flow-grid {
    grid-template-columns: repeat(2, 1fr);
  }
}
</style>
