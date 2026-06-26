<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Upload, Picture, ArrowLeft } from '@element-plus/icons-vue'
import { createWantedPost } from '@/api/wanted'
import { getCategories, campusOptions } from '@/api/products'
import { uploadImage } from '@/api/upload'
import { resolveMediaUrl } from '@/utils/media'

const router = useRouter()
const loading = ref(false)
const uploadLoading = ref(false)
const categories = ref<{ categoryId: number; name: string }[]>([])
const form = ref({
  title: '',
  description: '',
  campus: '天津大学卫津路校区',
  categoryId: undefined as number | undefined,
  budgetMin: undefined as number | undefined,
  budgetMax: undefined as number | undefined,
  imageUrl: '' as string,
  preferredTradeLocation: '',
})

onMounted(async () => {
  categories.value = await getCategories()
})

async function handleImageUpload(file: File) {
  if (!file.type.startsWith('image/')) {
    ElMessage.warning('请选择图片文件')
    return
  }
  uploadLoading.value = true
  try {
    const formData = new FormData()
    formData.append('file', file)
    const result = await uploadImage(formData)
    form.value.imageUrl = result.url
    ElMessage.success('参考图已上传')
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '上传失败')
  } finally {
    uploadLoading.value = false
  }
}

function removeImage() {
  form.value.imageUrl = ''
}

async function submit() {
  if (!form.value.title.trim() || !form.value.description.trim()) {
    ElMessage.warning('请填写标题和描述')
    return
  }
  if (
    form.value.budgetMin != null &&
    form.value.budgetMax != null &&
    form.value.budgetMin > form.value.budgetMax
  ) {
    ElMessage.info('已自动调整预算区间顺序')
    const tmp = form.value.budgetMin
    form.value.budgetMin = form.value.budgetMax
    form.value.budgetMax = tmp
  }
  if (!localStorage.getItem('access_token')) {
    ElMessage.warning('请先登录后再发布求购')
    router.push({ name: 'login', query: { redirect: '/wanted/create' } })
    return
  }
  loading.value = true
  try {
    const res = await createWantedPost({
      title: form.value.title.trim(),
      description: form.value.description.trim(),
      campus: form.value.campus,
      categoryId: form.value.categoryId,
      budgetMin: form.value.budgetMin,
      budgetMax: form.value.budgetMax,
      imageUrl: form.value.imageUrl || undefined,
      preferredTradeLocation: form.value.preferredTradeLocation || undefined,
    })
    const postId = res.wantedPostId
    if (!postId) {
      throw new Error('发布成功但未返回求购编号，请刷新求购列表查看')
    }
    ElMessage.success('求购发布成功')
    router.push({ name: 'wanted-detail', params: { id: String(postId) } })
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '发布失败')
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="ct-page wanted-create-page">
    <el-card shadow="never" class="form-card">
      <div class="page-head">
        <el-button link :icon="ArrowLeft" @click="router.back()">返回</el-button>
        <div>
          <h2>发布求购</h2>
          <p>说明你想买的物品，卖家可应标报价</p>
        </div>
      </div>

      <el-form label-width="96px" class="wanted-form">
        <el-form-item label="标题" required>
          <el-input v-model="form.title" maxlength="100" show-word-limit placeholder="如：高等数学第七版上下册" />
        </el-form-item>

        <el-form-item label="校区" required>
          <el-select v-model="form.campus" style="width: 100%">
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

        <el-form-item label="分类">
          <el-select v-model="form.categoryId" clearable placeholder="可选，便于匹配" style="width: 100%">
            <el-option v-for="c in categories" :key="c.categoryId" :label="c.name" :value="c.categoryId" />
          </el-select>
        </el-form-item>

        <el-form-item label="预算区间">
          <div class="budget-range">
            <el-input-number
              v-model="form.budgetMin"
              :min="0"
              :precision="2"
              placeholder="最低"
              controls-position="right"
            />
            <span class="range-sep">至</span>
            <el-input-number
              v-model="form.budgetMax"
              :min="0"
              :precision="2"
              placeholder="最高"
              controls-position="right"
            />
            <span class="range-tip">可选，留空表示面议</span>
          </div>
        </el-form-item>

        <el-form-item label="描述" required>
          <el-input
            v-model="form.description"
            type="textarea"
            :rows="5"
            placeholder="详细说明需求、成色要求、ISBN 等，便于卖家判断"
          />
        </el-form-item>

        <el-form-item label="参考图片">
          <div class="image-section">
            <p class="image-tip">可选：上传书籍封面、型号截图等，帮助卖家识别（不上传也可以）</p>
            <div v-if="form.imageUrl" class="preview-wrap">
              <img :src="resolveMediaUrl(form.imageUrl)" alt="参考图" class="preview-img" />
              <el-button size="small" type="danger" plain @click="removeImage">移除</el-button>
            </div>
            <el-upload
              v-else
              :auto-upload="false"
              :show-file-list="false"
              accept="image/*"
              :on-change="(f: any) => f.raw && handleImageUpload(f.raw)"
            >
              <div class="upload-box">
                <el-icon :size="28"><Picture /></el-icon>
                <span>{{ uploadLoading ? '上传中…' : '点击上传参考图' }}</span>
                <small>支持 JPG / PNG，最大 5MB</small>
              </div>
            </el-upload>
          </div>
        </el-form-item>

        <el-form-item>
          <el-button type="primary" size="large" :loading="loading || uploadLoading" @click="submit">
            <el-icon><Upload /></el-icon>
            发布求购
          </el-button>
          <el-button size="large" @click="router.back()">取消</el-button>
        </el-form-item>
      </el-form>
    </el-card>
  </div>
</template>

<style scoped>
.wanted-create-page {
  max-width: 760px;
  margin: 0 auto;
}
.form-card {
  border-radius: 16px;
  border: 1px solid rgba(139, 92, 246, 0.12);
  background: linear-gradient(180deg, #fff 0%, #fafbff 100%);
}
.page-head {
  display: flex;
  align-items: flex-start;
  gap: 8px;
  margin-bottom: 24px;
  padding-bottom: 16px;
  border-bottom: 1px solid #f1f5f9;
}
.page-head h2 {
  margin: 0 0 4px;
  font-size: 22px;
  color: #1e293b;
}
.page-head p {
  margin: 0;
  font-size: 13px;
  color: #64748b;
}
.wanted-form {
  max-width: 100%;
}
.budget-range {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 10px;
  width: 100%;
}
.range-sep {
  color: #94a3b8;
  font-size: 13px;
}
.range-tip {
  font-size: 12px;
  color: #94a3b8;
}
.image-section {
  width: 100%;
}
.image-tip {
  margin: 0 0 12px;
  font-size: 12px;
  color: #64748b;
}
.preview-wrap {
  display: flex;
  align-items: flex-end;
  gap: 12px;
}
.preview-img {
  width: 140px;
  height: 140px;
  object-fit: cover;
  border-radius: 12px;
  border: 1px solid #e2e8f0;
}
.upload-box {
  width: 160px;
  height: 160px;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 8px;
  border: 2px dashed #cbd5e1;
  border-radius: 14px;
  color: #64748b;
  cursor: pointer;
  transition: border-color 0.2s, color 0.2s;
}
.upload-box:hover {
  border-color: #818cf8;
  color: #6366f1;
}
.upload-box small {
  font-size: 11px;
  color: #94a3b8;
}
</style>
