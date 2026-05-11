<script setup lang="ts">
import { useRouter } from 'vue-router'

const router = useRouter()
</script>

<template>
  <div class="wrap">
    <el-result icon="warning" title="页面不存在" sub-title="请检查链接是否正确">
      <template #extra>
        <el-button type="primary" @click="router.push({ name: 'home' })">回首页</el-button>
      </template>
    </el-result>
  </div>
</template>

<style scoped>
.wrap {
  padding: 48px 16px;
}
</style>
