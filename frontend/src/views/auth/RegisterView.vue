<script setup lang="ts">import { ref } from 'vue';
import { useRouter } from 'vue-router';
import { ElMessage } from 'element-plus';
import { User, Lock, Check, Star } from '@element-plus/icons-vue';
import * as authApi from '@/api/auth';

const router = useRouter();
const form = ref({
 username: '',
 studentId: '',
 email: '',
 password: '',
 confirmPassword: '',
});
const showPassword = ref(false);
const showConfirmPassword = ref(false);
const loading = ref(false);
async function onSubmit() {
 if (!form.value.username || !form.value.studentId || !form.value.email || !form.value.password) {
 ElMessage.warning('请填写完整信息');
 return;
 }
 if (form.value.password !== form.value.confirmPassword) {
 ElMessage.error('两次输入的密码不一致');
 return;
 }
 if (form.value.password.length < 6) {
 ElMessage.error('密码长度不能少于6位');
 return;
 }
 loading.value = true;
 try {
 await authApi.register({
 username: form.value.username,
 studentId: form.value.studentId,
 email: form.value.email,
 password: form.value.password,
 });
 ElMessage.success('注册成功，请登录');
 router.push('/login');
 }
 catch (err: any) {
 ElMessage.error(err.message || '注册失败');
 }
 finally {
 loading.value = false;
 }
}
</script>

<template>
  <div class="register-page">
    <div class="page-mask"></div>
    <div class="register-container">
      <div class="register-card">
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
          <form class="register-form" @submit.prevent="onSubmit">
            <div class="form-group">
              <div class="input-wrapper">
                <User class="input-icon" />
                <el-input
                  v-model="form.username"
                  placeholder="请输入用户名"
                  class="form-input"
                  autocomplete="username"
                />
                <div class="input-border-glow"></div>
              </div>
            </div>

            <div class="form-group">
              <div class="input-wrapper">
                <Star class="input-icon" />
                <el-input
                  v-model="form.studentId"
                  placeholder="请输入学号"
                  class="form-input"
                  maxlength="20"
                  autocomplete="off"
                />
                <div class="input-border-glow"></div>
              </div>
            </div>

            <div class="form-group">
              <div class="input-wrapper">
                <User class="input-icon" />
                <el-input
                  v-model="form.email"
                  placeholder="请输入邮箱"
                  class="form-input"
                  type="email"
                  autocomplete="email"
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
                  autocomplete="new-password"
                />
                <span class="password-toggle" @click="showPassword = !showPassword">
                  <Check v-if="showPassword" />
                  <Lock v-else />
                </span>
                <div class="input-border-glow"></div>
              </div>
            </div>

            <div class="form-group">
              <div class="input-wrapper">
                <Lock class="input-icon" />
                <el-input
                  v-model="form.confirmPassword"
                  :type="showConfirmPassword ? 'text' : 'password'"
                  placeholder="请确认密码"
                  class="form-input"
                  autocomplete="new-password"
                />
                <span class="password-toggle" @click="showConfirmPassword = !showConfirmPassword">
                  <Check v-if="showConfirmPassword" />
                  <Lock v-else />
                </span>
                <div class="input-border-glow"></div>
              </div>
            </div>

            <el-button
              type="primary"
              class="register-btn"
              :disabled="loading"
              @click="onSubmit"
            >
              <Check v-if="!loading" class="btn-icon" />
              <span v-if="loading">注册中...</span>
              <span v-else>注 册</span>
            </el-button>
          </form>
        </div>

        <div class="card-footer">
          <span class="login-hint">
            已有账号？
            <router-link to="/login" class="login-link">立即登录</router-link>
          </span>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.register-page {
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

.register-page::before,
.register-page::after {
  content: none !important;
  display: none !important;
}

.register-page > *::before,
.register-page > *::after {
  content: none !important;
  display: none !important;
}

.register-container {
  width: 100%;
  max-width: 420px;
  padding: 20px;
  position: relative;
  z-index: 10;
}

.register-card {
  background: rgba(255, 255, 255, 0.98);
  border-radius: 20px;
  padding: 40px;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.3);
  position: relative;
  z-index: 20;
}

.register-card::before,
.register-card::after {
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

.form-group {
  margin-bottom: 18px;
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

.register-btn {
  width: 100%;
  height: 48px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border: none;
  border-radius: 12px;
  font-size: 16px;
  font-weight: 600;
  color: white;
  transition: all 0.3s;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
}

.register-btn:hover {
  transform: translateY(-2px);
  box-shadow: 0 10px 25px rgba(102, 126, 234, 0.4);
}

.btn-icon {
  font-size: 18px;
}

.card-footer {
  text-align: center;
  margin-top: 25px;
  padding-top: 25px;
  border-top: 1px solid #eee;
}

.login-hint {
  font-size: 14px;
  color: #666;
}

.login-link {
  color: #667eea;
  text-decoration: none;
  font-weight: 600;
}

.login-link:hover {
  text-decoration: underline;
}

.password-toggle {
  position: absolute;
  right: 15px;
  top: 50%;
  transform: translateY(-50%);
  color: #999;
  font-size: 18px;
  cursor: pointer;
  z-index: 10;
  display: flex;
  align-items: center;
  justify-content: center;
}

.password-toggle:hover {
  color: #667eea;
}

.password-toggle svg {
  width: 18px;
  height: 18px;
}
</style>
