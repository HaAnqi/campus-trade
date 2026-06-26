<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { Delete, User } from '@element-plus/icons-vue'
import { listUsers, updateUserStatus, deleteUser, type UserItem } from '@/api/admin'
import { formatApiDateTime } from '@/utils/date'

const users = ref<UserItem[]>([])
const loading = ref(false)
const roleFilter = ref('')
const activeFilter = ref<'all' | 'active' | 'inactive'>('all')

async function loadUsers() {
  loading.value = true
  try {
    const isActive =
      activeFilter.value === 'all'
        ? undefined
        : activeFilter.value === 'active'
    users.value = await listUsers(roleFilter.value || undefined, isActive)
  } catch (err) {
    console.error('加载用户失败', err)
  } finally {
    loading.value = false
  }
}

async function toggleStatus(item: UserItem) {
  try {
    await updateUserStatus(item.userId, !item.isActive)
    item.isActive = !item.isActive
  } catch (err) {
    console.error('更新状态失败', err)
  }
}

async function handleDelete(id: number) {
  if (!confirm('确定要删除该用户吗？')) return
  try {
    await deleteUser(id)
    await loadUsers()
  } catch (err) {
    console.error('删除失败', err)
  }
}

function getRoleLabel(role: string) {
  return role === 'Admin' ? '管理员' : '普通用户'
}

onMounted(loadUsers)
</script>

<template>
  <div class="ct-page">
    <el-card shadow="never" class="page-header admin-page-header">
      <div class="header-title">
        <h2>用户管理</h2>
      </div>
      <div class="filter-bar">
        <el-select v-model="roleFilter" placeholder="选择角色" @change="loadUsers">
          <el-option label="全部" value="" />
          <el-option label="管理员" value="Admin" />
          <el-option label="普通用户" value="User" />
        </el-select>
        <el-select v-model="activeFilter" placeholder="选择状态" @change="loadUsers">
          <el-option label="全部" value="all" />
          <el-option label="启用" value="active" />
          <el-option label="禁用" value="inactive" />
        </el-select>
      </div>
    </el-card>

    <el-card shadow="never" class="mt">
      <el-table
        :data="users"
        loading="loading"
        border
        stripe
        :empty-text="loading ? '' : '暂无用户'"
      >
        <el-table-column prop="userId" label="ID" width="80" />
        <el-table-column label="用户信息">
          <template #default="scope">
            <div class="user-info">
              <User class="user-icon" />
              <div class="user-detail">
                <div class="username">{{ scope.row.username }}</div>
                <div class="student-id">{{ scope.row.studentId }}</div>
              </div>
            </div>
          </template>
        </el-table-column>
        <el-table-column prop="email" label="邮箱" />
        <el-table-column prop="phone" label="手机号" />
        <el-table-column prop="role" label="角色">
          <template #default="scope">
            <el-tag :type="scope.row.role === 'Admin' ? 'warning' : 'primary'">
              {{ getRoleLabel(scope.row.role) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="creditScore" label="信用评分" width="100" />
        <el-table-column prop="isActive" label="状态" width="100">
          <template #default="scope">
            <el-switch
              :model-value="scope.row.isActive"
              @change="toggleStatus(scope.row)"
            />
          </template>
        </el-table-column>
        <el-table-column prop="createdAt" label="创建时间">
          <template #default="scope">
            {{ formatApiDateTime(scope.row.createdAt) }}
          </template>
        </el-table-column>
        <el-table-column label="操作" width="80">
          <template #default="scope">
            <el-button size="small" type="danger" :icon="Delete" @click="handleDelete(scope.row.userId)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>
  </div>
</template>

<style scoped>
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.header-title h2 {
  margin: 0;
}

.filter-bar {
  display: flex;
  gap: 12px;
}

.filter-bar :deep(.el-select) {
  width: 150px;
}

.mt {
  margin-top: 16px;
}

.user-info {
  display: flex;
  align-items: center;
  gap: 12px;
}

.user-icon {
  font-size: 24px;
  color: #909399;
}

.user-detail {
  display: flex;
  flex-direction: column;
}

.username {
  font-weight: 600;
}

.student-id {
  font-size: 12px;
  color: #909399;
}
</style>