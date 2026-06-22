<script setup lang="ts">
import type { Component } from 'vue'
import AuthIllustration from './AuthIllustration.vue'

defineProps<{
  icon: Component
  tagline?: string
}>()
</script>

<template>
  <div class="auth-page">
    <!-- 浅色背景 + 网格点阵 -->
    <div class="auth-bg" aria-hidden="true">
      <div class="auth-grid" />
      <div class="auth-shape auth-shape-ring" />
      <div class="auth-shape auth-shape-dots" />
      <div class="auth-float-card card-1">
        <svg viewBox="0 0 32 32" width="28" height="28">
          <rect x="4" y="6" width="24" height="20" rx="3" fill="#dbeafe" stroke="#60a5fa" stroke-width="1.5" />
          <rect x="8" y="12" width="16" height="2" rx="1" fill="#93c5fd" />
          <rect x="8" y="17" width="12" height="2" rx="1" fill="#bfdbfe" />
        </svg>
      </div>
      <div class="auth-float-card card-2">
        <svg viewBox="0 0 32 32" width="28" height="28">
          <rect x="6" y="8" width="20" height="16" rx="4" fill="#fce7f3" stroke="#f472b6" stroke-width="1.5" />
          <circle cx="16" cy="16" r="4" fill="#fbcfe8" />
        </svg>
      </div>
      <div class="auth-float-card card-3">
        <svg viewBox="0 0 32 32" width="28" height="28">
          <path d="M8 22 L16 8 L24 22 Z" fill="#fef3c7" stroke="#f59e0b" stroke-width="1.5" stroke-linejoin="round" />
        </svg>
      </div>
      <div class="auth-wave" />
    </div>

    <div class="auth-layout">
      <aside class="auth-visual">
        <div class="visual-badge">
          <el-icon :size="18"><component :is="icon" /></el-icon>
          <span>Campus Trade</span>
        </div>
        <h2 class="visual-title">让校园闲置<br />找到新主人</h2>
        <p class="visual-desc">安全便捷的校内二手交易，买卖更轻松</p>
        <AuthIllustration />
      </aside>

      <div class="auth-form-panel">
        <div class="auth-mobile-deco" aria-hidden="true">
          <span class="deco-chip">📚 教材</span>
          <span class="deco-chip">🎧 数码</span>
          <span class="deco-chip">☕ 生活</span>
          <span class="deco-chip">⚽ 运动</span>
        </div>
        <div class="auth-card">
          <header class="auth-header">
            <div class="auth-logo">
              <el-icon :size="30"><component :is="icon" /></el-icon>
            </div>
            <h1 class="auth-title">校园闲置交易</h1>
            <p class="auth-subtitle">{{ tagline ?? '欢迎加入校园交易社区' }}</p>
          </header>

          <main class="auth-body">
            <slot />
          </main>

          <footer v-if="$slots.footer" class="auth-footer">
            <slot name="footer" />
          </footer>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.auth-page {
  min-height: 100vh;
  position: relative;
  overflow: hidden;
  background: linear-gradient(160deg, #f0f7ff 0%, #fdf2f8 40%, #faf5ff 70%, #eff6ff 100%);
}

.auth-bg {
  position: absolute;
  inset: 0;
  pointer-events: none;
}

.auth-grid {
  position: absolute;
  inset: 0;
  background-image: radial-gradient(circle, rgba(139, 92, 246, 0.08) 1px, transparent 1px);
  background-size: 28px 28px;
  mask-image: linear-gradient(to bottom, black 0%, transparent 85%);
}

.auth-shape-ring {
  position: absolute;
  width: 320px;
  height: 320px;
  border: 2px dashed rgba(167, 139, 250, 0.25);
  border-radius: 50%;
  top: -80px;
  right: -60px;
}

.auth-shape-dots {
  position: absolute;
  width: 120px;
  height: 120px;
  bottom: 12%;
  left: 4%;
  background-image: radial-gradient(circle, #f472b6 2px, transparent 2px);
  background-size: 16px 16px;
  opacity: 0.35;
}

.auth-float-card {
  position: absolute;
  width: 52px;
  height: 52px;
  background: rgba(255, 255, 255, 0.85);
  border-radius: 14px;
  display: flex;
  align-items: center;
  justify-content: center;
  box-shadow: 0 8px 24px rgba(139, 92, 246, 0.12);
  animation: card-float 6s ease-in-out infinite;
}

.card-1 {
  top: 18%;
  left: 8%;
  animation-delay: 0s;
}

.card-2 {
  top: 55%;
  left: 5%;
  animation-delay: -2s;
}

.card-3 {
  top: 28%;
  right: 6%;
  animation-delay: -4s;
}

.auth-wave {
  position: absolute;
  bottom: 0;
  left: 0;
  right: 0;
  height: 120px;
  background: url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 1440 120' preserveAspectRatio='none'%3E%3Cpath fill='%23ffffff' fill-opacity='0.5' d='M0,64 C240,100 480,20 720,48 C960,76 1200,12 1440,40 L1440,120 L0,120 Z'/%3E%3C/svg%3E")
    no-repeat bottom;
  background-size: 100% 100%;
}

@keyframes card-float {
  0%,
  100% {
    transform: translateY(0) rotate(0deg);
  }
  50% {
    transform: translateY(-12px) rotate(3deg);
  }
}

.auth-layout {
  position: relative;
  z-index: 1;
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 48px;
  padding: 32px 24px;
  max-width: 1080px;
  margin: 0 auto;
}

.auth-visual {
  flex: 1;
  max-width: 460px;
  display: none;
}

@media (min-width: 900px) {
  .auth-visual {
    display: block;
  }
}

.visual-badge {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  padding: 8px 14px;
  margin-bottom: 16px;
  background: rgba(255, 255, 255, 0.7);
  border: 1px solid rgba(167, 139, 250, 0.2);
  border-radius: 999px;
  font-size: 13px;
  font-weight: 600;
  color: #7c3aed;
}

.visual-title {
  margin: 0 0 12px;
  font-size: 32px;
  font-weight: 800;
  line-height: 1.25;
  color: #4338ca;
  letter-spacing: -0.02em;
}

.visual-desc {
  margin: 0 0 8px;
  font-size: 15px;
  color: #64748b;
  line-height: 1.6;
}

.auth-form-panel {
  width: 100%;
  max-width: 420px;
  flex-shrink: 0;
}

.auth-card {
  background: rgba(255, 255, 255, 0.92);
  backdrop-filter: blur(12px);
  border: 1px solid rgba(255, 255, 255, 0.8);
  border-radius: 24px;
  padding: 32px 28px 24px;
  box-shadow:
    0 4px 6px rgba(139, 92, 246, 0.04),
    0 20px 40px rgba(139, 92, 246, 0.08);
  animation: auth-rise 0.45s ease-out;
}

@keyframes auth-rise {
  from {
    opacity: 0;
    transform: translateY(12px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.auth-header {
  text-align: center;
  margin-bottom: 24px;
}

.auth-logo {
  width: 64px;
  height: 64px;
  margin: 0 auto 14px;
  border-radius: 18px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #fff;
  background: linear-gradient(135deg, #93c5fd 0%, #c4b5fd 50%, #f9a8d4 100%);
  box-shadow: 0 8px 20px rgba(167, 139, 250, 0.25);
}

.auth-title {
  margin: 0 0 6px;
  font-size: 24px;
  font-weight: 700;
  color: #4338ca;
}

.auth-subtitle {
  margin: 0;
  font-size: 13px;
  color: #94a3b8;
}

.auth-body {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.auth-footer {
  margin-top: 22px;
  padding-top: 18px;
  border-top: 1px solid rgba(226, 232, 240, 0.8);
  text-align: center;
  font-size: 14px;
  color: #64748b;
}

.auth-footer :deep(a) {
  color: #8b5cf6;
  font-weight: 600;
  text-decoration: none;
  margin-left: 4px;
}

.auth-footer :deep(a:hover) {
  color: #7c3aed;
  text-decoration: underline;
}

@media (max-width: 899px) {
  .auth-float-card {
    opacity: 0.6;
  }

  .card-1 {
    top: 8%;
    left: 4%;
  }

  .card-2 {
    display: none;
  }

  .card-3 {
    top: 12%;
    right: 4%;
  }

  .auth-mobile-deco {
    display: flex;
    flex-wrap: wrap;
    justify-content: center;
    gap: 8px;
    margin-bottom: 16px;
  }
}

.auth-mobile-deco {
  display: none;
}

.deco-chip {
  padding: 6px 12px;
  font-size: 12px;
  background: rgba(255, 255, 255, 0.75);
  border: 1px solid rgba(167, 139, 250, 0.15);
  border-radius: 999px;
  color: #64748b;
  box-shadow: 0 2px 8px rgba(139, 92, 246, 0.06);
}
</style>
