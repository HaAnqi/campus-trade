<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Plus, Picture } from '@element-plus/icons-vue'
import {
  submitSupportTicket,
  getMySupportTickets,
  ticketCategoryOptions,
  ticketStatusLabels,
  type SupportTicket,
  type TicketCategory,
  type TicketStatus,
} from '@/api/support'
import { uploadImage } from '@/api/upload'
import { resolveMediaUrl } from '@/utils/media'
import { formatApiDateTime } from '@/utils/date'

const activeTab = ref('submit')
const loading = ref(false)
const submitting = ref(false)
const uploadLoading = ref(false)
const tickets = ref<SupportTicket[]>([])
const detailVisible = ref(false)
const detailTicket = ref<SupportTicket | null>(null)
const imageUrls = ref<string[]>([])

const form = ref({
  category: 'Suggestion' as TicketCategory,
  title: '',
  content: '',
  orderId: undefined as number | undefined,
})

const needsOrder = computed(() =>
  form.value.category === 'TransactionIssue' || form.value.category === 'Appeal',
)

function categoryLabel(value: string) {
  return ticketCategoryOptions.find((c) => c.value === value)?.label ?? value
}

function statusLabel(status: string) {
  return ticketStatusLabels[status as TicketStatus] ?? status
}

async function loadTickets() {
  loading.value = true
  try {
    tickets.value = await getMySupportTickets()
  } catch (err) {
    console.error('加载工单失败', err)
  } finally {
    loading.value = false
  }
}

async function handleImageUpload(file: File) {
  if (imageUrls.value.length >= 3) {
    ElMessage.warning('最多上传 3 张截图')
    return
  }
  if (!file.type.startsWith('image/')) {
    ElMessage.warning('请选择图片文件')
    return
  }
  uploadLoading.value = true
  try {
    const formData = new FormData()
    formData.append('file', file)
    const result = await uploadImage(formData)
    imageUrls.value.push(result.url)
    ElMessage.success('图片已上传')
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '图片上传失败')
  } finally {
    uploadLoading.value = false
  }
}

function removeImage(index: number) {
  imageUrls.value.splice(index, 1)
}

async function submit() {
  if (!form.value.title.trim() || !form.value.content.trim()) {
    ElMessage.warning('请填写标题和内容')
    return
  }
  if (needsOrder.value && !form.value.orderId) {
    ElMessage.warning('交易问题/申诉需填写关联订单号')
    return
  }
  submitting.value = true
  try {
    const res = await submitSupportTicket({
      category: form.value.category,
      title: form.value.title.trim(),
      content: form.value.content.trim(),
      orderId: form.value.orderId,
      imageUrls: imageUrls.value.length ? imageUrls.value : undefined,
    })
    ElMessage.success(res.message || `提交成功，工单编号 #${res.ticketId}`)
    form.value = { category: 'Suggestion', title: '', content: '', orderId: undefined }
    imageUrls.value = []
    activeTab.value = 'mine'
    await loadTickets()
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '提交失败，请确认已登录且后端已启动')
  } finally {
    submitting.value = false
  }
}

function showDetail(row: SupportTicket) {
  detailTicket.value = row
  detailVisible.value = true
}

onMounted(loadTickets)
</script>

<template>
  <div class="ct-page">
    <el-card shadow="never">
      <h2 class="title">反馈与申诉</h2>
      <p class="hint">
        可提交功能建议、平台更新意见；交易纠纷请选择「交易申诉」并关联订单号。提交后管理员会在后台收到通知并处理。
      </p>

      <el-tabs v-model="activeTab">
        <el-tab-pane label="提交反馈" name="submit">
          <el-form label-width="100px" style="max-width: 640px">
            <el-form-item label="类型" required>
              <el-radio-group v-model="form.category">
                <el-radio v-for="c in ticketCategoryOptions" :key="c.value" :value="c.value">
                  {{ c.label }}
                </el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item v-if="needsOrder" label="订单号" required>
              <el-input-number v-model="form.orderId" :min="1" placeholder="关联订单 ID" />
            </el-form-item>
            <el-form-item label="标题" required>
              <el-input v-model="form.title" maxlength="80" show-word-limit />
            </el-form-item>
            <el-form-item label="详细说明" required>
              <el-input v-model="form.content" type="textarea" :rows="5" placeholder="请描述问题或建议" />
            </el-form-item>
            <el-form-item label="截图">
              <div class="image-section">
                <p class="image-tip">可选，最多 3 张，便于管理员了解问题（JPG/PNG）</p>
                <div class="image-grid">
                  <div v-for="(url, index) in imageUrls" :key="url" class="preview-item">
                    <img :src="resolveMediaUrl(url)" alt="截图" />
                    <button type="button" class="remove-btn" @click="removeImage(index)">×</button>
                  </div>
                  <el-upload
                    v-if="imageUrls.length < 3"
                    :auto-upload="false"
                    :show-file-list="false"
                    accept="image/*"
                    :disabled="uploadLoading"
                    :on-change="(f: any) => f.raw && handleImageUpload(f.raw)"
                  >
                    <div class="upload-box">
                      <el-icon :size="24"><Picture /></el-icon>
                      <span>{{ uploadLoading ? '上传中…' : '上传截图' }}</span>
                    </div>
                  </el-upload>
                </div>
              </div>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" :loading="submitting || uploadLoading" @click="submit">
                <el-icon><Plus /></el-icon>
                提交
              </el-button>
            </el-form-item>
          </el-form>
        </el-tab-pane>

        <el-tab-pane label="我的工单" name="mine">
          <el-table v-loading="loading" :data="tickets" empty-text="暂无工单">
            <el-table-column prop="ticketId" label="编号" width="80" />
            <el-table-column label="类型" width="120">
              <template #default="{ row }">{{ categoryLabel(row.category) }}</template>
            </el-table-column>
            <el-table-column prop="title" label="标题" />
            <el-table-column label="状态" width="100">
              <template #default="{ row }">
                <el-tag size="small">{{ statusLabel(row.status) }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="时间" width="170">
              <template #default="{ row }">{{ formatApiDateTime(row.createdAt) }}</template>
            </el-table-column>
            <el-table-column label="操作" width="80">
              <template #default="{ row }">
                <el-button link type="primary" @click="showDetail(row)">详情</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-tab-pane>
      </el-tabs>
    </el-card>

    <el-dialog v-model="detailVisible" title="工单详情" width="560px">
      <template v-if="detailTicket">
        <el-descriptions :column="1" border size="small">
          <el-descriptions-item label="编号">{{ detailTicket.ticketId }}</el-descriptions-item>
          <el-descriptions-item label="类型">{{ categoryLabel(detailTicket.category) }}</el-descriptions-item>
          <el-descriptions-item v-if="detailTicket.orderId" label="订单号">
            {{ detailTicket.orderId }}
          </el-descriptions-item>
          <el-descriptions-item label="状态">
            {{ statusLabel(detailTicket.status) }}
          </el-descriptions-item>
          <el-descriptions-item label="标题">{{ detailTicket.title }}</el-descriptions-item>
          <el-descriptions-item label="内容">{{ detailTicket.content }}</el-descriptions-item>
          <el-descriptions-item v-if="detailTicket.imageUrls?.length" label="截图">
            <div class="detail-images">
              <img
                v-for="(url, i) in detailTicket.imageUrls"
                :key="i"
                :src="resolveMediaUrl(url)"
                alt="截图"
              />
            </div>
          </el-descriptions-item>
          <el-descriptions-item v-if="detailTicket.adminReply" label="管理员回复">
            {{ detailTicket.adminReply }}
          </el-descriptions-item>
        </el-descriptions>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
.title {
  margin: 0 0 8px;
}
.hint {
  margin: 0 0 16px;
  color: #64748b;
  font-size: 13px;
}
.image-section {
  width: 100%;
}
.image-tip {
  margin: 0 0 10px;
  font-size: 12px;
  color: #64748b;
}
.image-grid {
  display: flex;
  flex-wrap: wrap;
  gap: 12px;
}
.preview-item {
  position: relative;
  width: 100px;
  height: 100px;
  border-radius: 10px;
  overflow: hidden;
  border: 1px solid #e2e8f0;
}
.preview-item img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}
.remove-btn {
  position: absolute;
  top: 4px;
  right: 4px;
  width: 22px;
  height: 22px;
  border: none;
  border-radius: 50%;
  background: rgba(0, 0, 0, 0.55);
  color: #fff;
  cursor: pointer;
}
.upload-box {
  width: 100px;
  height: 100px;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 6px;
  border: 2px dashed #cbd5e1;
  border-radius: 10px;
  color: #64748b;
  font-size: 12px;
  cursor: pointer;
}
.upload-box:hover {
  border-color: #6366f1;
  color: #6366f1;
}
.detail-images {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}
.detail-images img {
  width: 80px;
  height: 80px;
  object-fit: cover;
  border-radius: 8px;
  border: 1px solid #e2e8f0;
}
</style>
