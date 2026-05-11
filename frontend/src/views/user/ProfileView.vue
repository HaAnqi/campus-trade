<script setup lang="ts">
import { useRouter } from 'vue-router'

const router = useRouter()
</script>

<template>
  <div class="ct-page">
    <el-row :gutter="16">
      <el-col :span="6">
        <el-card shadow="never">
          <el-menu default-active="info">
            <el-menu-item index="info">个人信息</el-menu-item>
            <el-menu-item index="my-products" @click="router.push({ name: 'products' })">
              我的发布（占位跳转）
            </el-menu-item>
            <el-menu-item index="fav" @click="router.push({ name: 'products' })">
              我的收藏（占位）
            </el-menu-item>
          </el-menu>
        </el-card>
      </el-col>
      <el-col :span="18">
        <el-card shadow="never">
          <h2 class="title">个人信息</h2>
          <el-descriptions :column="1" border>
            <el-descriptions-item label="用户名">待接 /api/users/me</el-descriptions-item>
            <el-descriptions-item label="学号">—</el-descriptions-item>
            <el-descriptions-item label="邮箱">可后续补充（PRD）</el-descriptions-item>
            <el-descriptions-item label="手机">可后续补充（PRD）</el-descriptions-item>
            <el-descriptions-item label="信用分">扩展评价模块</el-descriptions-item>
          </el-descriptions>
          <div class="mt">
            <el-button type="primary" disabled>修改密码（待接 API）</el-button>
          </div>
        </el-card>
      </el-col>
    </el-row>
  </div>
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
