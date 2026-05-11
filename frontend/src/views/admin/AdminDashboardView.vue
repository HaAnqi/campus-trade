<template>
  <div class="ct-page">
    <el-row :gutter="16">
      <el-col :xs="24" :sm="12" :md="6">
        <el-card shadow="hover"
          ><div class="k">用户总数</div>
          <div class="v">—</div></el-card
        >
      </el-col>
      <el-col :xs="24" :sm="12" :md="6">
        <el-card shadow="hover"
          ><div class="k">待审核商品</div>
          <div class="v">—</div></el-card
        >
      </el-col>
      <el-col :xs="24" :sm="12" :md="6">
        <el-card shadow="hover"
          ><div class="k">待处理订单</div>
          <div class="v">—</div></el-card
        >
      </el-col>
      <el-col :xs="24" :sm="12" :md="6">
        <el-card shadow="hover"
          ><div class="k">商品总数</div>
          <div class="v">—</div></el-card
        >
      </el-col>
    </el-row>
    <el-alert
      class="mt"
      title="管理端页面（用户/审核/分类/订单/公告/轮播）将在前台联调稳定后分批实现。"
      type="info"
      :closable="false"
    />
  </div>
</template>

<style scoped>
.k {
  font-size: 12px;
  color: #909399;
}

.v {
  margin-top: 8px;
  font-size: 22px;
  font-weight: 600;
}

.mt {
  margin-top: 16px;
}
</style>
