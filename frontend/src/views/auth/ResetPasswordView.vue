<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Key, ArrowLeft, Lock, Check } from '@element-plus/icons-vue'
import * as authApi from '@/api/auth'

const router = useRouter()
const route = useRoute()

const form = ref({
  token: '',
  newPassword: '',
  confirmPassword: '',
})

const showPassword = ref(false)
const showConfirmPassword = ref(false)
const loading = ref(false)

onMounted(() => {
  const token = route.query.token as string
  if (token) {
    form.value.token = token
  }
})

async function onSubmit() {
  if (!form.value.token) {
    ElMessage.warning('请提供重置令牌')
    return
  }
  if (!form.value.newPassword || !form.value.confirmPassword) {
    ElMessage.warning('请填写完整信息')
    return
  }
  if (form.value.newPassword !== form.value.confirmPassword) {
    ElMessage.error('两次输入的密码不一致')
    return
  }
  if (form.value.newPassword.length < 6) {
    ElMessage.error('密码长度不能少于6位')
    return
  }

  loading.value = true
  try {
    await authApi.resetPassword({
      token: form.value.token,
      newPassword: form.value.newPassword,
    })
    ElMessage.success('密码重置成功，请登录')
    router.push('/login')
  } catch (err: any) {
    ElMessage.error(err.message || '重置失败')
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="reset-page">
    <div class="reset-container">
      <div class="reset-card">
        <div class="card-header">
          <div class="logo-wrapper">
            <div class="logo-icon">
              <Key class="logo-key" />
            </div>
            <h1 class="logo-title">重置密码</h1>
            <p class="logo-subtitle">Reset Password</p>
          </div>
        </div>

        <div class="card-body">
          <form class="reset-form" @submit.prevent="onSubmit">
            <div class="form-group">
              <div class="input-wrapper">
                <Key class="input-icon" />
                <el-input
                  v-model="form.token"
                  placeholder="请输入重置令牌"
                  class="form-input"
                />
                <div class="input-border-glow"></div>
              </div>
            </div>

            <div class="form-group">
              <div class="input-wrapper">
                <Lock class="input-icon" />
                <el-input
                  v-model="form.newPassword"
                  :type="showPassword ? 'text' : 'password'"
                  placeholder="请输入新密码"
                  class="form-input"
                  autocomplete="new-password"
                  @click:append="showPassword = !showPassword"
                />
                <div class="input-border-glow"></div>
              </div>
            </div>

            <div class="form-group">
              <div class="input-wrapper">
                <Lock class="input-icon" />
                <el-input
                  v-model="form.confirmPassword"
                  :type="showConfirmPassword ? 'text' : 'password'"
                  placeholder="请确认新密码"
                  class="form-input"
                  autocomplete="new-password"
                  @click:append="showConfirmPassword = !showConfirmPassword"
                />
                <div class="input-border-glow"></div>
              </div>
            </div>

            <div class="form-actions">
              <el-button
                type="default"
                class="back-btn"
                @click="router.push('/login')"
              >
                <ArrowLeft class="btn-icon" />
                返回登录
              </el-button>
              <el-button
                type="primary"
                class="reset-btn"
                :loading="loading"
                @click="onSubmit"
              >
                <Check class="btn-icon" />
                重置密码
              </el-button>
            </div>
          </form>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.reset-page {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
}

.reset-container {
  width: 100%;
  max-width: 420px;
  padding: 20px;
}

.reset-card {
  background: rgba(255, 255, 255, 0.95);
  border-radius: 20px;
  padding: 40px;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.3);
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

.logo-key {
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

.form-actions {
  display: flex;
  gap: 15px;
}

.back-btn {
  flex: 1;
  height: 48px;
  border-radius: 12px;
  font-size: 15px;
  font-weight: 500;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  transition: all 0.3s;
}

.back-btn:hover {
  transform: translateY(-2px);
}

.reset-btn {
  flex: 2;
  height: 48px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border: none;
  border-radius: 12px;
  font-size: 15px;
  font-weight: 600;
  color: white;
  transition: all 0.3s;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
}

.reset-btn:hover {
  transform: translateY(-2px);
  box-shadow: 0 10px 25px rgba(102, 126, 234, 0.4);
}

.btn-icon {
  font-size: 16px;
}
</style>
