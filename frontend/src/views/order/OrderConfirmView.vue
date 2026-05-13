<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { MapLocation, Clock, Check, Phone, User } from '@element-plus/icons-vue'
import { getOrderDetail } from '@/api/orders'
import { getAddresses } from '@/api/addresses'
import type { AddressItem } from '@/api/addresses'

const route = useRoute()
const orderId = computed(() => Number(route.params.id))

interface Order {
  orderId: number
  productId: number
  productName: string
  productPrice: number
  quantity: number
  status: string
  buyerId: number
  buyerName: string
  sellerId: number
  sellerName: string
  createdAt: string
}

const order = ref<Order | null>(null)
const addresses = ref<AddressItem[]>([])
const buyerAddress = ref<AddressItem | null>(null)
const sellerAddress = ref<AddressItem | null>(null)
const meetingTime = ref('')
const meetingPlace = ref('')
const step = ref(1)
const loading = ref(false)

const statusSteps = [
  { step: 1, title: '订单创建', description: '买家下单' },
  { step: 2, title: '确认地址', description: '双方确认交易地址' },
  { step: 3, title: '约定时间', description: '确认交易时间和地点' },
  { step: 4, title: '完成交易', description: '双方确认完成' },
]

async function loadOrder() {
  loading.value = true
  try {
    order.value = await getOrderDetail(orderId.value)
    await loadAddresses()
  } catch (err) {
    console.error('加载订单失败', err)
  } finally {
    loading.value = false
  }
}

async function loadAddresses() {
  try {
    addresses.value = await getAddresses()
  } catch (err) {
    console.error('加载地址失败', err)
  }
}

function handleConfirmAddress() {
  step.value = 3
}

function handleConfirmMeeting() {
  step.value = 4
}

function formatAddress(addr: AddressItem) {
  return `${addr.province}${addr.city}${addr.district}${addr.detail}`
}

onMounted(loadOrder)
</script>

<template>
  <div class="ct-page">
    <div v-if="loading" class="loading">
      <el-skeleton animated />
    </div>
    <div v-else-if="order" class="confirm-container">
      <div class="steps-bar">
        <el-steps :active="step" align-center>
          <el-step 
            v-for="s in statusSteps" 
            :key="s.step" 
            :title="s.title" 
            :description="s.description"
          />
        </el-steps>
      </div>

      <el-card shadow="never" class="order-card">
        <h2 class="card-title">订单信息</h2>
        <div class="order-info">
          <div class="info-row">
            <span class="label">订单编号</span>
            <span class="value">{{ order.orderId }}</span>
          </div>
          <div class="info-row">
            <span class="label">商品名称</span>
            <span class="value">{{ order.productName }}</span>
          </div>
          <div class="info-row">
            <span class="label">商品价格</span>
            <span class="value ct-price">¥{{ order.productPrice.toFixed(2) }}</span>
          </div>
          <div class="info-row">
            <span class="label">购买数量</span>
            <span class="value">{{ order.quantity }} 件</span>
          </div>
          <div class="info-row">
            <span class="label">订单状态</span>
            <el-badge :class="['status-badge', order.status]" :value="order.status" />
          </div>
        </div>
      </el-card>

      <el-row :gutter="16">
        <el-col :xs="24" :md="12">
          <el-card shadow="never" class="address-card buyer">
            <div class="card-header">
              <User class="icon" />
              <h3 class="card-title">买家信息</h3>
            </div>
            <div class="address-content">
              <div class="user-info">
                <span class="name">{{ order.buyerName }}</span>
                <span class="role">买家</span>
              </div>
              <div v-if="buyerAddress" class="address-detail">
                <div class="address-header">
                  <MapLocation class="icon" />
                  <span class="title">交易地址</span>
                </div>
                <p class="address-text">{{ formatAddress(buyerAddress) }}</p>
                <div class="contact">
                  <Phone class="icon" />
                  <span>{{ buyerAddress.phone }}</span>
                </div>
              </div>
              <div v-else class="no-address">
                <p>暂无地址信息</p>
              </div>
            </div>
          </el-card>
        </el-col>

        <el-col :xs="24" :md="12">
          <el-card shadow="never" class="address-card seller">
            <div class="card-header">
              <User class="icon" />
              <h3 class="card-title">卖家信息</h3>
            </div>
            <div class="address-content">
              <div class="user-info">
                <span class="name">{{ order.sellerName }}</span>
                <span class="role">卖家</span>
              </div>
              <div v-if="sellerAddress" class="address-detail">
                <div class="address-header">
                  <MapLocation class="icon" />
                  <span class="title">交易地址</span>
                </div>
                <p class="address-text">{{ formatAddress(sellerAddress) }}</p>
                <div class="contact">
                  <Phone class="icon" />
                  <span>{{ sellerAddress.phone }}</span>
                </div>
              </div>
              <div v-else class="no-address">
                <p>暂无地址信息</p>
              </div>
            </div>
          </el-card>
        </el-col>
      </el-row>

      <el-card v-if="step >= 3" shadow="never" class="meeting-card">
        <div class="card-header">
          <Clock class="icon" />
          <h3 class="card-title">约定交易时间和地点</h3>
        </div>
        <el-form label-width="100px">
          <el-form-item label="交易时间">
            <el-input 
              v-model="meetingTime" 
              type="datetime-local" 
              placeholder="选择交易时间"
            />
          </el-form-item>
          <el-form-item label="交易地点">
            <el-input 
              v-model="meetingPlace" 
              placeholder="输入具体交易地点（如教学楼A栋楼下）"
            />
          </el-form-item>
        </el-form>
      </el-card>

      <el-card v-if="step === 4" shadow="never" class="confirm-card">
        <div class="confirm-header">
          <CheckCirclePlus class="success-icon" />
          <h3 class="card-title">交易确认</h3>
        </div>
        <div class="confirm-content">
          <div class="summary">
            <p>双方已确认以下交易信息：</p>
            <div class="summary-item">
              <span class="label">交易时间：</span>
              <span class="value">{{ meetingTime || '未设置' }}</span>
            </div>
            <div class="summary-item">
              <span class="label">交易地点：</span>
              <span class="value">{{ meetingPlace || '未设置' }}</span>
            </div>
          </div>
          <div class="agreement">
            <el-checkbox>我已确认以上信息，同意进行交易</el-checkbox>
          </div>
        </div>
      </el-card>

      <div class="action-buttons">
        <el-button 
          v-if="step === 2" 
          type="primary" 
          @click="handleConfirmAddress"
        >
          确认地址，进入下一步
        </el-button>
        <el-button 
          v-if="step === 3" 
          type="primary" 
          @click="handleConfirmMeeting"
        >
          确认时间地点
        </el-button>
        <el-button 
          v-if="step === 4" 
          type="success" 
          :icon="Check"
        >
          完成交易
        </el-button>
      </div>
    </div>

    <el-empty v-else description="订单不存在" />
  </div>
</template>

<style scoped>
.confirm-container {
  max-width: 800px;
  margin: 0 auto;
}

.steps-bar {
  margin-bottom: 24px;
}

.card-title {
  font-size: 16px;
  font-weight: 600;
  margin: 0 0 16px;
}

.card-header {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 16px;
}

.card-header .icon {
  font-size: 18px;
  color: var(--ct-primary);
}

.order-card {
  margin-bottom: 20px;
}

.order-info {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.info-row {
  display: flex;
  justify-content: space-between;
  padding: 8px 0;
  border-bottom: 1px solid #f5f5f5;
}

.info-row:last-child {
  border-bottom: none;
}

.label {
  color: #999;
}

.value {
  font-weight: 500;
}

.status-badge {
  font-size: 12px;
  padding: 4px 12px;
  border-radius: 20px;
}

.status-badge.Pending {
  background: #fff7e6;
  color: #e6a23c;
}

.status-badge.Confirmed {
  background: #e8f5e9;
  color: #67c23a;
}

.status-badge.Completed {
  background: #f0f5ff;
  color: #1890ff;
}

.address-card {
  height: 100%;
}

.address-card.buyer {
  border-left: 4px solid var(--ct-primary);
}

.address-card.seller {
  border-left: 4px solid var(--ct-success);
}

.user-info {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 16px;
}

.user-info .name {
  font-weight: 600;
  font-size: 16px;
}

.user-info .role {
  padding: 4px 12px;
  border-radius: 20px;
  font-size: 12px;
}

.buyer .user-info .role {
  background: var(--ct-primary-light);
  color: var(--ct-primary);
}

.seller .user-info .role {
  background: #e8f5e9;
  color: var(--ct-success);
}

.address-detail {
  background: #fafafa;
  padding: 16px;
  border-radius: 8px;
}

.address-header {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 8px;
}

.address-header .icon {
  font-size: 14px;
  color: var(--ct-primary);
}

.address-header .title {
  font-size: 14px;
  font-weight: 600;
}

.address-text {
  margin: 0 0 12px;
  color: #666;
  line-height: 1.6;
}

.contact {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 14px;
  color: #666;
}

.contact .icon {
  font-size: 14px;
}

.no-address {
  padding: 20px;
  text-align: center;
  color: #999;
  background: #fafafa;
  border-radius: 8px;
}

.meeting-card {
  margin-bottom: 20px;
}

.meeting-card :deep(.el-form-item) {
  margin-bottom: 16px;
}

.confirm-card {
  margin-bottom: 20px;
  text-align: center;
}

.confirm-header {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 12px;
  margin-bottom: 20px;
}

.success-icon {
  font-size: 48px;
  color: var(--ct-success);
}

.confirm-content {
  padding: 20px;
}

.summary {
  background: #fafafa;
  padding: 16px;
  border-radius: 8px;
  margin-bottom: 20px;
}

.summary p {
  margin: 0 0 12px;
  font-weight: 600;
}

.summary-item {
  display: flex;
  justify-content: space-between;
  padding: 8px 0;
  border-bottom: 1px solid #e8e8e8;
}

.summary-item:last-child {
  border-bottom: none;
}

.summary-item .label {
  color: #666;
}

.summary-item .value {
  font-weight: 500;
}

.agreement {
  text-align: left;
}

.action-buttons {
  display: flex;
  justify-content: center;
  gap: 12px;
  margin-top: 24px;
}

.action-buttons :deep(.el-button) {
  padding: 12px 32px;
  font-size: 16px;
}

.loading {
  padding: 40px;
}
</style>
