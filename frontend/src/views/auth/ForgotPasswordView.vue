<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Message, Postcard, Lock, Key } from '@element-plus/icons-vue'
import AuthShell from '@/components/auth/AuthShell.vue'
import * as authApi from '@/api/auth'
import '@/styles/auth.css'

const router = useRouter()

const form = ref({
  studentId: '',
  email: '',
  verificationCode: '',
  newPassword: '',
  confirmPassword: '',
})

const loading = ref(false)
const sendingCode = ref(false)
const codeSent = ref(false)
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
  if (!form.value.studentId.trim()) {
    ElMessage.warning('请输入学号')
    return
  }
  if (!form.value.email.trim()) {
    ElMessage.warning('请输入注册邮箱')
    return
  }
  if (countdown.value > 0 || sendingCode.value) return

  sendingCode.value = true
  try {
    await authApi.sendForgotPasswordCode({
      studentId: form.value.studentId.trim(),
      email: form.value.email.trim(),
    })
    codeSent.value = true
    ElMessage.success('验证码已发送至您的邮箱')
    startCountdown()
  } catch (e) {
    ElMessage.error(e instanceof Error ? e.message : '发送失败')
  } finally {
    sendingCode.value = false
  }
}

async function onSubmit() {
  const { studentId, email, verificationCode, newPassword, confirmPassword } = form.value
  if (!studentId.trim() || !email.trim() || !verificationCode.trim() || !newPassword) {
    ElMessage.warning('请填写完整信息')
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
    await authApi.resetPasswordWithCode({
      studentId: studentId.trim(),
      email: email.trim(),
      verificationCode: verificationCode.trim(),
      newPassword,
    })
    ElMessage.success('密码已重置，请登录')
    router.push({ name: 'login' })
  } catch (e) {
    ElMessage.error(e instanceof Error ? e.message : '重置失败')
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <AuthShell :icon="Key" tagline="找回密码 · 邮箱验证码">
    <el-form label-position="top" class="auth-form" @submit.prevent="onSubmit">
      <el-form-item label="学号">
        <el-input v-model="form.studentId" placeholder="请输入学号" maxlength="20">
          <template #prefix><el-icon><Postcard /></el-icon></template>
        </el-input>
      </el-form-item>

      <el-form-item label="注册邮箱">
        <el-input v-model="form.email" type="email" placeholder="请输入注册时绑定的邮箱">
          <template #prefix><el-icon><Message /></el-icon></template>
        </el-input>
      </el-form-item>

      <el-form-item label="邮箱验证码">
        <div class="code-row">
          <el-input v-model="form.verificationCode" maxlength="6" placeholder="6 位验证码" />
          <el-button type="primary" plain :loading="sendingCode" :disabled="countdown > 0" @click="sendCode">
            {{ countdown > 0 ? `${countdown}s 后重发` : codeSent ? '重新发送' : '发送验证码' }}
          </el-button>
        </div>
        <p class="form-tip">验证码由官方邮箱 haq.060907@qq.com 发送，10 分钟内有效。若未收到请检查垃圾箱，并确认学号与注册邮箱一致。</p>
      </el-form-item>

      <el-form-item label="新密码">
        <el-input v-model="form.newPassword" type="password" show-password placeholder="至少 6 位">
          <template #prefix><el-icon><Lock /></el-icon></template>
        </el-input>
      </el-form-item>

      <el-form-item label="确认新密码">
        <el-input v-model="form.confirmPassword" type="password" show-password placeholder="再次输入新密码">
          <template #prefix><el-icon><Lock /></el-icon></template>
        </el-input>
      </el-form-item>

      <el-button type="primary" class="auth-submit" :loading="loading" native-type="submit">
        重置密码并登录
      </el-button>
    </el-form>

    <template #footer>
      <router-link :to="{ name: 'login' }" class="auth-link">返回登录</router-link>
    </template>
  </AuthShell>
</template>

<style scoped>
.code-row {
  display: flex;
  gap: 12px;
  width: 100%;
}

.code-row .el-input {
  flex: 1;
}

.form-tip {
  margin: 8px 0 0;
  font-size: 12px;
  color: #64748b;
  line-height: 1.5;
}
</style>
