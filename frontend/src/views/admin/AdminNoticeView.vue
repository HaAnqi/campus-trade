<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { Plus, Edit, Delete } from '@element-plus/icons-vue'
import {
  listNotices,
  createNotice,
  updateNotice,
  deleteNotice,
  type NoticeItem,
} from '@/api/admin'
import { formatApiDateTime } from '@/utils/date'

const notices = ref<NoticeItem[]>([])
const loading = ref(false)
const showModal = ref(false)
const editingItem = ref<NoticeItem | null>(null)
const form = ref({
  title: '',
  content: '',
  isActive: true,
})

async function loadNotices() {
  loading.value = true
  try {
    notices.value = await listNotices()
  } catch (err) {
    console.error('加载公告失败', err)
  } finally {
    loading.value = false
  }
}

function openAddModal() {
  editingItem.value = null
  form.value = { title: '', content: '', isActive: true }
  showModal.value = true
}

function openEditModal(item: NoticeItem) {
  editingItem.value = item
  form.value = {
    title: item.title,
    content: item.content,
    isActive: item.isActive,
  }
  showModal.value = true
}

async function handleSubmit() {
  if (!form.value.title.trim() || !form.value.content.trim()) {
    alert('请填写标题和内容')
    return
  }
  try {
    if (editingItem.value) {
      await updateNotice(editingItem.value.noticeId, form.value)
    } else {
      await createNotice(form.value)
    }
    showModal.value = false
    await loadNotices()
  } catch (err) {
    console.error('保存失败', err)
  }
}

async function handleDelete(id: number) {
  if (!confirm('确定要删除该公告吗？')) return
  try {
    await deleteNotice(id)
    await loadNotices()
  } catch (err) {
    console.error('删除失败', err)
  }
}

onMounted(loadNotices)
</script>

<template>
  <div class="ct-page">
    <el-card shadow="never" class="page-header admin-page-header">
      <div class="header-title">
        <h2>公告管理</h2>
        <el-button type="primary" :icon="Plus" @click="openAddModal">添加公告</el-button>
      </div>
    </el-card>

    <el-card shadow="never" class="mt">
      <el-table
        :data="notices"
        loading="loading"
        border
        stripe
        :empty-text="loading ? '' : '暂无公告'"
      >
        <el-table-column prop="noticeId" label="ID" width="80" />
        <el-table-column prop="title" label="标题" />
        <el-table-column prop="content" label="内容" show-overflow-tooltip>
          <template #default="scope">
            {{ scope.row.content.length > 50 ? scope.row.content.slice(0, 50) + '...' : scope.row.content }}
          </template>
        </el-table-column>
        <el-table-column prop="publisher" label="发布者">
          <template #default="scope">
            {{ scope.row.publisher?.username || '未知' }}
          </template>
        </el-table-column>
        <el-table-column prop="isActive" label="状态" width="100">
          <template #default="scope">
            <el-tag :type="scope.row.isActive ? 'success' : 'danger'">
              {{ scope.row.isActive ? '启用' : '禁用' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="createdAt" label="创建时间">
          <template #default="scope">
            {{ formatApiDateTime(scope.row.createdAt) }}
          </template>
        </el-table-column>
        <el-table-column label="操作" width="160">
          <template #default="scope">
            <el-button size="small" :icon="Edit" @click="openEditModal(scope.row)">编辑</el-button>
            <el-button size="small" type="danger" :icon="Delete" @click="handleDelete(scope.row.noticeId)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="showModal" :title="editingItem ? '编辑公告' : '添加公告'" width="600px">
      <el-form :model="form" label-width="80px">
        <el-form-item label="标题" required>
          <el-input v-model="form.title" placeholder="请输入公告标题" />
        </el-form-item>
        <el-form-item label="内容" required>
          <el-input v-model="form.content" type="textarea" :rows="4" placeholder="请输入公告内容" />
        </el-form-item>
        <el-form-item label="状态">
          <el-switch v-model="form.isActive" active-text="启用" inactive-text="禁用" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showModal = false">取消</el-button>
        <el-button type="primary" @click="handleSubmit">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.header-title {
  display: flex;
  justify-content: space-between;
  align-items: center;
  width: 100%;
}

.header-title h2 {
  margin: 0;
}

.mt {
  margin-top: 16px;
}
</style>