<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Message, Lock, Postcard, View, Hide } from '@element-plus/icons-vue'
import AuthShell from '@/components/auth/AuthShell.vue'
import * as authApi from '@/api/auth'
import '@/styles/auth.css'

const router = useRouter()

type LoginMode = 'email' | 'studentId'

const mode = ref<LoginMode>('email')
const showPassword = ref(false)
const loading = ref(false)

const form = ref({
  email: '',
  studentId: '',
  password: '',
})

async function onSubmit() {
  if (!form.value.password) {
    ElMessage.warning('请输入密码')
    return
  }
  if (mode.value === 'email' && !form.value.email.trim()) {
    ElMessage.warning('请输入邮箱')
    return
  }
  if (mode.value === 'studentId' && !form.value.studentId.trim()) {
    ElMessage.warning('请输入学号')
    return
  }

  loading.value = true
  try {
    const data =
      mode.value === 'email'
        ? { email: form.value.email.trim(), password: form.value.password }
        : { studentId: form.value.studentId.trim(), password: form.value.password }

    await authApi.login(data)
    ElMessage.success('登录成功')
    router.push('/')
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '登录失败')
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <AuthShell :icon="Message" tagline="Campus Trade · 欢迎回来">
    <div class="auth-tabs">
      <button
        type="button"
        class="auth-tab"
        :class="{ active: mode === 'email' }"
        @click="mode = 'email'"
      >
        邮箱登录
      </button>
      <button
        type="button"
        class="auth-tab"
        :class="{ active: mode === 'studentId' }"
        @click="mode = 'studentId'"
      >
        学号登录
      </button>
    </div>

    <form @submit.prevent="onSubmit">
      <div class="auth-field">
        <el-input
          v-if="mode === 'email'"
          v-model="form.email"
          placeholder="请输入注册邮箱"
          size="large"
          type="email"
          autocomplete="email"
        >
          <template #prefix>
            <el-icon><Message /></el-icon>
          </template>
        </el-input>
        <el-input
          v-else
          v-model="form.studentId"
          placeholder="请输入学号"
          size="large"
          maxlength="20"
          autocomplete="username"
        >
          <template #prefix>
            <el-icon><Postcard /></el-icon>
          </template>
        </el-input>
      </div>

      <div class="auth-field">
        <el-input
          v-model="form.password"
          :type="showPassword ? 'text' : 'password'"
          placeholder="请输入密码"
          size="large"
          autocomplete="current-password"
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

      <div class="auth-options">
        <router-link :to="{ name: 'forgot-password' }">忘记密码？</router-link>
      </div>

      <el-button type="primary" class="auth-submit" :loading="loading" @click="onSubmit">
        登 录
      </el-button>
    </form>

    <template #footer>
      还没有账号？<router-link to="/register">立即注册</router-link>
    </template>
  </AuthShell>
</template>
