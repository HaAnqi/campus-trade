<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import {
  getAdminSupportTickets,
  processSupportTicket,
  ticketCategoryOptions,
  ticketStatusLabels,
  type SupportTicket,
  type TicketStatus,
} from '@/api/support'
import { formatApiDateTime } from '@/utils/date'

const list = ref<SupportTicket[]>([])
const loading = ref(false)
const statusFilter = ref('')
const categoryFilter = ref('')
const dialogVisible = ref(false)
const current = ref<SupportTicket | null>(null)
const processForm = ref({ status: 'Processing' as TicketStatus, adminReply: '' })
const submitting = ref(false)

function categoryLabel(value: string) {
  return ticketCategoryOptions.find((c) => c.value === value)?.label ?? value
}

async function load() {
  loading.value = true
  try {
    list.value = await getAdminSupportTickets({
      status: statusFilter.value || undefined,
      category: categoryFilter.value || undefined,
    })
  } finally {
    loading.value = false
  }
}

function openProcess(row: SupportTicket) {
  current.value = row
  processForm.value = {
    status: row.status === 'Pending' ? 'Processing' : row.status,
    adminReply: row.adminReply ?? '',
  }
  dialogVisible.value = true
}

async function submitProcess() {
  if (!current.value || !processForm.value.adminReply.trim()) {
    ElMessage.warning('请填写处理说明')
    return
  }
  submitting.value = true
  try {
    await processSupportTicket(current.value.ticketId, {
      status: processForm.value.status,
      adminReply: processForm.value.adminReply.trim(),
    })
    ElMessage.success('已更新')
    dialogVisible.value = false
    await load()
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '操作失败')
  } finally {
    submitting.value = false
  }
}

onMounted(load)
</script>

<template>
  <el-card shadow="never">
    <h2 class="title">反馈申诉工单</h2>
    <div class="filters">
      <el-select v-model="statusFilter" placeholder="状态" clearable style="width: 140px" @change="load">
        <el-option v-for="(label, key) in ticketStatusLabels" :key="key" :label="label" :value="key" />
      </el-select>
      <el-select v-model="categoryFilter" placeholder="类型" clearable style="width: 160px" @change="load">
        <el-option v-for="c in ticketCategoryOptions" :key="c.value" :label="c.label" :value="c.value" />
      </el-select>
    </div>
    <el-table v-loading="loading" :data="list">
      <el-table-column prop="ticketId" label="编号" width="70" />
      <el-table-column prop="username" label="用户" width="100" />
      <el-table-column label="类型" width="120">
        <template #default="{ row }">{{ categoryLabel(row.category) }}</template>
      </el-table-column>
      <el-table-column prop="title" label="标题" />
      <el-table-column prop="orderId" label="订单" width="80" />
      <el-table-column label="状态" width="90">
        <template #default="{ row }">{{ ticketStatusLabels[row.status as TicketStatus] }}</template>
      </el-table-column>
      <el-table-column label="提交时间" width="170">
        <template #default="{ row }">{{ formatApiDateTime(row.createdAt) }}</template>
      </el-table-column>
      <el-table-column label="操作" width="90">
        <template #default="{ row }">
          <el-button link type="primary" @click="openProcess(row)">处理</el-button>
        </template>
      </el-table-column>
    </el-table>

    <el-dialog v-model="dialogVisible" title="处理工单" width="720px">
      <template v-if="current">
        <p class="detail-line"><strong>{{ current.title }}</strong></p>
        <p class="detail-content">{{ current.content }}</p>
        <el-form label-width="90px">
          <el-form-item label="状态">
            <el-select v-model="processForm.status" style="width: 100%">
              <el-option v-for="(label, key) in ticketStatusLabels" :key="key" :label="label" :value="key" />
            </el-select>
          </el-form-item>
          <el-form-item label="处理说明" required>
            <el-input v-model="processForm.adminReply" type="textarea" :rows="4" />
          </el-form-item>
        </el-form>
      </template>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitting" @click="submitProcess">保存</el-button>
      </template>
    </el-dialog>
  </el-card>
</template>

<style scoped>
.title {
  margin: 0 0 16px;
}
.filters {
  display: flex;
  gap: 12px;
  margin-bottom: 16px;
}
.detail-line {
  margin: 0 0 8px;
}
.detail-content {
  margin: 0 0 16px;
  padding: 12px;
  background: #f8fafc;
  border-radius: 8px;
  line-height: 1.6;
  white-space: pre-wrap;
}
</style>
