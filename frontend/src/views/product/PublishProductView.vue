<script setup lang="ts">
import { ref } from 'vue'
import { ElMessage } from 'element-plus'

const form = ref({
  title: '',
  description: '',
  price: 0,
  quantity: 1,
  categoryId: undefined as number | undefined,
})

const loading = ref(false)

async function submit() {
  if (!form.value.title || !form.value.description || !form.value.categoryId) {
    ElMessage.warning('请填写标题、描述并选择分类')
    return
  }
  loading.value = true
  try {
    // TODO: POST /api/products，状态应为「待审核」
    ElMessage.success('已提交（占位，待接后端）')
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="ct-page">
    <el-card shadow="never">
      <h2 class="title">发布商品</h2>
      <p class="hint">提交后商品状态为「待审核」（见 PRD 3.2）。</p>
      <el-form label-width="100px" style="max-width: 640px">
        <el-form-item label="标题">
          <el-input v-model="form.title" maxlength="100" show-word-limit />
        </el-form-item>
        <el-form-item label="分类">
          <el-select
            v-model="form.categoryId"
            placeholder="选择一级分类"
            filterable
            style="width: 100%"
          >
            <el-option :value="1" label="教材图书（示例）" />
            <el-option :value="2" label="数码电子（示例）" />
          </el-select>
        </el-form-item>
        <el-form-item label="价格">
          <el-input-number v-model="form.price" :min="0" :precision="2" />
        </el-form-item>
        <el-form-item label="数量">
          <el-input-number v-model="form.quantity" :min="1" />
        </el-form-item>
        <el-form-item label="描述">
          <el-input v-model="form.description" type="textarea" :rows="6" />
        </el-form-item>
        <el-form-item label="图片">
          <el-upload disabled list-type="picture-card" :limit="6">
            <span class="upload-tip">上传组件待接后端存储策略</span>
          </el-upload>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :loading="loading" @click="submit">提交审核</el-button>
        </el-form-item>
      </el-form>
    </el-card>
  </div>
</template>

<style scoped>
.title {
  margin: 0 0 8px;
  font-size: 18px;
}

.hint {
  margin: 0 0 16px;
  color: #909399;
  font-size: 12px;
}

.upload-tip {
  font-size: 12px;
  color: #909399;
}
</style>
