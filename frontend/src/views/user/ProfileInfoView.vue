<script setup lang="ts">
import { computed } from 'vue'

const userJson = localStorage.getItem('auth_user')
const user = computed(() => {
  if (!userJson) return null
  try {
    return JSON.parse(userJson) as {
      username?: string
      studentId?: string
    }
  } catch {
    return null
  }
})
</script>

<template>
  <el-card shadow="never">
    <h2 class="title">个人信息</h2>
    <el-descriptions :column="1" border>
      <el-descriptions-item label="用户名">
        {{ user?.username ?? '待接 /api/users/me' }}
      </el-descriptions-item>
      <el-descriptions-item label="学号">
        {{ user?.studentId ?? '—' }}
      </el-descriptions-item>
      <el-descriptions-item label="邮箱">可后续补充（PRD）</el-descriptions-item>
      <el-descriptions-item label="手机">可后续补充（PRD）</el-descriptions-item>
      <el-descriptions-item label="信用分">扩展评价模块</el-descriptions-item>
    </el-descriptions>
    <div class="mt">
      <router-link :to="{ name: 'profile-password' }">
        <el-button type="primary" link>前往修改密码</el-button>
      </router-link>
    </div>
  </el-card>
</template>

<style scoped>
.title {
  margin: 0 0 16px;
  font-size: 18px;
}

.mt {
  margin-top: 16px;
}
</style>
