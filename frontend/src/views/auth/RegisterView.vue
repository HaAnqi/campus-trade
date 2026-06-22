<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { User, Lock, Message, Postcard, View, Hide } from '@element-plus/icons-vue'
import AuthShell from '@/components/auth/AuthShell.vue'
import * as authApi from '@/api/auth'
import '@/styles/auth.css'

const router = useRouter()

const form = ref({
  username: '',
  studentId: '',
  email: '',
  password: '',
  confirmPassword: '',
})

const showPassword = ref(false)
const showConfirmPassword = ref(false)
const loading = ref(false)

async function onSubmit() {
  if (!form.value.username || !form.value.studentId || !form.value.email || !form.value.password) {
    ElMessage.warning('请填写完整信息')
    return
  }
  if (form.value.password !== form.value.confirmPassword) {
    ElMessage.error('两次输入的密码不一致')
    return
  }
  if (form.value.password.length < 6) {
    ElMessage.error('密码长度不能少于6位')
    return
  }

  loading.value = true
  try {
    await authApi.register({
      username: form.value.username,
      studentId: form.value.studentId,
      email: form.value.email,
      password: form.value.password,
    })
    ElMessage.success('注册成功，请登录')
    router.push('/login')
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : String(err || '注册失败'))
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <AuthShell :icon="User" tagline="Campus Trade · 加入校园交易社区">
    <form class="auth-form-grid two-col" @submit.prevent="onSubmit">
      <div class="auth-field full">
        <el-input
          v-model="form.username"
          placeholder="用户名"
          size="large"
          autocomplete="username"
        >
          <template #prefix>
            <el-icon><User /></el-icon>
          </template>
        </el-input>
      </div>

      <div class="auth-field">
        <el-input
          v-model="form.studentId"
          placeholder="学号"
          size="large"
          maxlength="20"
          autocomplete="off"
        >
          <template #prefix>
            <el-icon><Postcard /></el-icon>
          </template>
        </el-input>
      </div>

      <div class="auth-field">
        <el-input
          v-model="form.email"
          placeholder="邮箱"
          size="large"
          type="email"
          autocomplete="email"
        >
          <template #prefix>
            <el-icon><Message /></el-icon>
          </template>
        </el-input>
      </div>

      <div class="auth-field">
        <el-input
          v-model="form.password"
          :type="showPassword ? 'text' : 'password'"
          placeholder="密码（至少6位）"
          size="large"
          autocomplete="new-password"
        >
          <template #prefix>
            <el-icon><Lock /></el-icon>
          </template>
          <template #suffix>
            <el-icon class="auth-pwd-toggle" @click="showPassword = !showPassword">
              <View v-if="!showPassword" />
              <Hide v-else />
            </el-icon>
          </template>
        </el-input>
      </div>

      <div class="auth-field">
        <el-input
          v-model="form.confirmPassword"
          :type="showConfirmPassword ? 'text' : 'password'"
          placeholder="确认密码"
          size="large"
          autocomplete="new-password"
        >
          <template #prefix>
            <el-icon><Lock /></el-icon>
          </template>
          <template #suffix>
            <el-icon class="auth-pwd-toggle" @click="showConfirmPassword = !showConfirmPassword">
              <View v-if="!showConfirmPassword" />
              <Hide v-else />
            </el-icon>
          </template>
        </el-input>
      </div>

      <div class="auth-field full">
        <el-button type="primary" class="auth-submit" :loading="loading" @click="onSubmit">
          注 册
        </el-button>
      </div>
    </form>

    <template #footer>
      已有账号？<router-link to="/login">立即登录</router-link>
    </template>
  </AuthShell>
</template>
