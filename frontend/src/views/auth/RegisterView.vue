<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'

const router = useRouter()

const form = ref({
  username: '',
  password: '',
  studentId: '',
})

const loading = ref(false)

async function onSubmit() {
  if (!form.value.username || !form.value.password || !form.value.studentId) {
    ElMessage.warning('请填写用户名、密码与学号（PRD 必填）')
    return
  }
  loading.value = true
  try {
    // TODO: POST /api/auth/register
    ElMessage.success('注册成功（占位，待接后端）')
    router.replace({ name: 'login' })
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="wrap">
    <el-card class="card" shadow="hover">
      <h1 class="title">用户注册</h1>
      <p class="sub">注册后除用户名登录外，也可使用<strong>学号 + 密码</strong>登录。</p>
      <el-form label-position="top" @submit.prevent="onSubmit">
        <el-form-item label="用户名">
          <el-input v-model="form.username" autocomplete="username" />
        </el-form-item>
        <el-form-item label="学号（唯一）">
          <el-input
            v-model="form.studentId"
            placeholder="例如 3024209123"
            maxlength="20"
            autocomplete="off"
          />
        </el-form-item>
        <el-form-item label="密码">
          <el-input
            v-model="form.password"
            type="password"
            show-password
            autocomplete="new-password"
          />
        </el-form-item>
        <el-button type="primary" class="full" :loading="loading" native-type="submit"
          >注册</el-button
        >
        <div class="extra">
          已有账号？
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
  width: 400px;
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
