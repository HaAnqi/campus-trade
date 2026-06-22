<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { User, Lock } from '@element-plus/icons-vue'
import * as authApi from '@/api/auth'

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
  if (!form.value.password || (!form.value.email && !form.value.studentId)) {
    ElMessage.warning('请填写完整信息')
    return
  }
  
  loading.value = true
  try {
    const data = mode.value === 'email' 
      ? { email: form.value.email, password: form.value.password }
      : { studentId: form.value.studentId, password: form.value.password }
    
    const result = await authApi.login(data)
    localStorage.setItem('access_token', result.token)
    localStorage.setItem('auth_user', JSON.stringify(result.user))
    ElMessage.success('登录成功')
    router.push('/')
  } catch (err: any) {
    ElMessage.error(err.message || '登录失败')
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="login-page">
    <div class="page-mask"></div>
    <div class="login-container">
      <div class="login-card">
        <div class="card-header">
          <div class="logo-wrapper">
            <div class="logo-icon">
              <User class="logo-user" />
            </div>
            <h1 class="logo-title">校园闲置交易</h1>
            <p class="logo-subtitle">Campus Trade</p>
          </div>
        </div>

        <div class="card-body">
          <div class="mode-switch">
            <el-radio-group v-model="mode" class="radio-group">
              <el-radio-button label="email" value="email">邮箱登录</el-radio-button>
              <el-radio-button label="studentId" value="studentId">学号登录</el-radio-button>
            </el-radio-group>
          </div>

          <form class="login-form" @submit.prevent="onSubmit">
            <div class="form-group">
              <div class="input-wrapper">
                <User class="input-icon" />
                <el-input
                  v-model="form.email"
                  v-if="mode === 'email'"
                  placeholder="请输入邮箱"
                  class="form-input"
                  type="email"
                  autocomplete="email"
                />
                <el-input
                  v-else
                  v-model="form.studentId"
                  placeholder="请输入学号"
                  class="form-input"
                  maxlength="20"
                  autocomplete="username"
                />
                <div class="input-border-glow"></div>
              </div>
            </div>

            <div class="form-group">
              <div class="input-wrapper">
                <Lock class="input-icon" />
                <el-input
                  v-model="form.password"
                  :type="showPassword ? 'text' : 'password'"
                  placeholder="请输入密码"
                  class="form-input"
                  autocomplete="current-password"
                  @click:append="showPassword = !showPassword"
                />
                <div class="input-border-glow"></div>
              </div>
            </div>

            <div class="form-options">
              <router-link :to="{ name: 'forgot-password' }" class="forgot-link">
                忘记密码？
              </router-link>
            </div>

            <el-button
              type="primary"
              class="login-btn"
              :disabled="loading"
              @click="onSubmit"
            >
              <span v-if="loading">登录中...</span>
              <span v-else>登 录</span>
            </el-button>
          </form>
        </div>

        <div class="card-footer">
          <span class="register-hint">
            还没有账号？
            <router-link to="/register" class="register-link">立即注册</router-link>
          </span>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.login-page {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%) !important;
  position: fixed;
  inset: 0;
  overflow: hidden;
  z-index: 9999;
}

.login-page::before,
.login-page::after {
  content: none !important;
  display: none !important;
}

.login-page > *::before,
.login-page > *::after {
  content: none !important;
  display: none !important;
}

.login-container {
  width: 100%;
  max-width: 420px;
  padding: 20px;
  position: relative;
  z-index: 10;
}

.login-card {
  background: rgba(255, 255, 255, 0.98);
  border-radius: 20px;
  padding: 40px;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.3);
  position: relative;
  z-index: 20;
}

.login-card::before,
.login-card::after {
  content: none !important;
  display: none !important;
}

.card-header {
  text-align: center;
  margin-bottom: 30px;
}

.logo-wrapper {
  display: flex;
  flex-direction: column;
  align-items: center;
}

.logo-icon {
  width: 80px;
  height: 80px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  margin-bottom: 15px;
  box-shadow: 0 10px 30px rgba(102, 126, 234, 0.4);
}

.logo-user {
  font-size: 40px;
  color: white;
}

.logo-title {
  font-size: 28px;
  font-weight: 700;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
  margin: 0 0 5px 0;
}

.logo-subtitle {
  font-size: 14px;
  color: #999;
  margin: 0;
}

.mode-switch {
  margin-bottom: 25px;
}

.radio-group {
  width: 100%;
  background: #f5f7fa;
  border-radius: 10px;
  padding: 5px;
}

.form-group {
  margin-bottom: 20px;
}

.input-wrapper {
  position: relative;
}

.input-icon {
  position: absolute;
  left: 15px;
  top: 50%;
  transform: translateY(-50%);
  color: #999;
  font-size: 18px;
}

.form-input {
  width: 100%;
  padding: 15px 15px 15px 45px;
  border: 2px solid #e8ecf0;
  border-radius: 12px;
  font-size: 15px;
  transition: all 0.3s;
  box-sizing: border-box;
}

.form-input:focus {
  border-color: #667eea;
  box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
}

.input-border-glow {
  position: absolute;
  inset: 0;
  border-radius: 12px;
  background: linear-gradient(135deg, rgba(102, 126, 234, 0.2), rgba(118, 75, 162, 0.2));
  opacity: 0;
  transition: opacity 0.3s;
  pointer-events: none;
}

.form-input:focus + .input-border-glow {
  opacity: 1;
}

.form-options {
  text-align: right;
  margin-bottom: 25px;
}

.forgot-link {
  color: #667eea;
  font-size: 14px;
  text-decoration: none;
}

.forgot-link:hover {
  text-decoration: underline;
}

.login-btn {
  width: 100%;
  height: 48px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border: none;
  border-radius: 12px;
  font-size: 16px;
  font-weight: 600;
  color: white;
  transition: all 0.3s;
}

.login-btn:hover {
  transform: translateY(-2px);
  box-shadow: 0 10px 25px rgba(102, 126, 234, 0.4);
}

.card-footer {
  text-align: center;
  margin-top: 25px;
  padding-top: 25px;
  border-top: 1px solid #eee;
}

.register-hint {
  font-size: 14px;
  color: #666;
}

.register-link {
  color: #667eea;
  text-decoration: none;
  font-weight: 600;
}

.register-link:hover {
  text-decoration: underline;
}
</style>
