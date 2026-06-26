<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Setting, Refresh } from '@element-plus/icons-vue'

import { http } from '@/api/http'

interface ReviewSettings {
  autoApprove: boolean
}

const settings = ref<ReviewSettings>({
  autoApprove: false
})
const loading = ref(false)

function errorMessage(err: unknown, fallback: string) {
  return err instanceof Error ? err.message : fallback
}

async function loadSettings() {
  loading.value = true
  try {
    const res = await http.get('/admin/settings/review')
    const data = res.data as Record<string, unknown>
    settings.value = {
      autoApprove: Boolean(data.autoApprove ?? data.AutoApprove ?? false),
    }
  } catch (err: unknown) {
    ElMessage.error(errorMessage(err, '加载设置失败'))
  } finally {
    loading.value = false
  }
}

async function saveSettings() {
  loading.value = true
  try {
    await http.put('/admin/settings/review', settings.value)
    ElMessage.success('设置已保存')
  } catch (err: unknown) {
    ElMessage.error(errorMessage(err, '保存失败'))
  } finally {
    loading.value = false
  }
}

onMounted(loadSettings)
</script>

<template>
  <div class="ct-page">
    <el-card shadow="never">
      <div class="card-header admin-page-header">
        <h2 class="title">
          <el-icon class="icon"><Setting /></el-icon>
          系统设置
        </h2>
        <div class="header-actions">
          <el-button @click="loadSettings" :loading="loading">
            <el-icon><Refresh /></el-icon>
            刷新
          </el-button>
        </div>
      </div>

      <div v-if="loading" class="loading">
        <el-skeleton animated :rows="3" />
      </div>

      <div v-else class="settings-form">
        <el-form label-width="150px">
          <el-form-item label="商品自动审核">
            <div class="setting-item">
              <span class="setting-desc">开启后，用户发布的商品将自动上架，无需人工审核</span>
              <el-switch
                v-model="settings.autoApprove"
                active-text="开启"
                inactive-text="关闭"
                active-color="#4f46e5"
                inactive-color="#cbd5e1"
                @change="saveSettings"
              />
            </div>
          </el-form-item>
        </el-form>
      </div>
    </el-card>
  </div>
</template>

<style scoped>
.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 24px;
}

.title {
  display: flex;
  align-items: center;
  gap: 8px;
  margin: 0;
  font-size: 18px;
}

.icon {
  font-size: 20px;
}

.header-actions {
  display: flex;
  gap: 12px;
}

.loading {
  padding: 20px;
}

.settings-form {
  padding: 20px;
  background: #fafafa;
  border-radius: 8px;
}

.setting-item {
  display: flex;
  flex: 1;
  justify-content: space-between;
  align-items: center;
}

.setting-desc {
  flex: 1;
  color: #909399;
  font-size: 14px;
}
</style>
