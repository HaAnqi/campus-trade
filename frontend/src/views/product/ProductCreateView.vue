<script setup lang="ts">import { ref, reactive, computed } from 'vue';
import { Plus, Upload, Close, Star, Check } from '@element-plus/icons-vue';
import { createProduct } from '@/api/products';
import { uploadImage, analyzeImage, generateDescription } from '@/api/upload';
const form = reactive({
 title: '',
 description: '',
 price: '',
 category: '',
 condition: 'new',
 images: [] as string[]
});
const categories = [
 { value: 'electronics', label: '电子产品' },
 { value: 'books', label: '图书教材' },
 { value: 'clothing', label: '服饰鞋帽' },
 { value: 'daily', label: '生活用品' },
 { value: 'sports', label: '运动户外' },
 { value: 'beauty', label: '美妆护肤' },
 { value: 'food', label: '食品零食' },
 { value: 'other', label: '其他' }
];
const conditions = [
 { value: 'new', label: '全新' },
 { value: 'like_new', label: '几乎全新' },
 { value: 'good', label: '成色良好' },
 { value: 'fair', label: '一般' }
];
const loading = ref(false);
const uploading = ref(false);
const aiAnalyzing = ref(false);
const aiGenerating = ref(false);
const aiResults = ref<{
 imageUrl: string;
 objects: string[];
 confidence: number;
 safe: boolean;
}[]>([]);
const aiDescription = ref('');
const fileInput = ref<HTMLInputElement | null>(null);
const maxImages = 6;
const isFormValid = computed(() => {
 return form.title.trim() && form.description.trim() && form.price && form.images.length > 0;
});
async function handleFileSelect(event: Event) {
 const target = event.target as HTMLInputElement;
 const files = target.files;
 if (!files || files.length === 0)
 return;
 uploading.value = true;
 try {
 for (const file of Array.from(files)) {
 if (form.images.length >= maxImages)
 break;
 const formData = new FormData();
 formData.append('file', file);
 const response = await uploadImage(formData);
 if (response.url) {
 form.images.push(response.url);
 await analyzeImageResponse(response.url);
 }
 }
 }
 catch (error) {
 console.error('上传失败:', error);
 }
 finally {
 uploading.value = false;
 if (fileInput.value) {
 fileInput.value.value = '';
 }
 }
}
async function analyzeImageResponse(imageUrl: string) {
 aiAnalyzing.value = true;
 try {
 const result = await analyzeImage(imageUrl);
 aiResults.value.push({
 imageUrl,
 objects: result.objects || [],
 confidence: result.confidence || 0,
 safe: result.safe
 });
 }
 catch (error) {
 console.error('AI分析失败:', error);
 }
 finally {
 aiAnalyzing.value = false;
 }
}
async function handleAiGenerateDescription() {
 if (aiResults.value.length === 0)
 return;
 aiGenerating.value = true;
 try {
 const result = await generateDescription(form.title, aiResults.value);
 aiDescription.value = result.description;
 form.description = result.description;
 }
 catch (error) {
 console.error('AI生成描述失败:', error);
 }
 finally {
 aiGenerating.value = false;
 }
}
function removeImage(index: number) {
 form.images.splice(index, 1);
 aiResults.value.splice(index, 1);
}
async function handleSubmit() {
 if (!isFormValid.value)
 return;
 loading.value = true;
 try {
 const request = {
 title: form.title,
 description: form.description,
 price: parseFloat(form.price),
 categoryId: parseInt(form.category) || 0,
 quantity: 1,
 condition: form.condition,
 imageUrls: form.images
 };
 await createProduct(request);
 alert('发布成功！');
 form.title = '';
 form.description = '';
 form.price = '';
 form.category = '';
 form.condition = 'new';
 form.images = [];
 aiResults.value = [];
 aiDescription.value = '';
 }
 catch (error) {
 console.error('发布失败:', error);
 }
 finally {
 loading.value = false;
 }
}
</script>

<template>
  <div class="product-create-page">
    <div class="page-header">
      <h1 class="page-title">发布商品</h1>
      <p class="page-subtitle">分享你的闲置物品，让它们找到新的主人</p>
    </div>

    <div class="create-container">
      <div class="form-section">
        <div class="section-header">
          <h2 class="section-title">商品信息</h2>
          <div class="section-divider"></div>
        </div>

        <div class="form-row">
          <div class="form-group">
            <label class="form-label">商品标题 <span class="required">*</span></label>
            <div class="input-wrapper">
              <el-input
                v-model="form.title"
                placeholder="请输入商品标题"
                class="form-input"
              />
            </div>
          </div>
        </div>

        <div class="form-row">
          <div class="form-group">
            <label class="form-label">商品分类 <span class="required">*</span></label>
            <div class="input-wrapper">
              <el-select
                v-model="form.category"
                placeholder="请选择分类"
                class="form-select"
              >
                <el-option
                  v-for="cat in categories"
                  :key="cat.value"
                  :label="cat.label"
                  :value="cat.value"
                />
              </el-select>
            </div>
          </div>
          <div class="form-group">
            <label class="form-label">商品成色 <span class="required">*</span></label>
            <div class="input-wrapper">
              <el-select
                v-model="form.condition"
                placeholder="请选择成色"
                class="form-select"
              >
                <el-option
                  v-for="cond in conditions"
                  :key="cond.value"
                  :label="cond.label"
                  :value="cond.value"
                />
              </el-select>
            </div>
          </div>
        </div>

        <div class="form-row">
          <div class="form-group">
            <label class="form-label">商品价格 <span class="required">*</span></label>
            <div class="input-wrapper price-input">
              <span class="price-prefix">¥</span>
              <el-input
                v-model="form.price"
                type="number"
                placeholder="请输入价格"
                class="form-input"
              />
            </div>
          </div>
        </div>

        <div class="form-row">
          <div class="form-group">
            <label class="form-label">商品描述 <span class="required">*</span></label>
            <div class="input-wrapper">
              <el-textarea
                v-model="form.description"
                placeholder="详细描述商品的特点、使用情况等"
                :rows="4"
                class="form-textarea"
              />
            </div>
            <div class="ai-toolbar">
              <button
                v-if="aiResults.length > 0 && !aiGenerating"
                class="ai-btn"
                @click="handleAiGenerateDescription"
              >
                <Star class="ai-icon" />
                <span>AI生成描述</span>
              </button>
              <div v-if="aiGenerating" class="ai-loading">
                <el-spinner size="small" />
                AI正在生成...
              </div>
            </div>
          </div>
        </div>
      </div>

      <div class="image-section">
        <div class="section-header">
          <h2 class="section-title">商品图片</h2>
          <span class="image-count">{{ form.images.length }}/{{ maxImages }}</span>
          <div class="section-divider"></div>
        </div>

        <div class="upload-grid">
          <div
            v-for="(image, index) in form.images"
            :key="index"
            class="image-item"
          >
            <img :src="image" :alt="`商品图片${index + 1}`" class="preview-image" />
            <button class="remove-btn" @click="removeImage(index)">
              <Close class="remove-icon" />
            </button>
            <div v-if="aiResults[index]" class="ai-overlay">
              <div :class="['ai-badge', aiResults[index].safe ? 'safe' : 'unsafe']">
                <Check v-if="aiResults[index].safe" class="badge-icon" />
                <svg v-else class="badge-icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                <path d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z"/>
              </svg>
                {{ aiResults[index].safe ? '审核通过' : '需人工审核' }}
              </div>
            </div>
          </div>

          <div
            v-if="form.images.length < maxImages"
            class="upload-placeholder"
            @click="fileInput?.click()"
          >
            <input
              ref="fileInput"
              type="file"
              multiple
              accept="image/*"
              class="hidden-input"
              @change="handleFileSelect"
            />
            <div class="upload-icon-wrapper">
              <Plus class="upload-icon" />
            </div>
            <span class="upload-text">添加图片</span>
            <span class="upload-hint">支持 JPG、PNG 格式，最多{{ maxImages }}张</span>
          </div>
        </div>

        <div v-if="uploading" class="upload-progress">
          <el-spinner size="medium" />
          <span>正在上传...</span>
        </div>

        <div v-if="aiAnalyzing" class="analyze-progress">
          <Star class="analyze-icon" />
          <span>AI正在分析图片...</span>
        </div>
      </div>

      <div v-if="aiResults.length > 0" class="ai-analysis-section">
        <div class="section-header">
          <h2 class="section-title">AI 分析结果</h2>
          <Star class="ai-icon-title" />
          <div class="section-divider"></div>
        </div>

        <div class="analysis-list">
          <div
            v-for="(result, index) in aiResults"
            :key="index"
            class="analysis-item"
          >
            <img :src="result.imageUrl" :alt="`分析图片${index + 1}`" class="analysis-image" />
            <div class="analysis-content">
              <div class="analysis-header">
                <span class="analysis-label">图片 {{ index + 1 }}</span>
                <span :class="['analysis-status', result.safe ? 'safe' : 'warning']">
                  {{ result.safe ? '内容安全' : '内容待审核' }}
                </span>
              </div>
              <div class="analysis-objects">
                <span class="objects-label">识别到:</span>
                <div class="objects-tags">
                  <span
                    v-for="(obj, objIndex) in result.objects"
                    :key="objIndex"
                    class="object-tag"
                  >
                    {{ obj }}
                  </span>
                </div>
              </div>
              <div class="analysis-confidence">
                置信度: {{ (result.confidence * 100).toFixed(1) }}%
              </div>
            </div>
          </div>
        </div>

        <div v-if="aiDescription" class="ai-description-preview">
          <div class="preview-header">
            <Star class="preview-icon" />
            <span>AI生成的描述</span>
          </div>
          <p class="preview-content">{{ aiDescription }}</p>
        </div>
      </div>

      <div class="submit-section">
        <el-button
          type="primary"
          class="submit-btn"
          :loading="loading"
          :disabled="!isFormValid"
          @click="handleSubmit"
        >
          <Upload class="submit-icon" />
          发布商品
        </el-button>
        <p class="submit-hint">发布前请确保信息准确，商品将进入审核队列</p>
      </div>
    </div>
  </div>
</template>

<style scoped>
.product-create-page {
  min-height: calc(100vh - 110px);
  padding: 32px;
  background: var(--ct-bg);
}

.page-header {
  text-align: center;
  margin-bottom: 40px;
}

.page-title {
  font-size: 32px;
  font-weight: 700;
  background: linear-gradient(135deg, #1890ff, #764ba2);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
  margin: 0 0 12px;
}

.page-subtitle {
  font-size: 16px;
  color: var(--ct-text-secondary);
  margin: 0;
}

.create-container {
  max-width: 900px;
  margin: 0 auto;
  background: var(--ct-bg-card);
  border-radius: 24px;
  padding: 40px;
  box-shadow: var(--ct-shadow-lg);
  border: 1px solid var(--ct-border);
}

.section-header {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 28px;
}

.section-title {
  font-size: 18px;
  font-weight: 600;
  color: var(--ct-text-primary);
  margin: 0;
}

.section-divider {
  flex: 1;
  height: 2px;
  background: linear-gradient(90deg, #1890ff, #764ba2, transparent);
  border-radius: 1px;
}

.image-count {
  padding: 4px 12px;
  background: rgba(24, 144, 255, 0.1);
  border-radius: 12px;
  font-size: 13px;
  color: #1890ff;
  font-weight: 500;
}

.form-row {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 24px;
  margin-bottom: 24px;
}

.form-row:has(.form-textarea) {
  grid-template-columns: 1fr;
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.form-label {
  font-size: 14px;
  font-weight: 500;
  color: var(--ct-text-primary);
}

.required {
  color: #ff4d4f;
}

.input-wrapper {
  position: relative;
}

.price-input {
  display: flex;
  align-items: center;
  background: var(--ct-bg-secondary);
  border-radius: 12px;
  border: 1px solid var(--ct-border);
  overflow: hidden;
  transition: all 0.3s ease;
}

.price-input:focus-within {
  border-color: #1890ff;
  box-shadow: 0 0 0 3px rgba(24, 144, 255, 0.1);
}

.price-prefix {
  padding: 0 16px;
  font-size: 16px;
  color: var(--ct-text-secondary);
  font-weight: 600;
}

.form-input,
.form-select,
.form-textarea {
  width: 100%;
  background: var(--ct-bg-secondary);
  border: 1px solid var(--ct-border);
  border-radius: 12px;
  padding: 14px 16px;
  font-size: 14px;
  color: var(--ct-text-primary);
  outline: none;
  transition: all 0.3s ease;
}

.form-input:focus,
.form-select:focus,
.form-textarea:focus {
  border-color: #1890ff;
  box-shadow: 0 0 0 3px rgba(24, 144, 255, 0.1);
}

.form-textarea {
  resize: vertical;
  min-height: 100px;
}

.ai-toolbar {
  margin-top: 12px;
}

.ai-btn {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  padding: 10px 20px;
  background: linear-gradient(135deg, rgba(24, 144, 255, 0.15), rgba(118, 75, 162, 0.1));
  border: 1px solid rgba(24, 144, 255, 0.3);
  border-radius: 10px;
  font-size: 13px;
  color: #1890ff;
  cursor: pointer;
  transition: all 0.3s ease;
}

.ai-btn:hover {
  background: linear-gradient(135deg, rgba(24, 144, 255, 0.25), rgba(118, 75, 162, 0.15));
  transform: translateY(-2px);
}

.ai-icon {
  font-size: 16px;
}

.ai-loading {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  color: #1890ff;
  font-size: 13px;
}

.upload-grid {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 16px;
  margin-bottom: 24px;
}

.image-item {
  position: relative;
  aspect-ratio: 1;
  border-radius: 16px;
  overflow: hidden;
  background: var(--ct-bg-secondary);
}

.preview-image {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.remove-btn {
  position: absolute;
  top: 8px;
  right: 8px;
  width: 32px;
  height: 32px;
  background: rgba(0, 0, 0, 0.6);
  border: none;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  opacity: 0;
  transition: all 0.3s ease;
}

.image-item:hover .remove-btn {
  opacity: 1;
}

.remove-icon {
  font-size: 14px;
  color: white;
}

.ai-overlay {
  position: absolute;
  bottom: 8px;
  right: 8px;
}

.ai-badge {
  display: flex;
  align-items: center;
  gap: 4px;
  padding: 4px 10px;
  border-radius: 8px;
  font-size: 11px;
  font-weight: 500;
}

.ai-badge.safe {
  background: rgba(16, 185, 129, 0.9);
  color: white;
}

.ai-badge.unsafe {
  background: rgba(239, 68, 68, 0.9);
  color: white;
}

.badge-icon {
  font-size: 12px;
}

.upload-placeholder {
  aspect-ratio: 1;
  border: 2px dashed var(--ct-border);
  border-radius: 16px;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 10px;
  cursor: pointer;
  transition: all 0.3s ease;
}

.upload-placeholder:hover {
  border-color: #1890ff;
  background: rgba(24, 144, 255, 0.05);
}

.upload-icon-wrapper {
  width: 48px;
  height: 48px;
  background: linear-gradient(135deg, rgba(24, 144, 255, 0.1), rgba(118, 75, 162, 0.1));
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
}

.upload-icon {
  font-size: 24px;
  color: #1890ff;
}

.upload-text {
  font-size: 14px;
  color: var(--ct-text-primary);
  font-weight: 500;
}

.upload-hint {
  font-size: 12px;
  color: var(--ct-text-placeholder);
}

.hidden-input {
  display: none;
}

.upload-progress,
.analyze-progress {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 12px;
  padding: 16px;
  background: rgba(24, 144, 255, 0.05);
  border-radius: 12px;
  color: #1890ff;
  font-size: 14px;
}

.analyze-icon {
  font-size: 20px;
  animation: sparkle 1s ease-in-out infinite;
}

@keyframes sparkle {
  0%, 100% { opacity: 1; transform: scale(1); }
  50% { opacity: 0.6; transform: scale(1.1); }
}

.ai-analysis-section {
  margin-top: 40px;
  padding-top: 32px;
  border-top: 1px solid var(--ct-border);
}

.ai-icon-title {
  font-size: 20px;
  color: #1890ff;
}

.analysis-list {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.analysis-item {
  display: flex;
  gap: 16px;
  padding: 20px;
  background: var(--ct-bg-secondary);
  border-radius: 16px;
}

.analysis-image {
  width: 120px;
  height: 120px;
  object-fit: cover;
  border-radius: 12px;
  flex-shrink: 0;
}

.analysis-content {
  flex: 1;
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.analysis-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.analysis-label {
  font-size: 14px;
  font-weight: 600;
  color: var(--ct-text-primary);
}

.analysis-status {
  padding: 4px 12px;
  border-radius: 8px;
  font-size: 12px;
  font-weight: 500;
}

.analysis-status.safe {
  background: rgba(16, 185, 129, 0.15);
  color: #10b981;
}

.analysis-status.warning {
  background: rgba(251, 146, 60, 0.15);
  color: #fb923c;
}

.analysis-objects {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.objects-label {
  font-size: 12px;
  color: var(--ct-text-placeholder);
}

.objects-tags {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

.object-tag {
  padding: 4px 12px;
  background: linear-gradient(135deg, rgba(24, 144, 255, 0.15), rgba(118, 75, 162, 0.1));
  border-radius: 8px;
  font-size: 12px;
  color: #1890ff;
}

.analysis-confidence {
  font-size: 12px;
  color: var(--ct-text-placeholder);
}

.ai-description-preview {
  margin-top: 24px;
  padding: 20px;
  background: linear-gradient(135deg, rgba(24, 144, 255, 0.08), rgba(118, 75, 162, 0.05));
  border-radius: 16px;
  border: 1px solid rgba(24, 144, 255, 0.15);
}

.preview-header {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 12px;
  font-size: 14px;
  font-weight: 600;
  color: #1890ff;
}

.preview-icon {
  font-size: 16px;
}

.preview-content {
  font-size: 14px;
  color: var(--ct-text-primary);
  line-height: 1.7;
  margin: 0;
}

.submit-section {
  margin-top: 40px;
  padding-top: 32px;
  border-top: 1px solid var(--ct-border);
  text-align: center;
}

.submit-btn {
  background: linear-gradient(135deg, #1890ff, #0050b3);
  border: none;
  border-radius: 14px;
  padding: 16px 48px;
  font-size: 16px;
  font-weight: 600;
  box-shadow: 0 4px 20px rgba(24, 144, 255, 0.3);
  transition: all 0.3s ease;
}

.submit-btn:hover:not(:disabled) {
  transform: translateY(-3px);
  box-shadow: 0 8px 28px rgba(24, 144, 255, 0.4);
}

.submit-btn:disabled {
  opacity: 0.5;
}

.submit-icon {
  font-size: 18px;
}

.submit-hint {
  margin-top: 16px;
  font-size: 13px;
  color: var(--ct-text-placeholder);
}

@media (max-width: 768px) {
  .product-create-page {
    padding: 16px;
  }
  
  .create-container {
    padding: 24px;
  }
  
  .form-row {
    grid-template-columns: 1fr;
  }
  
  .upload-grid {
    grid-template-columns: repeat(2, 1fr);
  }
  
  .analysis-item {
    flex-direction: column;
  }
  
  .analysis-image {
    width: 100%;
    height: 180px;
  }
}
</style>
