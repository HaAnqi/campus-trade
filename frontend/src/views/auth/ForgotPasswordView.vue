<script setup lang="ts">
import { ref } from 'vue'
import { ElMessage } from 'element-plus'
import * as authApi from '@/api/auth'

const form = ref({
  studentId: '',
  email: '',
})

const loading = ref(false)

async function onSubmit() {
  if (!form.value.studentId.trim()) {
    ElMessage.warning('请输入学号')
    return
  }
  if (!form.value.email.trim()) {
    ElMessage.warning('请输入绑定邮箱，用于接收重置指引')
    return
  }
  const emailOk = /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.value.email.trim())
  if (!emailOk) {
    ElMessage.warning('邮箱格式不正确')
    return
  }
  loading.value = true
  try {
    await authApi.forgotPassword({
      studentId: form.value.studentId.trim(),
      email: form.value.email.trim(),
    })
    ElMessage.success(
      '若学号与邮箱匹配，系统将发送重置邮件（Mock 模式下直接提示成功，待接 POST /api/auth/forgot-password）',
    )
  } catch (e) {
    ElMessage.error(e instanceof Error ? e.message : '提交失败')
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="wrap">
    <el-card class="card" shadow="hover">
      <h1 class="title">找回密码</h1>
      <p class="sub">
        请输入<strong>学号</strong>与账号已绑定的<strong>邮箱</strong>。后端校验通过后发送重置链接（需在个人中心先补充邮箱，见
        PRD）。
      </p>
      <el-form label-position="top" @submit.prevent="onSubmit">
        <el-form-item label="学号">
          <el-input
            v-model="form.studentId"
            placeholder="例如 2024000000"
            maxlength="20"
            clearable
          />
        </el-form-item>
        <el-form-item label="绑定邮箱">
          <el-input v-model="form.email" type="email" placeholder="name@example.com" clearable />
        </el-form-item>
        <el-button type="primary" class="full" :loading="loading" native-type="submit">
          提交申请
        </el-button>
        <div class="extra">
          <router-link :to="{ name: 'reset-password' }">已有邮件中的重置链接？</router-link>
          <span class="sep">|</span>
          <router-link :to="{ name: 'login' }">返回登录</router-link>
        </div>
      </el-form>
    </el-card>
  </div>
</template>

<style scoped>
.wrap {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 24px;
  background: var(--ct-bg, #f5f5f5);
}

.card {
  width: 440px;
  max-width: 100%;
}

.title {
  margin: 0 0 8px;
  font-size: 20px;
  text-align: center;
}

.sub {
  margin: 0 0 16px;
  font-size: 12px;
  color: #606266;
  line-height: 1.6;
}

.full {
  width: 100%;
}

.extra {
  margin-top: 14px;
  text-align: center;
  font-size: 12px;
  color: #909399;
}

.sep {
  margin: 0 8px;
  color: #dcdfe6;
}
</style>
