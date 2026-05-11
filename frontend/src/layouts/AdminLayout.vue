<script setup lang="ts">
import { RouterView, useRouter } from 'vue-router'
import { DataAnalysis } from '@element-plus/icons-vue'

const router = useRouter()
</script>

<template>
  <el-container class="admin">
    <el-header class="admin-header">
      <div class="left">
        <el-icon class="icon"><DataAnalysis /></el-icon>
        <span>管理后台</span>
      </div>
      <el-button link type="primary" @click="router.push({ name: 'home' })">返回前台</el-button>
    </el-header>
    <el-main>
      <RouterView />
    </el-main>
  </el-container>
</template>

<style scoped>
.admin {
  min-height: 100%;
}

.admin-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  background: #001529;
  color: #fff;
}

.left {
  display: flex;
  align-items: center;
  gap: 8px;
  font-weight: 600;
}

.icon {
  font-size: 20px;
}
</style>
