<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import * as authApi from '@/api/auth'

const router = useRouter()

const form = ref({
  currentPassword: '',
  verificationCode: '',
  newPassword: '',
  confirmPassword: '',
})

const loading = ref(false)
const sendingCode = ref(false)
const countdown = ref(0)
let countdownTimer: ReturnType<typeof setInterval> | null = null

function startCountdown() {
  countdown.value = 60
  countdownTimer = setInterval(() => {
    countdown.value -= 1
    if (countdown.value <= 0 && countdownTimer) {
      clearInterval(countdownTimer)
      countdownTimer = null
    }
  }, 1000)
}

async function sendCode() {
  if (countdown.value > 0 || sendingCode.value) return
  sendingCode.value = true
  try {
    await authApi.sendChangePasswordCode()
    ElMessage.success('验证码已发送，请查收绑定邮箱（未配置 SMTP 时请看后端控制台）')
    startCountdown()
  } catch (e) {
    ElMessage.error(e instanceof Error ? e.message : '发送失败，请先在个人信息中绑定邮箱')
  } finally {
    sendingCode.value = false
  }
}

async function onSubmit() {
  const { currentPassword, verificationCode, newPassword, confirmPassword } = form.value
  if (!currentPassword || !verificationCode || !newPassword) {
    ElMessage.warning('请填写当前密码、验证码与新密码')
    return
  }
  if (newPassword !== confirmPassword) {
    ElMessage.warning('两次输入的新密码不一致')
    return
  }
  if (newPassword.length < 6) {
    ElMessage.warning('新密码长度至少 6 位')
    return
  }
  loading.value = true
  try {
    await authApi.changePassword({ currentPassword, newPassword, verificationCode })
    ElMessage.success('密码已更新')
    form.value = { currentPassword: '', verificationCode: '', newPassword: '', confirmPassword: '' }
    router.push({ name: 'profile' })
  } catch (e) {
    ElMessage.error(e instanceof Error ? e.message : '修改失败')
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <el-card shadow="never" class="pwd-card">
    <h2 class="title">修改密码</h2>
    <p class="hint">
      需验证当前密码。验证码由官方邮箱 haq.060907@qq.com 发送至您在个人信息中绑定的邮箱。
    </p>
    <el-form label-position="top" class="form" @submit.prevent="onSubmit">
      <el-form-item label="当前密码">
        <el-input
          v-model="form.currentPassword"
          type="password"
          show-password
          autocomplete="current-password"
        />
      </el-form-item>
      <el-form-item label="邮箱验证码">
        <div class="code-row">
          <el-input v-model="form.verificationCode" maxlength="6" placeholder="6 位验证码" />
          <el-button
            type="primary"
            plain
            :loading="sendingCode"
            :disabled="countdown > 0"
            @click="sendCode"
          >
            {{ countdown > 0 ? `${countdown}s 后重发` : '发送验证码' }}
          </el-button>
        </div>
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
.pwd-card {
  max-width: 480px;
}

.title {
  margin: 0 0 8px;
  font-size: 18px;
}

.hint {
  margin: 0 0 16px;
  font-size: 13px;
  color: #64748b;
  line-height: 1.6;
}

.form {
  max-width: 420px;
}

.code-row {
  display: flex;
  gap: 12px;
  width: 100%;
}

.code-row .el-input {
  flex: 1;
}
</style>
