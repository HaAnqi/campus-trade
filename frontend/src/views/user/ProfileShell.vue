<script setup lang="ts">
import { computed } from 'vue'
import { RouterView, useRoute } from 'vue-router'

const route = useRoute()

const active = computed(() => route.name as string)
const isMessages = computed(() => route.name === 'profile-messages')
</script>

<template>
  <div class="ct-page" :class="{ 'profile-messages-layout': isMessages }">
    <el-row v-if="!isMessages" :gutter="16">
      <el-col :span="6">
        <el-card shadow="never">
          <el-menu :default-active="active" router>
            <el-menu-item index="profile" :route="{ name: 'profile' }">个人信息</el-menu-item>
            <el-menu-item index="profile-messages" :route="{ name: 'profile-messages' }">
              我的私信
            </el-menu-item>
            <el-menu-item index="profile-password" :route="{ name: 'profile-password' }">
              修改密码
            </el-menu-item>
            <el-menu-item index="profile-favorites" :route="{ name: 'profile-favorites' }">
              我的收藏
            </el-menu-item>
            <el-menu-item index="profile-products" :route="{ name: 'profile-products' }">
              我发布的商品
            </el-menu-item>
            <el-menu-item index="orders" :route="{ name: 'orders' }">我的订单</el-menu-item>
            <el-menu-item index="support-feedback" :route="{ name: 'support-feedback' }">
              反馈申诉
            </el-menu-item>
          </el-menu>
        </el-card>
      </el-col>
      <el-col :span="18">
        <RouterView />
      </el-col>
    </el-row>
    <RouterView v-else />
  </div>
</template>

<style scoped>
.profile-messages-layout {
  padding: 0;
}
</style>
