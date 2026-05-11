<script setup lang="ts">
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import * as authApi from '@/api/auth'

const router = useRouter()
const route = useRoute()

type LoginMode = 'username' | 'studentId'

const mode = ref<LoginMode>('username')
const form = ref({
  username: '',
  studentId: '',
  password: '',
})

const loading = ref(false)

async function onSubmit() {
  const pwd = form.value.password
  if (!pwd) {
    ElMessage.warning('请输入密码')
    return
  }
  if (mode.value === 'username' && !form.value.username.trim()) {
    ElMessage.warning('请输入用户名')
    return
  }
  if (mode.value === 'studentId' && !form.value.studentId.trim()) {
    ElMessage.warning('请输入学号')
    return
  }

  loading.value = true
  try {
    const body =
      mode.value === 'username'
        ? { username: form.value.username.trim(), password: pwd }
        : { studentId: form.value.studentId.trim(), password: pwd }

    const res = await authApi.login(body)
    localStorage.setItem('access_token', res.token)
    localStorage.setItem('auth_user', JSON.stringify(res.user))
    ElMessage.success('登录成功')
    const redirect = (route.query.redirect as string) || '/'
    router.replace(redirect)
  } catch (e) {
    ElMessage.error(e instanceof Error ? e.message : '登录失败')
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="wrap">
    <el-card class="card" shadow="hover">
      <h1 class="title">用户登录</h1>
      <el-radio-group v-model="mode" class="mode">
        <el-radio-button value="username">用户名</el-radio-button>
        <el-radio-button value="studentId">学号</el-radio-button>
      </el-radio-group>
      <el-form label-position="top" class="form" @submit.prevent="onSubmit">
        <el-form-item v-if="mode === 'username'" label="用户名">
          <el-input v-model="form.username" autocomplete="username" />
        </el-form-item>
        <el-form-item v-else label="学号">
          <el-input
            v-model="form.studentId"
            placeholder="例如 3024209123"
            maxlength="20"
            clearable
            autocomplete="username"
          />
        </el-form-item>
        <el-form-item label="密码">
          <el-input
            v-model="form.password"
            type="password"
            show-password
            autocomplete="current-password"
          />
        </el-form-item>
        <div class="row-links">
          <router-link :to="{ name: 'forgot-password' }">找回密码</router-link>
        </div>
        <el-button type="primary" class="full" :loading="loading" native-type="submit"
          >登录</el-button
        >
        <div class="extra">
          还没有账号？
          <router-link :to="{ name: 'register' }">去注册</router-link>
        </div>
        <p class="tip">登录后可在「个人中心 → 修改密码」更新密码。</p>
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
  width: 400px;
  max-width: 100%;
}

.title {
  margin: 0 0 12px;
  font-size: 20px;
  text-align: center;
}

.mode {
  display: flex;
  justify-content: center;
  margin-bottom: 8px;
}

.form {
  margin-top: 8px;
}

.row-links {
  display: flex;
  justify-content: flex-end;
  margin: -4px 0 12px;
  font-size: 13px;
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

.tip {
  margin: 12px 0 0;
  font-size: 12px;
  color: #909399;
  text-align: center;
  line-height: 1.5;
}
</style>
