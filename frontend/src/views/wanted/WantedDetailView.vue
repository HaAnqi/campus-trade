<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { ChatDotRound } from '@element-plus/icons-vue'
import {
  getWantedDetail,
  submitWantedQuote,
  acceptWantedQuote,
  closeWantedPost,
  formatWantedBudget,
  type WantedDetail,
  type WantedQuote,
} from '@/api/wanted'
import { resolveMediaUrl } from '@/utils/media'
import { getUserIdFromToken } from '@/utils/jwt'
import { formatApiDateTime } from '@/utils/date'

const route = useRoute()
const router = useRouter()
const id = computed(() => Number(route.params.id))
const detail = ref<WantedDetail | null>(null)
const loading = ref(true)
const showQuoteDialog = ref(false)
const showAcceptDialog = ref(false)
const acceptQuote = ref<WantedQuote | null>(null)
const quoteForm = ref({ price: 0, preferredTradeLocation: '', message: '' })
const acceptForm = ref({ tradeLocation: '', tradeTime: '', contactQq: '', contactWeChat: '', contactPhone: '' })
const submitting = ref(false)

const currentUserId = getUserIdFromToken()
const isOwner = computed(() => detail.value && currentUserId === detail.value.userId)
const canQuote = computed(() => detail.value?.status === 'Open' && !isOwner.value)
const isLoggedIn = computed(() => !!localStorage.getItem('access_token'))

const quoteStatusLabel: Record<string, string> = {
  Pending: '待处理',
  Accepted: '已接受',
  Rejected: '已拒绝',
}

function quoteStatusText(status: string) {
  return quoteStatusLabel[status] ?? status
}

async function load() {
  loading.value = true
  try {
    detail.value = await getWantedDetail(id.value)
  } finally {
    loading.value = false
  }
}

function openQuoteDialog() {
  quoteForm.value = {
    price: detail.value?.budgetMax ?? detail.value?.budgetMin ?? detail.value?.budget ?? 0,
    preferredTradeLocation: detail.value?.preferredTradeLocation ?? '',
    message: '',
  }
  showQuoteDialog.value = true
}

async function submitQuote() {
  if (quoteForm.value.price <= 0) {
    ElMessage.warning('请填写有效报价')
    return
  }
  if (!quoteForm.value.preferredTradeLocation.trim()) {
    ElMessage.warning('请填写意向交易地点')
    return
  }
  submitting.value = true
  try {
    await submitWantedQuote(id.value, {
      price: quoteForm.value.price,
      preferredTradeLocation: quoteForm.value.preferredTradeLocation.trim(),
      message: quoteForm.value.message || undefined,
    })
    ElMessage.success('应标已提交')
    showQuoteDialog.value = false
    await load()
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '应标失败')
  } finally {
    submitting.value = false
  }
}

function openAccept(row: WantedQuote) {
  acceptQuote.value = row
  acceptForm.value = {
    tradeLocation: row.preferredTradeLocation ?? detail.value?.preferredTradeLocation ?? '',
    tradeTime: '',
    contactQq: '',
    contactWeChat: '',
    contactPhone: '',
  }
  showAcceptDialog.value = true
}

async function confirmAccept() {
  if (!acceptForm.value.tradeLocation.trim()) {
    ElMessage.warning('请填写交易地点')
    return
  }
  if (!acceptQuote.value) return
  submitting.value = true
  try {
    const res = await acceptWantedQuote(acceptQuote.value.quoteId, {
      tradeLocation: acceptForm.value.tradeLocation.trim(),
      tradeTime: acceptForm.value.tradeTime || undefined,
      contactQq: acceptForm.value.contactQq.trim() || undefined,
      contactWeChat: acceptForm.value.contactWeChat.trim() || undefined,
      contactPhone: acceptForm.value.contactPhone.trim() || undefined,
    })
    ElMessage.success('已接受应标，订单已生成')
    showAcceptDialog.value = false
    router.push({ name: 'order-detail', params: { id: String(res.orderId) } })
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '操作失败')
  } finally {
    submitting.value = false
  }
}

function canContact(row: WantedQuote) {
  if (!isLoggedIn.value || !detail.value || !currentUserId) return false
  return isOwner.value || row.sellerId === currentUserId
}

function contactTarget(row: WantedQuote) {
  if (isOwner.value) return row.sellerId
  return detail.value!.userId
}

function goContact(row: WantedQuote) {
  if (!isLoggedIn.value) {
    ElMessage.warning('请先登录')
    router.push({ name: 'login', query: { redirect: route.fullPath } })
    return
  }
  router.push({ name: 'profile-messages', query: { userId: String(contactTarget(row)) } })
}

async function handleClose() {
  await ElMessageBox.confirm('确定关闭此求购？', '提示')
  await closeWantedPost(id.value)
  ElMessage.success('已关闭')
  await load()
}

onMounted(load)
</script>

<template>
  <div class="ct-page">
    <el-skeleton v-if="loading" animated />
    <template v-else-if="detail">
      <el-card shadow="never" class="detail-card">
        <div class="head">
          <div class="head-main">
            <img
              v-if="detail.imageUrl"
              :src="resolveMediaUrl(detail.imageUrl)"
              alt=""
              class="ref-image"
            />
            <div>
              <h2>{{ detail.title }}</h2>
              <div class="meta">
                <el-tag type="info">{{ detail.campus }}</el-tag>
                <el-tag v-if="detail.preferredTradeLocation" type="success" effect="plain">
                  倾向交易：{{ detail.preferredTradeLocation }}
                </el-tag>
                <span class="budget">{{ formatWantedBudget(detail) }}</span>
                <span>{{ detail.username }} · {{ formatApiDateTime(detail.createdAt) }}</span>
              </div>
            </div>
          </div>
          <div class="actions">
            <el-button v-if="canQuote" type="primary" @click="openQuoteDialog">我要应标</el-button>
            <el-button v-if="isOwner && detail.status === 'Open'" @click="handleClose">关闭求购</el-button>
          </div>
        </div>
        <p class="desc">{{ detail.description }}</p>
      </el-card>

      <el-card shadow="never" class="mt">
        <h3>应标列表</h3>
        <p v-if="isOwner" class="quote-hint">可先私信沟通，确认后在列表中选择应标并生成订单。</p>
        <el-table :data="detail.quotes" empty-text="暂无应标">
          <el-table-column prop="sellerName" label="卖家" width="120" />
          <el-table-column label="报价" width="100">
            <template #default="{ row }">¥{{ row.price.toFixed(2) }}</template>
          </el-table-column>
          <el-table-column label="意向交易地点" min-width="140">
            <template #default="{ row }">
              {{ row.preferredTradeLocation || '—' }}
            </template>
          </el-table-column>
          <el-table-column prop="message" label="留言" min-width="120" show-overflow-tooltip />
          <el-table-column label="状态" width="90">
            <template #default="{ row }">{{ quoteStatusText(row.status) }}</template>
          </el-table-column>
          <el-table-column label="操作" width="180" fixed="right">
            <template #default="{ row }">
              <el-button
                v-if="canContact(row)"
                type="primary"
                link
                :icon="ChatDotRound"
                @click="goContact(row)"
              >
                联系
              </el-button>
              <el-button
                v-if="isOwner && row.status === 'Pending' && detail.status === 'Open'"
                type="primary"
                link
                @click="openAccept(row)"
              >
                接受
              </el-button>
              <el-button
                v-else-if="row.orderId"
                type="primary"
                link
                @click="router.push({ name: 'order-detail', params: { id: String(row.orderId) } })"
              >
                查看订单
              </el-button>
            </template>
          </el-table-column>
        </el-table>
      </el-card>
    </template>

    <el-dialog v-model="showQuoteDialog" title="提交应标" width="480px">
      <el-form label-width="100px">
        <el-form-item label="报价" required>
          <el-input-number v-model="quoteForm.price" :min="0.01" :precision="2" />
        </el-form-item>
        <el-form-item label="意向交易地点" required>
          <el-input
            v-model="quoteForm.preferredTradeLocation"
            placeholder="如：图书馆门口、一食堂"
          />
        </el-form-item>
        <el-form-item label="留言">
          <el-input v-model="quoteForm.message" type="textarea" :rows="2" placeholder="可补充物品成色、可交易时间等" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showQuoteDialog = false">取消</el-button>
        <el-button type="primary" :loading="submitting" @click="submitQuote">提交</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="showAcceptDialog" title="接受应标并下单" width="520px">
      <p v-if="acceptQuote" class="accept-summary">
        卖家 {{ acceptQuote.sellerName }} · 报价 ¥{{ acceptQuote.price.toFixed(2) }}
        <span v-if="acceptQuote.preferredTradeLocation"> · 意向地点 {{ acceptQuote.preferredTradeLocation }}</span>
      </p>
      <el-form label-width="100px">
        <el-form-item label="交易地点" required>
          <el-input v-model="acceptForm.tradeLocation" placeholder="确认或修改交易地点" />
        </el-form-item>
        <el-form-item label="联系方式">
          <div class="contact-fields">
            <el-input v-model="acceptForm.contactQq" placeholder="QQ（可选）" />
            <el-input v-model="acceptForm.contactWeChat" placeholder="微信（可选）" />
            <el-input v-model="acceptForm.contactPhone" placeholder="电话（可选）" />
          </div>
        </el-form-item>
        <el-form-item label="约定时间">
          <el-date-picker
            v-model="acceptForm.tradeTime"
            type="datetime"
            value-format="YYYY-MM-DDTHH:mm:ss"
            style="width: 100%"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showAcceptDialog = false">取消</el-button>
        <el-button type="primary" :loading="submitting" @click="confirmAccept">确认接受</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
.head {
  display: flex;
  justify-content: space-between;
  gap: 16px;
}
.head-main {
  display: flex;
  gap: 16px;
  align-items: flex-start;
}
.ref-image {
  width: 100px;
  height: 100px;
  object-fit: cover;
  border-radius: 12px;
  border: 1px solid #e2e8f0;
  flex-shrink: 0;
}
.detail-card {
  border-radius: 14px;
}
.budget {
  font-weight: 600;
  color: #6366f1;
}
.head h2 {
  margin: 0 0 8px;
}
.meta {
  display: flex;
  flex-wrap: wrap;
  gap: 12px;
  font-size: 13px;
  color: #64748b;
}
.desc {
  margin: 16px 0 0;
  line-height: 1.7;
  color: #475569;
  white-space: pre-wrap;
}
.mt {
  margin-top: 16px;
}
.mt h3 {
  margin: 0 0 8px;
}
.quote-hint {
  margin: 0 0 12px;
  font-size: 13px;
  color: #64748b;
}
.accept-summary {
  margin: 0 0 16px;
  padding: 12px 14px;
  border-radius: 10px;
  background: #f8fafc;
  font-size: 13px;
  color: #475569;
}
.contact-fields {
  display: flex;
  flex-direction: column;
  gap: 8px;
  width: 100%;
}
</style>
