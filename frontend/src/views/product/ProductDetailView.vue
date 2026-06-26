<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { List, Message, ShoppingCart } from '@element-plus/icons-vue'
import { getProductDetail, getProductReviews, type ProductReview } from '@/api/products'
import { toggleFavorite, checkFavorite } from '@/api/favorites'
import { getComments, createComment, type CommentItem } from '@/api/comments'
import { createOrder } from '@/api/orders'
import EmojiPicker from '@/components/common/EmojiPicker.vue'
import { resolveMediaUrl } from '@/utils/media'
import { formatApiDateTime } from '@/utils/date'

const route = useRoute()
const router = useRouter()
const id = computed(() => Number(route.params.id))

interface ProductDetail {
  productId: number
  sellerId: number
  sellerName: string
  sellerStudentId: string
  title: string
  description: string
  price: number
  quantity: number
  status: string
  views: number
  campus?: string
  preferredTradeLocation?: string
  imageUrls: string[]
}

const product = ref<ProductDetail | null>(null)
const currentImageIndex = ref(0)
const isFavorited = ref(false)
const comments = ref<CommentItem[]>([])
const productReviews = ref<ProductReview[]>([])
const newComment = ref('')
const replyCommentId = ref<number | null>(null)
const replyContent = ref('')
const loading = ref(true)
const showOrderDialog = ref(false)
const orderSubmitting = ref(false)
const orderForm = ref({
  quantity: 1,
  tradeLocation: '',
  tradeTime: '',
  remark: '',
  paymentMethod: 'Offline' as string,
  contactQq: '',
  contactWeChat: '',
  contactPhone: '',
})
const showCommentEmoji = ref(false)
const showReplyEmoji = ref(false)

const canOrder = computed(
  () => product.value?.status === 'OnShelf' && (product.value?.quantity ?? 0) > 0,
)

const orderTotal = computed(() => (product.value?.price ?? 0) * orderForm.value.quantity)

async function loadProduct() {
  loading.value = true
  try {
    product.value = await getProductDetail(id.value)
    const hasToken = localStorage.getItem('access_token')
    if (hasToken) {
      const res = await checkFavorite(id.value)
      isFavorited.value = res.isFavorited
    }
    await loadComments()
    try {
      productReviews.value = await getProductReviews(id.value)
    } catch {
      productReviews.value = []
    }
  } catch (err) {
    console.error('加载商品失败', err)
  } finally {
    loading.value = false
  }
}

async function loadComments() {
  try {
    comments.value = await getComments(id.value)
  } catch (err) {
    console.error('加载留言失败', err)
  }
}

async function handleFavorite() {
  if (!localStorage.getItem('access_token')) {
    router.push({ name: 'login', query: { redirect: route.fullPath } })
    return
  }
  try {
    const res = await toggleFavorite(id.value)
    isFavorited.value = res.isFavorited
  } catch (err) {
    console.error('收藏失败', err)
  }
}

async function handleSubmitComment() {
  if (!newComment.value.trim()) return
  if (!localStorage.getItem('access_token')) {
    router.push({ name: 'login', query: { redirect: route.fullPath } })
    return
  }
  try {
    await createComment(id.value, newComment.value.trim())
    newComment.value = ''
    await loadComments()
  } catch (err) {
    console.error('发布留言失败', err)
  }
}

async function handleReply(parentId: number) {
  if (!replyContent.value.trim()) return
  try {
    await createComment(id.value, replyContent.value.trim(), parentId)
    replyContent.value = ''
    replyCommentId.value = null
    await loadComments()
  } catch (err) {
    console.error('回复失败', err)
  }
}

function showReplyInput(commentId: number) {
  if (replyCommentId.value === commentId) {
    replyCommentId.value = null
    replyContent.value = ''
  } else {
    replyCommentId.value = commentId
    replyContent.value = ''
  }
}

function openOrderDialog() {
  if (!localStorage.getItem('access_token')) {
    router.push({ name: 'login', query: { redirect: route.fullPath } })
    return
  }
  orderForm.value = {
    quantity: 1,
    tradeLocation: '',
    tradeTime: '',
    remark: '',
    paymentMethod: 'Offline',
    contactQq: '',
    contactWeChat: '',
    contactPhone: '',
  }
  showOrderDialog.value = true
}

async function submitOrder() {
  if (!product.value || !orderForm.value.tradeLocation.trim()) {
    ElMessage.warning('请填写交易地点')
    return
  }
  orderSubmitting.value = true
  try {
    const res = await createOrder({
      productId: product.value.productId,
      quantity: orderForm.value.quantity,
      tradeLocation: orderForm.value.tradeLocation.trim(),
      tradeTime: orderForm.value.tradeTime || undefined,
      remark: orderForm.value.remark || undefined,
      paymentMethod: orderForm.value.paymentMethod,
      contactQq: orderForm.value.contactQq.trim() || undefined,
      contactWeChat: orderForm.value.contactWeChat.trim() || undefined,
      contactPhone: orderForm.value.contactPhone.trim() || undefined,
    })
    ElMessage.success('下单成功，等待卖家确认')
    showOrderDialog.value = false
    router.push({ name: 'order-detail', params: { id: String(res.orderId) } })
  } catch (err) {
    console.error('下单失败', err)
    ElMessage.error(err instanceof Error ? err.message : '下单失败')
  } finally {
    orderSubmitting.value = false
  }
}

function appendEmoji(target: 'comment' | 'reply', emoji: string) {
  if (target === 'comment') {
    newComment.value += emoji
    showCommentEmoji.value = false
  } else {
    replyContent.value += emoji
    showReplyEmoji.value = false
  }
}

onMounted(loadProduct)
</script>

<template>
  <div class="ct-page">
    <div v-if="loading">
      <el-skeleton animated />
    </div>
    <el-row v-else-if="product" :gutter="16">
        <el-col :xs="24" :md="12">
          <el-card shadow="never" class="image-card">
            <div class="image-carousel">
              <img
                v-if="product.imageUrls?.length"
                :src="resolveMediaUrl(product.imageUrls[currentImageIndex])"
                :alt="product.title"
                class="main-image"
              />
              <div v-else class="image-placeholder">
                <span>暂无图片</span>
              </div>
            </div>
            <div v-if="product.imageUrls?.length > 1" class="image-thumbnails">
              <img
                v-for="(url, idx) in product.imageUrls"
                :key="idx"
                :src="resolveMediaUrl(url)"
                :class="['thumbnail', { active: currentImageIndex === idx }]"
                @click="currentImageIndex = Number(idx)"
              />
            </div>
          </el-card>
        </el-col>
        <el-col :xs="24" :md="12">
          <el-card shadow="never" class="info-card">
            <h2 class="title">{{ product.title }}</h2>
            <div class="price">¥{{ product.price.toFixed(2) }}</div>
            <div class="meta">
              <span>库存: {{ product.quantity }}</span>
              <span>浏览: {{ product.views }}次</span>
            </div>
            <div class="trade-info">
              <el-tag type="info" effect="plain" class="campus-tag">
                {{ product.campus || '校区未填写' }}
              </el-tag>
              <el-tag v-if="product.preferredTradeLocation" type="success" effect="plain" class="location-tag">
                倾向交易：{{ product.preferredTradeLocation }}
              </el-tag>
            </div>
            <div class="seller-info">
              <div class="seller-label">卖家信息</div>
              <div class="seller-detail">
                <span class="seller-name">{{ product.sellerName }}</span>
                <span class="seller-id">学号 {{ product.sellerStudentId }}</span>
              </div>
            </div>
            <div class="actions">
              <el-button
                :type="isFavorited ? 'danger' : 'default'"
                :icon="List"
                @click="handleFavorite"
              >
                {{ isFavorited ? '已收藏' : '收藏' }}
              </el-button>
              <el-button
                type="success"
                :icon="ShoppingCart"
                :disabled="!canOrder"
                @click="openOrderDialog"
              >
                下单
              </el-button>
            </div>
          </el-card>
        </el-col>
      </el-row>

      <el-card v-if="product" class="mt" shadow="never">
        <h3 class="sub">商品描述</h3>
        <div class="description">{{ product.description }}</div>
      </el-card>

      <el-card v-if="product" class="mt" shadow="never">
        <h3 class="sub">交易评价</h3>
        <div v-if="productReviews.length" class="review-list">
          <div v-for="r in productReviews" :key="r.reviewId" class="review-item">
            <div class="review-header">
              <span class="review-user">{{ r.reviewerName }}</span>
              <el-rate :model-value="r.rating" disabled size="small" />
              <span class="review-time">{{ formatApiDateTime(r.createdAt) }}</span>
            </div>
            <p class="review-content">{{ r.content || '买家未填写评价内容' }}</p>
          </div>
        </div>
        <el-empty v-else description="暂无交易评价，完成交易后可在此展示" />
      </el-card>

      <el-card v-if="product" class="mt" shadow="never">
        <h3 class="sub">留言区</h3>
        <div class="comment-input">
          <div class="comment-input-main">
            <el-input
              v-model="newComment"
              placeholder="发表留言..."
              :rows="2"
              type="textarea"
              @keyup.enter.ctrl="handleSubmitComment"
            />
            <div class="comment-toolbar">
              <el-popover v-model:visible="showCommentEmoji" placement="top" :width="296" trigger="click">
                <template #reference>
                  <el-button text size="small" class="emoji-btn-ref">😊 表情</el-button>
                </template>
                <EmojiPicker @pick="appendEmoji('comment', $event)" />
              </el-popover>
            </div>
          </div>
          <el-button type="primary" :icon="Message" @click="handleSubmitComment">
            发表
          </el-button>
        </div>
        <div class="comment-list">
          <div v-for="c in comments" :key="c.commentId" class="comment-item">
            <div class="comment-header">
              <span class="comment-username">{{ c.username }}</span>
              <span class="comment-time">{{ formatApiDateTime(c.createdAt) }}</span>
            </div>
            <div class="comment-content">{{ c.content }}</div>
            <div class="comment-actions">
              <el-button text size="small" @click="showReplyInput(c.commentId)">
                回复
              </el-button>
            </div>
            <div v-if="replyCommentId === c.commentId" class="reply-input">
              <el-input
                v-model="replyContent"
                :placeholder="`回复 ${c.username}...`"
                @keyup.enter.ctrl="handleReply(c.commentId)"
              />
              <el-popover v-model:visible="showReplyEmoji" placement="top" :width="296" trigger="click">
                <template #reference>
                  <el-button text size="small">😊</el-button>
                </template>
                <EmojiPicker @pick="appendEmoji('reply', $event)" />
              </el-popover>
              <el-button size="small" @click="handleReply(c.commentId)">回复</el-button>
            </div>
            <div v-if="c.replies?.length" class="replies">
              <div v-for="r in c.replies" :key="r.commentId" class="reply-item">
                <span class="reply-username">{{ r.username }}:</span>
                <span class="reply-content">{{ r.content }}</span>
                <span class="reply-time">{{ formatApiDateTime(r.createdAt) }}</span>
              </div>
            </div>
          </div>
          <el-empty v-if="!comments.length" description="暂无留言" />
        </div>
      </el-card>

      <el-empty v-else-if="!loading && !product" description="商品不存在" />

    <el-dialog v-model="showOrderDialog" width="520px" class="order-dialog" :show-close="true">
      <template #header>
        <div class="order-dialog-header">
          <el-icon class="order-dialog-icon"><ShoppingCart /></el-icon>
          <div>
            <h3>确认下单</h3>
            <p v-if="product">{{ product.title }} · 合计 ¥{{ orderTotal.toFixed(2) }}</p>
          </div>
        </div>
      </template>
      <el-form label-width="90px" class="order-form">
        <el-form-item label="购买数量">
          <el-input-number v-model="orderForm.quantity" :min="1" :max="product?.quantity ?? 1" />
        </el-form-item>
        <el-form-item label="交易方式">
          <div class="offline-trade-card">
            <span class="offline-icon">🤝</span>
            <div>
              <strong>校内面交</strong>
              <p>约定地点当面验货交易，无需线上扫码支付。下单后请等待卖家确认，再按约定完成交易。</p>
            </div>
          </div>
        </el-form-item>
        <el-form-item label="交易地点" required>
          <el-input v-model="orderForm.tradeLocation" placeholder="如：图书馆门口" />
        </el-form-item>
        <el-form-item label="联系方式">
          <div class="contact-fields">
            <el-input v-model="orderForm.contactQq" placeholder="QQ（可选）" />
            <el-input v-model="orderForm.contactWeChat" placeholder="微信（可选）" />
            <el-input v-model="orderForm.contactPhone" placeholder="电话（可选）" />
          </div>
          <p class="contact-tip">下单时可留一种或多种联系方式，方便卖家确认交易地点后联系您</p>
        </el-form-item>
        <el-form-item label="约定时间">
          <el-date-picker
            v-model="orderForm.tradeTime"
            type="datetime"
            placeholder="选择交易时间"
            value-format="YYYY-MM-DDTHH:mm:ss"
            style="width: 100%"
          />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="orderForm.remark" type="textarea" :rows="2" placeholder="可选，补充交易说明" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showOrderDialog = false">取消</el-button>
        <el-button type="primary" :loading="orderSubmitting" @click="submitOrder">提交订单</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
.title {
  margin: 0 0 12px;
  font-size: 20px;
  font-weight: 600;
}

.price {
  font-size: 28px;
  font-weight: 700;
  color: #ff4d4f;
  margin-bottom: 16px;
}

.meta {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 24px;
  font-size: 14px;
  color: #666;
  margin-bottom: 16px;
}

.campus-tag {
  margin-left: 0;
}

.trade-info {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  margin-top: 10px;
}

.location-tag {
  margin-left: 0;
}

.review-list {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.review-item {
  padding: 12px 16px;
  border-radius: 8px;
  background: #fafafa;
}

.review-header {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 8px;
}

.review-user {
  font-weight: 600;
}

.review-time {
  margin-left: auto;
  font-size: 12px;
  color: #999;
}

.review-content {
  margin: 0;
  line-height: 1.6;
  color: #666;
}

.contact-fields {
  display: flex;
  flex-direction: column;
  gap: 8px;
  width: 100%;
}

.contact-tip {
  margin: 6px 0 0;
  font-size: 12px;
  color: #94a3b8;
}

.seller-info {
  padding: 12px;
  background: #fafafa;
  border-radius: 4px;
  margin-bottom: 16px;
}

.seller-label {
  font-size: 12px;
  color: #999;
  margin-bottom: 8px;
}

.seller-detail {
  display: flex;
  gap: 16px;
}

.seller-name {
  font-weight: 600;
}

.seller-id {
  color: #999;
}

.actions {
  display: flex;
  gap: 12px;
}

.sub {
  margin: 0 0 12px;
  font-size: 16px;
  font-weight: 600;
}

.mt {
  margin-top: 16px;
}

.image-card {
  overflow: hidden;
}

.image-carousel {
  height: 400px;
  background: #f5f5f5;
}

.main-image {
  width: 100%;
  height: 100%;
  object-fit: contain;
}

.image-placeholder {
  width: 100%;
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #999;
}

.image-thumbnails {
  display: flex;
  gap: 8px;
  margin-top: 12px;
  overflow-x: auto;
}

.thumbnail {
  width: 80px;
  height: 80px;
  object-fit: cover;
  cursor: pointer;
  opacity: 0.6;
  border: 2px solid transparent;
}

.thumbnail.active {
  opacity: 1;
  border-color: #1890ff;
}

.description {
  line-height: 1.8;
  color: #666;
  white-space: pre-wrap;
}

.comment-input {
  display: flex;
  gap: 12px;
  margin-bottom: 20px;
  align-items: flex-end;
}

.comment-input-main {
  flex: 1;
}

.comment-toolbar {
  margin-top: 6px;
}

.order-dialog-header {
  display: flex;
  align-items: center;
  gap: 12px;
}

.order-dialog-header h3 {
  margin: 0;
  font-size: 18px;
  color: #4338ca;
}

.order-dialog-header p {
  margin: 4px 0 0;
  font-size: 13px;
  color: #94a3b8;
}

.order-dialog-icon {
  width: 40px;
  height: 40px;
  border-radius: 12px;
  color: #fff;
  background: linear-gradient(135deg, #60a5fa, #a78bfa);
  box-sizing: border-box;
}

.offline-trade-card {
  display: flex;
  align-items: flex-start;
  gap: 14px;
  padding: 16px;
  border-radius: 14px;
  border: 1px solid rgba(139, 92, 246, 0.2);
  background: linear-gradient(135deg, rgba(237, 233, 254, 0.6), rgba(255, 255, 255, 0.95));
  width: 100%;
}

.offline-icon {
  font-size: 32px;
  line-height: 1;
}

.offline-trade-card strong {
  display: block;
  margin-bottom: 6px;
  color: #4338ca;
}

.offline-trade-card p {
  margin: 0;
  font-size: 13px;
  color: #64748b;
  line-height: 1.5;
}

.comment-list {
  border-top: 1px solid #f0f0f0;
  padding-top: 16px;
}

.comment-item {
  margin-bottom: 20px;
  padding-bottom: 20px;
  border-bottom: 1px solid #f5f5f5;
}

.comment-header {
  display: flex;
  justify-content: space-between;
  margin-bottom: 8px;
}

.comment-username {
  font-weight: 600;
}

.comment-time {
  font-size: 12px;
  color: #999;
}

.comment-content {
  margin-bottom: 8px;
  line-height: 1.6;
}

.comment-actions {
  margin-bottom: 12px;
}

.reply-input {
  display: flex;
  gap: 8px;
  margin-bottom: 12px;
  padding: 12px;
  background: #fafafa;
  border-radius: 4px;
}

.replies {
  padding-left: 24px;
}

.reply-item {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  padding: 10px;
  background: #fafafa;
  border-radius: 4px;
  margin-bottom: 8px;
  font-size: 14px;
}

.reply-username {
  font-weight: 600;
}

.reply-content {
  flex: 1;
}

.reply-time {
  font-size: 12px;
  color: #999;
}
</style>
