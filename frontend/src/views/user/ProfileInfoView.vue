<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Medal, Camera } from '@element-plus/icons-vue'
import { getMyProfile, updateMyProfile, type UserProfile } from '@/api/users'
import { uploadAvatar } from '@/api/upload'
import { resolveMediaUrl } from '@/utils/media'
import { formatApiDate } from '@/utils/date'

function syncAuthUserAvatar(avatar?: string) {
  try {
    const raw = localStorage.getItem('auth_user')
    if (!raw) return
    const user = JSON.parse(raw) as Record<string, unknown>
    user.avatar = avatar ?? ''
    localStorage.setItem('auth_user', JSON.stringify(user))
    window.dispatchEvent(new CustomEvent('profile-updated'))
  } catch {
    /* ignore */
  }
}

const profile = ref<UserProfile | null>(null)
const loading = ref(false)
const saving = ref(false)
const avatarUploading = ref(false)
const avatarInputRef = ref<HTMLInputElement | null>(null)
const avatarBust = ref(Date.now())
const form = ref({
  email: '',
  phone: '',
  realName: '',
})

const creditLevel = computed(() => {
  const score = profile.value?.creditScore ?? 100
  if (score >= 95) return { label: '信用极好', color: '#10b981' }
  if (score >= 80) return { label: '信用良好', color: '#6366f1' }
  if (score >= 60) return { label: '信用一般', color: '#f59e0b' }
  return { label: '信用待提升', color: '#ef4444' }
})

const creditScoreDisplay = computed(() => Math.round((profile.value?.creditScore ?? 100) * 10) / 10)

const avatarUrl = computed(() => {
  if (!profile.value?.avatar) return ''
  return `${resolveMediaUrl(profile.value.avatar)}?t=${avatarBust.value}`
})

async function loadProfile() {
  loading.value = true
  try {
    profile.value = await getMyProfile()
    avatarBust.value = Date.now()
    syncAuthUserAvatar(profile.value.avatar)
    form.value = {
      email: profile.value.email ?? '',
      phone: profile.value.phone ?? '',
      realName: profile.value.realName ?? '',
    }
  } catch (err) {
    console.error('加载个人信息失败', err)
  } finally {
    loading.value = false
  }
}

async function saveProfile() {
  saving.value = true
  try {
    profile.value = await updateMyProfile(form.value)
    ElMessage.success('个人信息已更新')
    syncAuthUserAvatar(profile.value.avatar)
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '保存失败')
  } finally {
    saving.value = false
  }
}

async function onAvatarChange(event: Event) {
  const input = event.target as HTMLInputElement
  const file = input.files?.[0]
  if (!file) return
  if (!file.type.startsWith('image/')) {
    ElMessage.warning('请选择图片文件')
    return
  }
  avatarUploading.value = true
  try {
    const formData = new FormData()
    formData.append('file', file)
    const result = await uploadAvatar(formData)
    profile.value = await updateMyProfile({ avatar: result.url })
    avatarBust.value = Date.now()
    syncAuthUserAvatar(result.url)
    ElMessage.success('头像已更新')
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '头像上传失败')
  } finally {
    avatarUploading.value = false
    input.value = ''
  }
}

onMounted(loadProfile)
</script>

<template>
  <el-card shadow="never" class="profile-card">
    <h2 class="title">个人信息</h2>

    <div v-if="loading">
      <el-skeleton :rows="5" animated />
    </div>

    <template v-else-if="profile">
      <div class="avatar-section">
        <div class="avatar-wrap" @click="avatarInputRef?.click()">
          <img v-if="avatarUrl" :src="avatarUrl" alt="头像" class="avatar-img" />
          <div v-else class="avatar-placeholder">
            {{ profile.username.slice(0, 1).toUpperCase() }}
          </div>
          <div class="avatar-overlay">
            <el-icon><Camera /></el-icon>
            <span>{{ avatarUploading ? '上传中…' : '修改头像' }}</span>
          </div>
        </div>
        <input ref="avatarInputRef" type="file" accept="image/*" hidden @change="onAvatarChange" />
        <div class="avatar-meta">
          <h3>{{ profile.username }}</h3>
          <p>学号 {{ profile.studentId }}</p>
        </div>
      </div>

      <el-descriptions :column="1" border>
        <el-descriptions-item label="用户名">{{ profile.username }}</el-descriptions-item>
        <el-descriptions-item label="学号">{{ profile.studentId }}</el-descriptions-item>
        <el-descriptions-item label="注册时间">
          {{ formatApiDate(profile.createdAt) }}
        </el-descriptions-item>
      </el-descriptions>

      <div class="stats-row">
        <div class="stat-card">
          <span class="stat-num">{{ profile.onSaleCount ?? 0 }}</span>
          <span class="stat-label">在售商品</span>
        </div>
        <div class="stat-card">
          <span class="stat-num">{{ profile.completedBuyCount ?? 0 }}</span>
          <span class="stat-label">购买记录</span>
        </div>
        <div class="stat-card">
          <span class="stat-num">{{ profile.completedSellCount ?? 0 }}</span>
          <span class="stat-label">出售记录</span>
        </div>
      </div>

      <div class="credit-card">
        <div class="credit-icon-wrap">
          <el-icon :size="36"><Medal /></el-icon>
        </div>
        <div class="credit-body">
          <div class="credit-score-row">
            <span class="credit-score">{{ creditScoreDisplay.toFixed(0) }}</span>
            <span class="credit-unit">分</span>
          </div>
          <el-progress
            :percentage="creditScoreDisplay"
            :color="creditLevel.color"
            :stroke-width="10"
            :show-text="false"
          />
          <p class="credit-label" :style="{ color: creditLevel.color }">{{ creditLevel.label }}</p>
          <p class="credit-rule-tip">完成交易 +1 · 5星好评 +4 · 取消订单 -2</p>
        </div>
        <div class="credit-ring" aria-hidden="true">
          <svg viewBox="0 0 80 80">
            <circle cx="40" cy="40" r="34" fill="none" stroke="#ede9fe" stroke-width="6" />
            <circle
              cx="40"
              cy="40"
              r="34"
              fill="none"
              :stroke="creditLevel.color"
              stroke-width="6"
              stroke-linecap="round"
              :stroke-dasharray="`${(creditScoreDisplay / 100) * 213} 213`"
              transform="rotate(-90 40 40)"
            />
          </svg>
          <span class="ring-score">{{ creditScoreDisplay.toFixed(0) }}</span>
        </div>
      </div>

      <el-form label-width="80px" class="form">
        <el-form-item label="邮箱">
          <el-input v-model="form.email" placeholder="用于找回密码与验证码" />
        </el-form-item>
        <el-form-item label="手机">
          <el-input v-model="form.phone" placeholder="可选" />
        </el-form-item>
        <el-form-item label="姓名">
          <el-input v-model="form.realName" placeholder="可选" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :loading="saving" @click="saveProfile">保存</el-button>
        </el-form-item>
      </el-form>

      <div class="links">
        <router-link :to="{ name: 'profile-password' }">
          <el-button type="primary" link>前往修改密码</el-button>
        </router-link>
      </div>
    </template>
  </el-card>
</template>

<style scoped>
.title {
  margin: 0 0 16px;
  font-size: 18px;
}

.avatar-section {
  display: flex;
  align-items: center;
  gap: 20px;
  margin-bottom: 20px;
  padding: 20px;
  border-radius: 16px;
  background: linear-gradient(135deg, rgba(99, 102, 241, 0.08), rgba(236, 72, 153, 0.08));
  border: 1px solid rgba(167, 139, 250, 0.2);
}

.avatar-wrap {
  position: relative;
  width: 96px;
  height: 96px;
  border-radius: 50%;
  overflow: hidden;
  cursor: pointer;
  flex-shrink: 0;
  box-shadow: 0 8px 24px rgba(99, 102, 241, 0.25);
}

.avatar-img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.avatar-placeholder {
  width: 100%;
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 36px;
  font-weight: 700;
  color: #fff;
  background: linear-gradient(135deg, #6366f1, #ec4899);
}

.avatar-overlay {
  position: absolute;
  inset: 0;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 4px;
  font-size: 11px;
  color: #fff;
  background: rgba(15, 23, 42, 0.55);
  opacity: 0;
  transition: opacity 0.2s;
}

.avatar-wrap:hover .avatar-overlay {
  opacity: 1;
}

.avatar-meta h3 {
  margin: 0 0 4px;
  font-size: 20px;
  color: #1e293b;
}

.avatar-meta p {
  margin: 0;
  font-size: 13px;
  color: #64748b;
}

.stats-row {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 12px;
  margin-bottom: 20px;
}

.stat-card {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 16px 8px;
  border-radius: 12px;
  background: #fff;
  border: 1px solid rgba(167, 139, 250, 0.2);
}

.stat-num {
  font-size: 24px;
  font-weight: 700;
  color: #4338ca;
}

.stat-label {
  margin-top: 4px;
  font-size: 12px;
  color: #64748b;
}

.credit-card {
  display: flex;
  align-items: center;
  gap: 16px;
  margin: 20px 0;
  padding: 20px 24px;
  border-radius: 16px;
  background: linear-gradient(135deg, #f0f7ff 0%, #fdf2f8 50%, #faf5ff 100%);
  border: 1px solid rgba(167, 139, 250, 0.2);
  position: relative;
  overflow: hidden;
}

.credit-icon-wrap {
  width: 64px;
  height: 64px;
  border-radius: 16px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #fff;
  background: linear-gradient(135deg, #60a5fa, #a78bfa);
  flex-shrink: 0;
}

.credit-body {
  flex: 1;
}

.credit-score-row {
  display: flex;
  align-items: baseline;
  gap: 4px;
  margin-bottom: 4px;
}

.credit-score {
  font-size: 32px;
  font-weight: 800;
  color: #4338ca;
  line-height: 1;
}

.credit-unit {
  font-size: 14px;
  color: #94a3b8;
}

.credit-label {
  margin: 6px 0 0;
  font-size: 13px;
  font-weight: 600;
}

.credit-rule-tip {
  margin: 4px 0 0;
  font-size: 11px;
  color: #94a3b8;
}

.credit-ring {
  position: relative;
  width: 72px;
  height: 72px;
  flex-shrink: 0;
}

.credit-ring svg {
  width: 100%;
  height: 100%;
}

.ring-star {
  position: absolute;
  inset: 0;
  margin: auto;
  width: 20px;
  height: 20px;
  color: #fbbf24;
}

.ring-score {
  position: absolute;
  inset: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 16px;
  font-weight: 700;
  color: #4338ca;
}

.form {
  max-width: 480px;
  margin-top: 8px;
}

.links {
  margin-top: 8px;
}
</style>
