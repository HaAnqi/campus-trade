<script setup lang="ts">
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'

const router = useRouter()
const route = useRoute()

const form = ref({
  username: '',
  password: '',
})

const loading = ref(false)

async function onSubmit() {
  if (!form.value.username || !form.value.password) {
    ElMessage.warning('请输入用户名和密码')
    return
  }
  loading.value = true
  try {
    // TODO: POST /api/auth/login
    localStorage.setItem('access_token', 'dev-placeholder-token')
    ElMessage.success('已登录（占位 Token，待接后端）')
    const redirect = (route.query.redirect as string) || '/'
    router.replace(redirect)
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="wrap">
    <el-card class="card" shadow="hover">
      <h1 class="title">用户登录</h1>
      <el-form label-position="top" @submit.prevent="onSubmit">
        <el-form-item label="用户名">
          <el-input v-model="form.username" autocomplete="username" />
        </el-form-item>
        <el-form-item label="密码">
          <el-input
            v-model="form.password"
            type="password"
            show-password
            autocomplete="current-password"
          />
        </el-form-item>
        <el-button type="primary" class="full" :loading="loading" native-type="submit"
          >登录</el-button
        >
        <div class="extra">
          还没有账号？
          <router-link :to="{ name: 'register' }">去注册</router-link>
        </div>
      </el-form>
    </el-card>
  </div>
</template>

<style scoped>
.wrap {
  min-height: calc(100vh - 56px - 48px);
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 24px;
}

.card {
  width: 400px;
  max-width: 100%;
}

.title {
  margin: 0 0 16px;
  font-size: 20px;
  text-align: center;
}

.full {
  width: 100%;
}

.extra {
  margin-top: 12px;
  text-align: center;
  font-size: 12px;
  color: #909399;
}
</style>
