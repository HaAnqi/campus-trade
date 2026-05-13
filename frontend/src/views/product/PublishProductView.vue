<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Upload } from '@element-plus/icons-vue'
import { createProduct, getCategories } from '@/api/products'
import { uploadImage } from '@/api/upload'

const form = ref({
  title: '',
  description: '',
  price: 0,
  quantity: 1,
  categoryId: undefined as number | undefined,
  condition: undefined as string | undefined,
})

const categories = ref<{ categoryId: number; name: string }[]>([])
const loading = ref(false)
const imageUrls = ref<string[]>([])
const uploadLoading = ref(false)

const conditions = [
  { label: '全新', value: '全新' },
  { label: '几乎全新', value: '几乎全新' },
  { label: '轻微使用', value: '轻微使用' },
  { label: '使用已久', value: '使用已久' },
  { label: '可接受', value: '可接受' },
]

async function loadCategories() {
  try {
    categories.value = await getCategories()
  } catch (err) {
    console.error('加载分类失败', err)
  }
}

async function handleImageUpload(file: File) {
  uploadLoading.value = true
  try {
    const formData = new FormData()
    formData.append('file', file)
    const result = await uploadImage(formData)
    imageUrls.value.push(result.url)
    ElMessage.success('图片上传成功')
  } catch (err: any) {
    ElMessage.error(err.message || '图片上传失败')
  } finally {
    uploadLoading.value = false
  }
}

async function submit() {
  if (!form.value.title || !form.value.description || !form.value.categoryId) {
    ElMessage.warning('请填写标题、描述并选择分类')
    return
  }
  loading.value = true
  try {
    await createProduct({
      categoryId: form.value.categoryId,
      title: form.value.title,
      description: form.value.description,
      price: form.value.price,
      quantity: form.value.quantity,
      condition: form.value.condition,
      imageUrls: imageUrls.value,
    })
    ElMessage.success('商品发布成功，等待审核')
    form.value = {
      title: '',
      description: '',
      price: 0,
      quantity: 1,
      categoryId: undefined,
      condition: undefined,
    }
    imageUrls.value = []
  } catch (err: any) {
    ElMessage.error(err.message || '发布失败')
  } finally {
    loading.value = false
  }
}

onMounted(loadCategories)
</script>

<template>
  <div class="ct-page">
    <el-card shadow="never">
      <h2 class="title">发布商品</h2>
      <p class="hint">提交后商品状态为「待审核」，审核通过后即可上架展示。</p>
      <el-form label-width="100px" style="max-width: 640px">
        <el-form-item label="标题">
          <el-input v-model="form.title" maxlength="100" show-word-limit placeholder="请输入商品标题" />
        </el-form-item>
        <el-form-item label="分类">
          <el-select
            v-model="form.categoryId"
            placeholder="选择分类"
            filterable
            style="width: 100%"
          >
            <el-option
              v-for="c in categories"
              :key="c.categoryId"
              :label="c.name"
              :value="c.categoryId"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="新旧程度">
          <el-select
            v-model="form.condition"
            placeholder="选择新旧程度"
            clearable
            style="width: 100%"
          >
            <el-option
              v-for="c in conditions"
              :key="c.value"
              :label="c.label"
              :value="c.value"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="价格">
          <el-input-number v-model="form.price" :min="0" :precision="2" :step="1" />
        </el-form-item>
        <el-form-item label="数量">
          <el-input-number v-model="form.quantity" :min="1" />
        </el-form-item>
        <el-form-item label="描述">
          <el-input
            v-model="form.description"
            type="textarea"
            :rows="6"
            placeholder="请详细描述商品的品牌、型号、使用情况等信息"
          />
        </el-form-item>
        <el-form-item label="图片">
          <el-upload
            :action="''"
            :auto-upload="false"
            :on-change="(file: any) => handleImageUpload(file.raw)"
            list-type="picture-card"
            :limit="6"
            :file-list="imageUrls.map((url, index) => ({
              uid: index.toString(),
              name: `图片${index + 1}`,
              status: 'success',
              url: url,
            }))"
          >
            <div v-if="imageUrls.length < 6">
              <Upload class="el-icon-upload" />
              <div class="el-upload__text">上传图片</div>
            </div>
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
