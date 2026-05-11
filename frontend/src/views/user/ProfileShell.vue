<script setup lang="ts">
import { computed } from 'vue'
import { RouterView, useRoute, useRouter } from 'vue-router'

const route = useRoute()
const router = useRouter()

const active = computed(() => route.name as string)
</script>

<template>
  <div class="ct-page">
    <el-row :gutter="16">
      <el-col :span="6">
        <el-card shadow="never">
          <el-menu :default-active="active" router>
            <el-menu-item index="profile" :route="{ name: 'profile' }">个人信息</el-menu-item>
            <el-menu-item index="profile-password" :route="{ name: 'profile-password' }">
              修改密码
            </el-menu-item>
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
        <RouterView />
      </el-col>
    </el-row>
  </div>
</template>
