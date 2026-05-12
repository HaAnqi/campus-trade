<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { List, Message, ShoppingCart } from '@element-plus/icons-vue'
import { getProductDetail } from '@/api/products'
import { toggleFavorite, checkFavorite } from '@/api/favorites'
import { getComments, createComment, type CommentItem } from '@/api/comments'

const route = useRoute()
const router = useRouter()
const id = computed(() => Number(route.params.id))

interface Product {
  id: number
  name: string
  description: string
  price: number
  originalPrice: number
  images: string[]
  categoryId: number
  categoryName: string
  userId: number
  userName: string
  userAvatar: string
  status: number
  createdAt: string
  views: number
}

const product = ref<Product | null>(null)
const currentImageIndex = ref(0)
const isFavorited = ref(false)
const comments = ref<CommentItem[]>([])
const newComment = ref('')
const replyCommentId = ref<number | null>(null)
const replyContent = ref('')
const loading = ref(false)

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
                :src="product.imageUrls[currentImageIndex]"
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
                :src="url"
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
              <span>库存: {{ product.quantity }}件</span>
              <span>浏览: {{ product.views }}次</span>
            </div>
            <div class="seller-info">
              <div class="seller-label">卖家信息</div>
              <div class="seller-detail">
                <span class="seller-name">{{ product.sellerName }}</span>
                <span class="seller-id">{{ product.sellerStudentId }}</span>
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
              <el-button type="success" :icon="ShoppingCart">下单</el-button>
            </div>
          </el-card>
        </el-col>
      </el-row>

      <el-card v-if="product" class="mt" shadow="never">
        <h3 class="sub">商品描述</h3>
        <div class="description">{{ product.description }}</div>
      </el-card>

      <el-card v-if="product" class="mt" shadow="never">
        <h3 class="sub">留言区</h3>
        <div class="comment-input">
          <el-input
            v-model="newComment"
            placeholder="发表留言..."
            :rows="2"
            type="textarea"
            @keyup.enter.ctrl="handleSubmitComment"
          />
          <el-button type="primary" :icon="Message" @click="handleSubmitComment">
            发表
          </el-button>
        </div>
        <div class="comment-list">
          <div v-for="c in comments" :key="c.commentId" class="comment-item">
            <div class="comment-header">
              <span class="comment-username">{{ c.username }}</span>
              <span class="comment-time">{{ new Date(c.createdAt).toLocaleString() }}</span>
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
                placeholder="回复 {{ c.username }}..."
                @keyup.enter.ctrl="handleReply(c.commentId)"
              />
              <el-button size="small" @click="handleReply(c.commentId)">回复</el-button>
            </div>
            <div v-if="c.replies?.length" class="replies">
              <div v-for="r in c.replies" :key="r.commentId" class="reply-item">
                <span class="reply-username">{{ r.username }}:</span>
                <span class="reply-content">{{ r.content }}</span>
                <span class="reply-time">{{ new Date(r.createdAt).toLocaleString() }}</span>
              </div>
            </div>
          </div>
          <el-empty v-if="!comments.length" description="暂无留言" />
        </div>
      </el-card>

      <el-empty v-else description="商品不存在" />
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
  gap: 24px;
  font-size: 14px;
  color: #666;
  margin-bottom: 16px;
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
}

.comment-input :deep(.el-input) {
  flex: 1;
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