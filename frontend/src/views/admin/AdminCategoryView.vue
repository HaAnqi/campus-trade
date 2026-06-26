<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { Plus, Edit, Delete } from '@element-plus/icons-vue'
import {
  listCategories,
  createCategory,
  updateCategory,
  deleteCategory,
  type CategoryItem,
} from '@/api/admin'
import { formatApiDateTime } from '@/utils/date'

const categories = ref<CategoryItem[]>([])
const loading = ref(false)
const showModal = ref(false)
const editingItem = ref<CategoryItem | null>(null)
const form = ref({
  name: '',
  description: '',
  sortOrder: 0,
})

async function loadCategories() {
  loading.value = true
  try {
    categories.value = await listCategories()
  } catch (err) {
    console.error('加载分类失败', err)
  } finally {
    loading.value = false
  }
}

function openAddModal() {
  editingItem.value = null
  form.value = { name: '', description: '', sortOrder: 0 }
  showModal.value = true
}

function openEditModal(item: CategoryItem) {
  editingItem.value = item
  form.value = {
    name: item.name,
    description: item.description || '',
    sortOrder: item.sortOrder,
  }
  showModal.value = true
}

async function handleSubmit() {
  if (!form.value.name.trim()) {
    alert('请输入分类名称')
    return
  }
  try {
    if (editingItem.value) {
      await updateCategory(editingItem.value.categoryId, form.value)
    } else {
      await createCategory(form.value)
    }
    showModal.value = false
    await loadCategories()
  } catch (err) {
    console.error('保存失败', err)
  }
}

async function handleDelete(id: number) {
  if (!confirm('确定要删除该分类吗？')) return
  try {
    await deleteCategory(id)
    await loadCategories()
  } catch (err) {
    console.error('删除失败', err)
  }
}

onMounted(loadCategories)
</script>

<template>
  <div class="ct-page">
    <el-card shadow="never" class="page-header admin-page-header">
      <div class="header-title">
        <h2>分类管理</h2>
        <el-button type="primary" :icon="Plus" @click="openAddModal">添加分类</el-button>
      </div>
    </el-card>

    <el-card shadow="never" class="mt">
      <el-table
        :data="categories"
        loading="loading"
        border
        stripe
        :empty-text="loading ? '' : '暂无分类'"
      >
        <el-table-column prop="categoryId" label="ID" width="80" />
        <el-table-column prop="name" label="分类名称" />
        <el-table-column prop="description" label="描述" />
        <el-table-column prop="sortOrder" label="排序" width="80" />
        <el-table-column prop="createdAt" label="创建时间">
          <template #default="scope">
            {{ formatApiDateTime(scope.row.createdAt) }}
          </template>
        </el-table-column>
        <el-table-column label="操作" width="160">
          <template #default="scope">
            <el-button size="small" :icon="Edit" @click="openEditModal(scope.row)">编辑</el-button>
            <el-button size="small" type="danger" :icon="Delete" @click="handleDelete(scope.row.categoryId)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="showModal" :title="editingItem ? '编辑分类' : '添加分类'">
      <el-form :model="form" label-width="80px">
        <el-form-item label="名称" required>
          <el-input v-model="form.name" placeholder="请输入分类名称" />
        </el-form-item>
        <el-form-item label="描述">
          <el-input v-model="form.description" placeholder="请输入分类描述" />
        </el-form-item>
        <el-form-item label="排序">
          <el-input-number v-model="form.sortOrder" :min="0" />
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