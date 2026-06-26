<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Upload, Star, Check, Close } from '@element-plus/icons-vue'
import { createProduct, getCategories, campusOptions } from '@/api/products'
import { uploadImage, analyzeImage, generateDescriptionFromImage } from '@/api/upload'
import { resolveMediaUrl } from '@/utils/media'

const router = useRouter()

const form = ref({
  title: '',
  description: '',
  price: 0,
  quantity: 1,
  categoryId: undefined as number | undefined,
  condition: undefined as string | undefined,
  campus: '天津大学卫津路校区',
  preferredTradeLocation: '',
})

const categories = ref<{ categoryId: number; name: string }[]>([])
const loading = ref(false)
const imageUrls = ref<string[]>([])
const uploadLoading = ref(false)
const aiAnalyzing = ref(false)
const aiGenerating = ref(false)

interface AiImageResult {
  url: string
  approved: boolean
  tags: string[]
}

const aiResults = ref<AiImageResult[]>([])

const conditions = [
  { label: '全新', value: '全新' },
  { label: '几乎全新', value: '几乎全新' },
  { label: '轻微使用', value: '轻微使用' },
  { label: '使用已久', value: '使用已久' },
  { label: '可接受', value: '可接受' },
]

function getAiContext() {
  const category = categories.value.find((c) => c.categoryId === form.value.categoryId)
  return {
    title: form.value.title || undefined,
    categoryName: category?.name,
    condition: form.value.condition || undefined,
    price: form.value.price > 0 ? form.value.price : undefined,
  }
}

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

    aiAnalyzing.value = true
    try {
      const analysis = await analyzeImage(result.url, getAiContext())
      aiResults.value.push({
        url: result.url,
        approved: analysis.approved,
        tags: analysis.tags,
      })
      if (analysis.approved) {
        ElMessage.success('图片 AI 审核通过')
      } else {
        ElMessage.warning(analysis.message || '图片需人工复核')
      }
      if (!form.value.description && analysis.generatedDescription) {
        form.value.description = analysis.generatedDescription
      }
    } finally {
      aiAnalyzing.value = false
    }
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '图片上传失败')
  } finally {
    uploadLoading.value = false
  }
}

function removeImage(index: number) {
  const url = imageUrls.value[index]
  imageUrls.value.splice(index, 1)
  aiResults.value = aiResults.value.filter((r) => r.url !== url)
}

async function handleAiGenerateDescription() {
  aiGenerating.value = true
  try {
    if (imageUrls.value.length > 0) {
      const desc = await generateDescriptionFromImage(imageUrls.value[0]!, getAiContext())
      if (desc) {
        form.value.description = desc
        ElMessage.success('AI 已生成描述')
        return
      }
    }
    const ctx = getAiContext()
    const parts: string[] = []
    if (ctx.title) parts.push(`出售二手「${ctx.title}」`)
    if (ctx.categoryName) parts.push(`分类：${ctx.categoryName}`)
    if (ctx.condition) parts.push(`成色：${ctx.condition}`)
    if (ctx.price) parts.push(`标价 ¥${ctx.price.toFixed(2)}`)
    if (form.value.campus) parts.push(`校区：${form.value.campus}`)
    if (form.value.preferredTradeLocation) parts.push(`倾向交易地点：${form.value.preferredTradeLocation}`)
    parts.push('校内面交，欢迎私信了解详情')
    form.value.description = parts.join('，') + '。'
    ElMessage.success('AI 已生成描述')
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : 'AI 生成失败')
  } finally {
    aiGenerating.value = false
  }
}

function getAiResult(url: string) {
  return aiResults.value.find((r) => r.url === url)
}

async function submit() {
  if (!form.value.title || !form.value.description || !form.value.categoryId || !form.value.campus) {
    ElMessage.warning('请填写标题、描述、分类并选择校区')
    return
  }
  if (imageUrls.value.length === 0) {
    ElMessage.warning('请至少上传一张商品图片')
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
      campus: form.value.campus,
      preferredTradeLocation: form.value.preferredTradeLocation || undefined,
      condition: form.value.condition,
      imageUrls: imageUrls.value,
    })
    ElMessage.success('商品发布成功，已上架展示')
    await router.push('/')
    form.value = {
      title: '',
      description: '',
      price: 0,
      quantity: 1,
      categoryId: undefined,
      condition: undefined,
      campus: '天津大学卫津路校区',
      preferredTradeLocation: '',
    }
    imageUrls.value = []
    aiResults.value = []
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '发布失败')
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
      <p class="hint">建议先填写标题、分类和新旧程度，再上传图片或点击 AI 生成描述，内容会更贴合商品。</p>
      <el-form label-width="100px" style="max-width: 720px">
        <el-form-item label="标题">
          <el-input v-model="form.title" maxlength="100" show-word-limit placeholder="请输入商品标题" />
        </el-form-item>
        <el-form-item label="分类">
          <el-select v-model="form.categoryId" placeholder="选择分类" filterable style="width: 100%">
            <el-option
              v-for="c in categories"
              :key="c.categoryId"
              :label="c.name"
              :value="c.categoryId"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="新旧程度">
          <el-select v-model="form.condition" placeholder="选择新旧程度" clearable style="width: 100%">
            <el-option v-for="c in conditions" :key="c.value" :label="c.label" :value="c.value" />
          </el-select>
        </el-form-item>
        <el-form-item label="发布校区" required>
          <el-select v-model="form.campus" placeholder="选择校区" style="width: 100%">
            <el-option v-for="c in campusOptions" :key="c.value" :label="c.label" :value="c.value" />
          </el-select>
        </el-form-item>
        <el-form-item label="倾向交易地点">
          <el-input
            v-model="form.preferredTradeLocation"
            maxlength="64"
            show-word-limit
            placeholder="如：学五食堂门口、图书馆、宿舍区（可选）"
          />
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
            placeholder="请详细描述商品信息"
          />
          <div class="ai-actions">
            <el-button
              size="small"
              type="primary"
              plain
              :loading="aiGenerating"
              @click="handleAiGenerateDescription"
            >
              <el-icon><Star /></el-icon>
              AI 一键描述
            </el-button>
            <span v-if="aiAnalyzing" class="ai-hint">AI 正在审核图片...</span>
          </div>
        </el-form-item>
        <el-form-item label="图片">
          <div class="image-grid">
            <div v-for="(url, index) in imageUrls" :key="url" class="image-item">
              <img :src="resolveMediaUrl(url)" alt="商品图片" />
              <div
                v-if="getAiResult(url)"
                :class="['ai-badge', getAiResult(url)!.approved ? 'pass' : 'fail']"
              >
                <el-icon><Check v-if="getAiResult(url)!.approved" /><Close v-else /></el-icon>
                {{ getAiResult(url)!.approved ? 'AI审核通过' : '需人工审核' }}
              </div>
              <button type="button" class="remove-btn" @click="removeImage(index)">×</button>
            </div>
            <el-upload
              v-if="imageUrls.length < 6"
              :action="''"
              :auto-upload="false"
              :show-file-list="false"
              :on-change="(file: any) => handleImageUpload(file.raw)"
            >
              <div class="upload-trigger">
                <el-icon><Upload /></el-icon>
                <span>上传图片</span>
              </div>
            </el-upload>
          </div>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :loading="loading || uploadLoading" @click="submit">
            发布商品
          </el-button>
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
  font-size: 13px;
}

.ai-actions {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-top: 8px;
}

.ai-hint {
  font-size: 12px;
  color: #909399;
}

.image-grid {
  display: flex;
  flex-wrap: wrap;
  gap: 12px;
}

.image-item {
  position: relative;
  width: 120px;
  height: 120px;
  border-radius: 8px;
  overflow: hidden;
  border: 1px solid #ebeef5;
}

.image-item img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.ai-badge {
  position: absolute;
  left: 0;
  right: 0;
  bottom: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 4px;
  padding: 4px;
  font-size: 11px;
  color: #fff;
}

.ai-badge.pass {
  background: rgba(16, 185, 129, 0.85);
}

.ai-badge.fail {
  background: rgba(239, 68, 68, 0.85);
}

.remove-btn {
  position: absolute;
  top: 4px;
  right: 4px;
  width: 22px;
  height: 22px;
  border: none;
  border-radius: 50%;
  background: rgba(0, 0, 0, 0.5);
  color: #fff;
  cursor: pointer;
  line-height: 1;
}

.upload-trigger {
  width: 120px;
  height: 120px;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 8px;
  border: 1px dashed #dcdfe6;
  border-radius: 8px;
  color: #909399;
  cursor: pointer;
}

.upload-trigger:hover {
  border-color: #409eff;
  color: #409eff;
}
</style>
