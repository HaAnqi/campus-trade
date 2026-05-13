<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Key, ArrowLeft } from '@element-plus/icons-vue'
import * as authApi from '@/api/auth'

const router = useRouter()

const form = ref({
  studentId: '',
  email: '',
})

const loading = ref(false)
const submitted = ref(false)
const resetToken = ref('')

async function onSubmit() {
  if (!form.value.studentId.trim()) {
    ElMessage.warning('请输入学号')
    return
  }
  if (!form.value.email.trim()) {
    ElMessage.warning('请输入邮箱')
    return
  }

  loading.value = true
  try {
    await authApi.forgotPassword({
      studentId: form.value.studentId.trim(),
      email: form.value.email.trim(),
    })
    submitted.value = true
    ElMessage.success('请求已提交，请查看控制台获取重置令牌（开发环境）')
  } catch (e) {
    ElMessage.error(e instanceof Error ? e.message : '请求失败')
  } finally {
    loading.value = false
  }
}

async function onResetPassword() {
  if (!resetToken.value.trim()) {
    ElMessage.warning('请输入重置令牌')
    return
  }
  router.push({
    name: 'reset-password',
    query: { token: resetToken.value.trim() },
  })
}
</script>

<template>
  <div class="forgot-container">
    <div class="forgot-bg"></div>
    <div class="forgot-bg-blur"></div>
    
    <div class="floating-elements">
      <div class="float-circle float-circle-1"></div>
      <div class="float-circle float-circle-2"></div>
      <div class="float-circle float-circle-3"></div>
    </div>

    <div class="forgot-wrapper">
      <div class="forgot-card">
        <div class="card-glow"></div>
        
        <button class="back-btn" @click="router.push({ name: 'login' })">
          <ArrowLeft class="back-icon" />
          <span>返回登录</span>
        </button>

        <div class="forgot-header">
          <div class="logo-section">
            <div class="logo-icon">
              <Key />
            </div>
            <h1 class="logo-title">忘记密码</h1>
            <p class="logo-subtitle">验证信息以重置密码</p>
          </div>
        </div>

        <div v-if="!submitted" class="forgot-body">
          <form class="forgot-form" @submit.prevent="onSubmit">
            <div class="form-group">
              <div class="input-wrapper">
                <Mail class="input-icon" />
                <el-input
                  v-model="form.studentId"
                  placeholder="请输入学号"
                  class="form-input"
                  maxlength="20"
                />
                <div class="input-border-glow"></div>
              </div>
            </div>

            <div class="form-group">
              <div class="input-wrapper">
                <Mail class="input-icon" />
                <el-input
                  v-model="form.email"
                  type="email"
                  placeholder="请输入注册邮箱"
                  class="form-input"
                />
                <div class="input-border-glow"></div>
              </div>
            </div>

            <el-button
              type="primary"
              class="forgot-btn"
              :loading="loading"
              native-type="submit"
            >
              <Send class="btn-icon" />
              <span>提交申请</span>
            </el-button>
          </form>

          <p class="security-tip">
            验证成功后将生成重置令牌，用于重置密码
          </p>
        </div>

        <div v-else class="success-body">
          <div class="success-icon-wrapper">
            <Shield class="success-icon" />
          </div>
          <h3 class="success-title">申请已提交</h3>
          <p class="success-text">请查看后端控制台获取重置令牌</p>
          
          <div class="token-input-section">
            <p class="token-label">输入重置令牌：</p>
            <div class="input-wrapper">
              <Key class="input-icon" />
              <el-input
                v-model="resetToken"
                placeholder="请输入重置令牌"
                class="form-input"
              />
              <div class="input-border-glow"></div>
            </div>
            <el-button
              type="primary"
              class="reset-btn"
              @click="onResetPassword"
            >
              <Key class="btn-icon" />
              <span>去重置密码</span>
            </el-button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.forgot-container {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 20px;
  position: relative;
  overflow: hidden;
}

.forgot-bg {
  position: absolute;
  inset: 0;
  background: linear-gradient(135deg, #0a0e17 0%, #111827 30%, #1e3799 70%, #0c2461 100%);
}

.forgot-bg-blur {
  position: absolute;
  inset: 0;
  background: 
    radial-gradient(circle at 10% 20%, rgba(24, 144, 255, 0.2) 0%, transparent 50%),
    radial-gradient(circle at 90% 80%, rgba(118, 75, 162, 0.15) 0%, transparent 40%);
  backdrop-filter: blur(120px);
}

.floating-elements {
  position: absolute;
  inset: 0;
  pointer-events: none;
  overflow: hidden;
}

.float-circle {
  position: absolute;
  border-radius: 50%;
  opacity: 0.4;
  filter: blur(80px);
}

.float-circle-1 {
  width: 300px;
  height: 300px;
  background: linear-gradient(135deg, #1890ff, transparent);
  top: -100px;
  right: -50px;
  animation: float-slow 15s ease-in-out infinite;
}

.float-circle-2 {
  width: 200px;
  height: 200px;
  background: linear-gradient(135deg, #764ba2, transparent);
  bottom: -80px;
  left: -30px;
  animation: float-slow 18s ease-in-out infinite reverse;
}

.float-circle-3 {
  width: 150px;
  height: 150px;
  background: linear-gradient(135deg, #00d2ff, transparent);
  top: 40%;
  right: 20%;
  animation: float-medium 10s ease-in-out infinite;
}

@keyframes float-slow {
  0%, 100% {
    transform: translate(0, 0) scale(1);
  }
  33% {
    transform: translate(30px, 20px) scale(1.1);
  }
  66% {
    transform: translate(-20px, 30px) scale(0.9);
  }
}

@keyframes float-medium {
  0%, 100% {
    transform: translate(0, 0);
  }
  50% {
    transform: translate(20px, -20px);
  }
}

.forgot-wrapper {
  position: relative;
  z-index: 10;
  width: 100%;
  max-width: 420px;
}

.forgot-card {
  background: rgba(26, 34, 52, 0.9);
  backdrop-filter: blur(30px);
  border-radius: 28px;
  border: 1px solid rgba(24, 144, 255, 0.15);
  padding: 48px;
  position: relative;
  overflow: hidden;
  box-shadow: 
    0 25px 80px -15px rgba(0, 0, 0, 0.6),
    0 0 60px rgba(24, 144, 255, 0.1);
}

.card-glow {
  position: absolute;
  top: -50%;
  left: -50%;
  width: 200%;
  height: 200%;
  background: radial-gradient(circle at center, rgba(24, 144, 255, 0.08) 0%, transparent 70%);
  pointer-events: none;
}

.back-btn {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 8px 14px;
  background: rgba(255, 255, 255, 0.05);
  border: 1px solid rgba(255, 255, 255, 0.08);
  border-radius: 12px;
  color: #94a3b8;
  font-size: 13px;
  cursor: pointer;
  transition: all 0.3s ease;
  margin-bottom: 24px;
}

.back-btn:hover {
  background: rgba(24, 144, 255, 0.1);
  border-color: rgba(24, 144, 255, 0.2);
  color: #1890ff;
}

.back-icon {
  font-size: 14px;
}

.forgot-header {
  text-align: center;
  margin-bottom: 36px;
  position: relative;
  z-index: 1;
}

.logo-section {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 10px;
}

.logo-icon {
  width: 64px;
  height: 64px;
  background: linear-gradient(135deg, #1890ff 0%, #764ba2 50%, #00d2ff 100%);
  border-radius: 22px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 28px;
  color: white;
  box-shadow: 
    0 10px 40px rgba(24, 144, 255, 0.4),
    0 0 0 1px rgba(255, 255, 255, 0.1);
  margin-bottom: 8px;
  animation: pulse-glow 3s ease-in-out infinite;
}

@keyframes pulse-glow {
  0%, 100% {
    box-shadow: 0 10px 40px rgba(24, 144, 255, 0.4), 0 0 0 1px rgba(255, 255, 255, 0.1);
  }
  50% {
    box-shadow: 0 15px 50px rgba(24, 144, 255, 0.6), 0 0 0 1px rgba(255, 255, 255, 0.15);
  }
}

.logo-title {
  font-size: 28px;
  font-weight: 800;
  background: linear-gradient(135deg, #87ceeb 0%, #1e90ff 30%, #00bfff 60%, #74b9ff 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
  margin: 0;
  letter-spacing: -1px;
}

.logo-subtitle {
  font-size: 14px;
  color: #94a3b8;
  margin: 0;
}

.forgot-body,
.success-body {
  display: flex;
  flex-direction: column;
  gap: 24px;
  position: relative;
  z-index: 1;
}

.forgot-form {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.form-group {
  position: relative;
}

.input-wrapper {
  position: relative;
}

.input-icon {
  position: absolute;
  left: 18px;
  top: 50%;
  transform: translateY(-50%);
  font-size: 18px;
  color: #64748b;
  transition: color 0.3s ease;
  z-index: 1;
}

.form-input:focus + .input-icon {
  color: #1890ff;
}

.form-input {
  width: 100%;
  background: rgba(17, 24, 39, 0.8);
  border: 1px solid rgba(255, 255, 255, 0.08);
  border-radius: 16px;
  padding: 16px 18px 16px 52px;
  font-size: 15px;
  color: white;
  transition: all 0.3s ease;
  backdrop-filter: blur(10px);
}

.form-input:focus {
  border-color: #1890ff;
  box-shadow: 
    0 0 0 3px rgba(24, 144, 255, 0.1),
    0 0 30px rgba(24, 144, 255, 0.1);
}

.form-input::placeholder {
  color: #475569;
}

.input-border-glow {
  position: absolute;
  inset: -1px;
  border-radius: 17px;
  background: linear-gradient(135deg, #1890ff, #764ba2, #00d2ff);
  opacity: 0;
  transition: opacity 0.3s ease;
  z-index: -1;
}

.form-input:focus + .input-border-glow {
  opacity: 0.5;
}

.forgot-btn,
.reset-btn {
  width: 100%;
  background: linear-gradient(135deg, #1890ff 0%, #0050b3 100%);
  border: none;
  border-radius: 16px;
  padding: 16px;
  font-size: 15px;
  font-weight: 600;
  color: white;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 10px;
  transition: all 0.3s ease;
  box-shadow: 0 6px 25px rgba(24, 144, 255, 0.4);
  margin-top: 8px;
}

.forgot-btn:hover,
.reset-btn:hover {
  transform: translateY(-3px);
  box-shadow: 0 10px 35px rgba(24, 144, 255, 0.5);
}

.btn-icon {
  font-size: 18px;
}

.security-tip {
  font-size: 12px;
  color: #475569;
  text-align: center;
  margin: 0;
}

.success-icon-wrapper {
  width: 80px;
  height: 80px;
  background: linear-gradient(135deg, rgba(16, 185, 129, 0.2), rgba(5, 150, 105, 0.1));
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  margin: 0 auto;
  margin-bottom: 16px;
}

.success-icon {
  font-size: 40px;
  color: #10b981;
}

.success-title {
  font-size: 22px;
  font-weight: 700;
  color: white;
  text-align: center;
  margin: 0;
}

.success-text {
  font-size: 14px;
  color: #94a3b8;
  text-align: center;
  margin: 8px 0 24px 0;
}

.token-input-section {
  padding: 20px;
  background: rgba(24, 144, 255, 0.05);
  border: 1px solid rgba(24, 144, 255, 0.15);
  border-radius: 16px;
}

.token-label {
  font-size: 14px;
  color: #cbd5e1;
  margin: 0 0 12px 0;
}
</style>
