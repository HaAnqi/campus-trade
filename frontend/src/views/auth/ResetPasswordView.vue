<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import * as authApi from '@/api/auth'

const route = useRoute()
const router = useRouter()

const token = ref(typeof route.query.token === 'string' ? route.query.token : '')

watch(
  () => route.query.token,
  (t) => {
    token.value = typeof t === 'string' ? t : ''
  },
)

const hasToken = computed(() => token.value.trim().length > 0)

const form = ref({
  newPassword: '',
  confirmPassword: '',
})

const loading = ref(false)

async function onSubmit() {
  if (!hasToken.value) {
    ElMessage.warning('请从邮箱中的链接进入本页，或手动粘贴重置令牌')
    return
  }
  if (!form.value.newPassword) {
    ElMessage.warning('请填写新密码')
    return
  }
  if (form.value.newPassword !== form.value.confirmPassword) {
    ElMessage.warning('两次输入的密码不一致')
    return
  }
  loading.value = true
  try {
    await authApi.resetPassword({
      token: token.value.trim(),
      newPassword: form.value.newPassword,
    })
    ElMessage.success('密码已重置，请使用新密码登录（Mock / 待接 POST /api/auth/reset-password）')
    router.replace({ name: 'login' })
  } catch (e) {
    ElMessage.error(e instanceof Error ? e.message : '重置失败')
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="wrap">
    <el-card class="card" shadow="hover">
      <h1 class="title">重置密码</h1>
      <p class="sub">通过邮件链接携带的 token 完成设置。开发阶段可将 token 粘贴在下方。</p>
      <el-form label-position="top" @submit.prevent="onSubmit">
        <el-form-item label="重置令牌 (token)">
          <el-input
            v-model="token"
            type="textarea"
            :rows="2"
            placeholder="来自邮件查询参数 ?token=..."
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
        <el-button type="primary" class="full" :loading="loading" native-type="submit">
          确认重置
        </el-button>
        <div class="extra">
          <router-link :to="{ name: 'forgot-password' }">返回找回密码</router-link>
          <span class="sep">|</span>
          <router-link :to="{ name: 'login' }">去登录</router-link>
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
