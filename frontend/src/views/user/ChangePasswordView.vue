<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import * as authApi from '@/api/auth'

const router = useRouter()

const form = ref({
  currentPassword: '',
  newPassword: '',
  confirmPassword: '',
})

const loading = ref(false)

async function onSubmit() {
  const { currentPassword, newPassword, confirmPassword } = form.value
  if (!currentPassword || !newPassword) {
    ElMessage.warning('请填写当前密码与新密码')
    return
  }
  if (newPassword !== confirmPassword) {
    ElMessage.warning('两次输入的新密码不一致')
    return
  }
  if (newPassword.length < 6) {
    ElMessage.warning('新密码长度至少 6 位（具体规则以后端为准）')
    return
  }
  loading.value = true
  try {
    await authApi.changePassword({ currentPassword, newPassword })
    ElMessage.success('密码已更新（Mock 或未接后端时亦为成功提示）')
    form.value = { currentPassword: '', newPassword: '', confirmPassword: '' }
    router.push({ name: 'profile' })
  } catch (e) {
    ElMessage.error(e instanceof Error ? e.message : '修改失败')
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <el-card shadow="never">
    <h2 class="title">修改密码</h2>
    <p class="hint">
      登录状态下修改密码，需验证当前密码。接口：<code>POST /api/auth/change-password</code>
    </p>
    <el-form label-position="top" style="max-width: 420px" @submit.prevent="onSubmit">
      <el-form-item label="当前密码">
        <el-input
          v-model="form.currentPassword"
          type="password"
          show-password
          autocomplete="current-password"
        />
      </el-form-item>
      <el-form-item label="新密码">
        <el-input
          v-model="form.newPassword"
          type="password"
          show-password
          autocomplete="new-password"
        />
      </el-form-item>
      <el-form-item label="确认新密码">
        <el-input
          v-model="form.confirmPassword"
          type="password"
          show-password
          autocomplete="new-password"
        />
      </el-form-item>
      <el-button type="primary" :loading="loading" native-type="submit">保存</el-button>
    </el-form>
  </el-card>
</template>

<style scoped>
.title {
  margin: 0 0 8px;
  font-size: 18px;
}

.hint {
  margin: 0 0 16px;
  font-size: 12px;
  color: #909399;
  line-height: 1.5;
}
</style>
