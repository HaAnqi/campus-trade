<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { Document, ChatDotRound, Star } from '@element-plus/icons-vue'
import { getOrderDetail, cancelOrder, updateOrderStatus, type OrderItem } from '@/api/orders'
import { ElMessage } from 'element-plus'

const route = useRoute()
const router = useRouter()
const id = computed(() => Number(route.params.id))

const order = ref<OrderItem | null>(null)
const loading = ref(false)
const submitting = ref(false)

const showReviewDialog = ref(false)
const reviewForm = ref({
  rating: 5,
  content: '',
})

const statusMap: Record<string, { label: string; color: string; step: number }> = {
  PendingConfirm: { label: '待确认', color: '#f59e0b', step: 1 },
  InProgress: { label: '进行中', color: '#3b82f6', step: 2 },
  Completed: { label: '已完成', color: '#10b981', step: 3 },
  Cancelled: { label: '已取消', color: '#6b7280', step: 0 },
}

const currentStep = computed(() => {
  if (!order.value) return 0
  return statusMap[order.value.status]?.step || 0
})

const statusText = computed(() => {
  if (!order.value) return ''
  return statusMap[order.value.status]?.label || order.value.status
})

const statusColor = computed(() => {
  if (!order.value) return '#6b7280'
  return statusMap[order.value.status]?.color || '#6b7288'
})

async function loadOrder() {
  loading.value = true
  try {
    order.value = await getOrderDetail(id.value)
  } catch (err) {
    console.error('加载订单失败', err)
  } finally {
    loading.value = false
  }
}

async function handleCancel() {
  if (!confirm('确定要取消此订单吗？')) return
  try {
    await cancelOrder(id.value)
    await loadOrder()
  } catch (err) {
    console.error('取消订单失败', err)
  }
}

async function handleConfirm() {
  if (!confirm('确认完成交易？')) return
  try {
    await updateOrderStatus(id.value, 'Completed')
    await loadOrder()
  } catch (err) {
    console.error('确认完成失败', err)
  }
}

async function handleAccept() {
  if (!confirm('确认接单？')) return
  try {
    await updateOrderStatus(id.value, 'InProgress')
    await loadOrder()
  } catch (err) {
    console.error('接单失败', err)
  }
}

function openReviewDialog() {
  reviewForm.value = { rating: 5, content: '' }
  showReviewDialog.value = true
}

async function submitReview() {
  if (!order.value) return
  submitting.value = true
  try {
    await fetch(`/api/orders/${id.value}/review`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        revieweeId: order.value.sellerId,
        rating: reviewForm.value.rating,
        content: reviewForm.value.content,
      }),
    })
    ElMessage.success('评价成功')
    showReviewDialog.value = false
    await loadOrder()
  } catch (err) {
    console.error('提交评价失败', err)
    ElMessage.error('提交评价失败')
  } finally {
    submitting.value = false
  }
}

function goProduct() {
  if (order.value) {
    router.push({ name: 'product-detail', params: { id: order.value.productId } })
  }
}

onMounted(loadOrder)
</script>

<template>
  <div class="order-detail-page">
    <el-card v-if="loading" shadow="never">
      <el-skeleton :rows="8" animated />
    </el-card>

    <template v-else-if="order">
      <el-card shadow="never" class="status-card">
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
          <el-steps :active="currentStep" align-center>
            <el-step title="提交订单" description="买家下单" />
            <el-step title="卖家确认" description="等待接单" />
            <el-step title="交易进行" description="线下交易" />
            <el-step title="交易完成" description="订单结束" />
          </el-steps>
        </div>
      </el-card>

      <el-row :gutter="16" class="info-row">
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
                <h3 class="product-name">{{ order.productName }}</h3>
                <div class="product-meta">
                  <span class="price">¥{{ order.productPrice.toFixed(2) }}</span>
                  <span class="quantity">x {{ order.quantity }}</span>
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
                {{ order.orderId }}
              </el-descriptions-item>
              <el-descriptions-item label="创建时间">
                {{ new Date(order.createdAt).toLocaleString() }}
              </el-descriptions-item>
              <el-descriptions-item label="更新时间">
                {{ new Date(order.updatedAt).toLocaleString() }}
              </el-descriptions-item>
              <el-descriptions-item label="订单金额">
                <span class="total-amount">¥{{ order.totalAmount.toFixed(2) }}</span>
              </el-descriptions-item>
            </el-descriptions>
          </el-card>
        </el-col>
      </el-row>

      <el-row :gutter="16" class="info-row">
        <el-col :span="12">
          <el-card shadow="never">
            <template #header>
              <span class="card-title">买家信息</span>
            </template>
            <el-descriptions :column="1" border size="small">
              <el-descriptions-item label="买家">
                {{ order.buyerName }}
              </el-descriptions-item>
            </el-descriptions>
          </el-card>
        </el-col>

        <el-col :span="12">
          <el-card shadow="never">
            <template #header>
              <span class="card-title">卖家信息</span>
            </template>
            <el-descriptions :column="1" border size="small">
              <el-descriptions-item label="卖家">
                {{ order.sellerName }}
              </el-descriptions-item>
            </el-descriptions>
            <div class="contact-btn">
              <el-button type="primary" :icon="ChatDotRound" size="small">
                联系卖家
              </el-button>
            </div>
          </el-card>
        </el-col>
      </el-row>

      <el-card shadow="never" class="actions-card">
        <div class="actions">
          <el-button v-if="order.status === 'PendingConfirm'" @click="handleCancel">
            取消订单
          </el-button>
          <el-button
            v-if="order.status === 'PendingConfirm'"
            type="primary"
            @click="handleAccept"
          >
            确认接单
          </el-button>
          <el-button
            v-if="order.status === 'InProgress'"
            type="primary"
            @click="handleConfirm"
          >
            确认完成
          </el-button>
          <el-button
            v-if="order.status === 'Completed'"
            type="warning"
            @click="openReviewDialog"
          >
            <el-icon><Star /></el-icon>
            评价交易
          </el-button>
          <el-button v-if="order.status === 'Completed'" disabled>
            交易已完成
          </el-button>
          <el-button v-if="order.status === 'Cancelled'" disabled>
            订单已取消
          </el-button>
        </div>
      </el-card>
    </template>

    <el-dialog v-model="showReviewDialog" title="交易评价" width="420px">
      <el-form label-width="70px">
        <el-form-item label="评分">
          <el-rate v-model="reviewForm.rating" allow-half />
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
        <el-button type="primary" :loading="submitting" @click="submitReview">提交评价</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
.order-detail-page {
  padding: 20px;
}

.status-card {
  margin-bottom: 16px;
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
  padding: 20px 0;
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

.actions-card {
  margin-top: 16px;
}

.actions {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
}
</style>
