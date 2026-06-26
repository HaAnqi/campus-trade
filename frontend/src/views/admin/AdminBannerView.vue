<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { Plus, Edit, Delete } from '@element-plus/icons-vue'
import {
  listBanners,
  createBanner,
  updateBanner,
  deleteBanner,
  type BannerItem,
} from '@/api/admin'
import { formatApiDateTime } from '@/utils/date'

const banners = ref<BannerItem[]>([])
const loading = ref(false)
const showModal = ref(false)
const editingItem = ref<BannerItem | null>(null)
const form = ref({
  imageUrl: '',
  linkUrl: '',
  sortOrder: 0,
  isActive: true,
})

async function loadBanners() {
  loading.value = true
  try {
    banners.value = await listBanners()
  } catch (err) {
    console.error('加载轮播图失败', err)
  } finally {
    loading.value = false
  }
}

function openAddModal() {
  editingItem.value = null
  form.value = { imageUrl: '', linkUrl: '', sortOrder: 0, isActive: true }
  showModal.value = true
}

function openEditModal(item: BannerItem) {
  editingItem.value = item
  form.value = {
    imageUrl: item.imageUrl,
    linkUrl: item.linkUrl || '',
    sortOrder: item.sortOrder,
    isActive: item.isActive,
  }
  showModal.value = true
}

async function handleSubmit() {
  if (!form.value.imageUrl.trim()) {
    alert('请输入图片URL')
    return
  }
  try {
    if (editingItem.value) {
      await updateBanner(editingItem.value.bannerId, form.value)
    } else {
      await createBanner(form.value)
    }
    showModal.value = false
    await loadBanners()
  } catch (err) {
    console.error('保存失败', err)
  }
}

async function handleDelete(id: number) {
  if (!confirm('确定要删除该轮播图吗？')) return
  try {
    await deleteBanner(id)
    await loadBanners()
  } catch (err) {
    console.error('删除失败', err)
  }
}

onMounted(loadBanners)
</script>

<template>
  <div class="ct-page">
    <el-card shadow="never" class="page-header admin-page-header">
      <div class="header-title">
        <h2>轮播图管理</h2>
        <el-button type="primary" :icon="Plus" @click="openAddModal">添加轮播图</el-button>
      </div>
    </el-card>

    <el-card shadow="never" class="mt">
      <el-table
        :data="banners"
        loading="loading"
        border
        stripe
        :empty-text="loading ? '' : '暂无轮播图'"
      >
        <el-table-column prop="bannerId" label="ID" width="80" />
        <el-table-column label="图片预览" width="120">
          <template #default="scope">
            <img :src="scope.row.imageUrl" class="banner-preview" :alt="scope.row.bannerId" />
          </template>
        </el-table-column>
        <el-table-column prop="imageUrl" label="图片URL" show-overflow-tooltip />
        <el-table-column prop="linkUrl" label="链接URL" show-overflow-tooltip />
        <el-table-column prop="sortOrder" label="排序" width="80" />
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
            <el-button size="small" type="danger" :icon="Delete" @click="handleDelete(scope.row.bannerId)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="showModal" :title="editingItem ? '编辑轮播图' : '添加轮播图'" width="600px">
      <el-form :model="form" label-width="100px">
        <el-form-item label="图片URL" required>
          <el-input v-model="form.imageUrl" placeholder="请输入图片URL" />
        </el-form-item>
        <el-form-item label="链接URL">
          <el-input v-model="form.linkUrl" placeholder="点击轮播图跳转的链接（可选）" />
        </el-form-item>
        <el-form-item label="排序">
          <el-input-number v-model="form.sortOrder" :min="0" />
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

.banner-preview {
  width: 80px;
  height: 40px;
  object-fit: cover;
  border-radius: 4px;
}
</style>