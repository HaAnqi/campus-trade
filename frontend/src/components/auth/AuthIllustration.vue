<template>
  <div class="auth-illustration">
    <svg class="auth-scene" viewBox="0 0 480 420" fill="none" xmlns="http://www.w3.org/2000/svg">
      <!-- 背景圆 -->
      <circle cx="240" cy="210" r="160" fill="url(#sceneGlow)" opacity="0.6" />
      <ellipse cx="240" cy="340" rx="140" ry="18" fill="#c4b5fd" opacity="0.25" />

      <!-- 校园建筑剪影 -->
      <path
        d="M60 280 L120 220 L180 280 Z"
        fill="#ddd6fe"
        stroke="#a78bfa"
        stroke-width="2"
        stroke-linejoin="round"
      />
      <rect x="95" y="250" width="50" height="30" rx="4" fill="#ede9fe" stroke="#a78bfa" stroke-width="2" />
      <rect x="108" y="262" width="10" height="12" rx="1" fill="#c4b5fd" />
      <rect x="122" y="262" width="10" height="12" rx="1" fill="#c4b5fd" />

      <!-- 主人物 + 购物袋 -->
      <circle cx="300" cy="175" r="28" fill="#fce7f3" stroke="#f472b6" stroke-width="2.5" />
      <path
        d="M268 230 Q300 210 332 230 L340 290 Q300 275 260 290 Z"
        fill="#dbeafe"
        stroke="#60a5fa"
        stroke-width="2.5"
        stroke-linejoin="round"
      />
      <path
        d="M318 248 L350 268 L342 310 L310 290 Z"
        fill="#fef3c7"
        stroke="#f59e0b"
        stroke-width="2.5"
        stroke-linejoin="round"
      />
      <path d="M330 278 L338 310" stroke="#f59e0b" stroke-width="2.5" stroke-linecap="round" />
      <circle cx="334" cy="316" r="5" fill="#fbbf24" />

      <!-- 漂浮商品：书本 -->
      <g class="float-item float-1">
        <rect x="48" y="120" width="56" height="72" rx="6" fill="#fff" stroke="#818cf8" stroke-width="2" />
        <rect x="56" y="132" width="40" height="6" rx="2" fill="#c7d2fe" />
        <rect x="56" y="146" width="32" height="4" rx="2" fill="#e0e7ff" />
        <rect x="56" y="156" width="36" height="4" rx="2" fill="#e0e7ff" />
        <text x="76" y="182" text-anchor="middle" font-size="11" fill="#6366f1" font-weight="600">教材</text>
      </g>

      <!-- 漂浮商品：耳机 -->
      <g class="float-item float-2">
        <rect x="360" y="95" width="72" height="56" rx="12" fill="#fff" stroke="#f472b6" stroke-width="2" />
        <path
          d="M378 125 Q390 108 402 125 L402 138 Q390 148 378 138 Z"
          fill="#fce7f3"
          stroke="#ec4899"
          stroke-width="2"
        />
        <path
          d="M390 125 Q402 108 414 125 L414 138 Q402 148 390 138 Z"
          fill="#fce7f3"
          stroke="#ec4899"
          stroke-width="2"
        />
        <text x="396" y="142" text-anchor="middle" font-size="10" fill="#db2777" font-weight="600">数码</text>
      </g>

      <!-- 漂浮商品：咖啡杯 -->
      <g class="float-item float-3">
        <ellipse cx="130" cy="88" rx="22" ry="8" fill="#fef3c7" stroke="#f59e0b" stroke-width="2" />
        <path
          d="M108 88 L112 118 Q130 128 148 118 L152 88 Z"
          fill="#fff"
          stroke="#f59e0b"
          stroke-width="2"
          stroke-linejoin="round"
        />
        <path d="M152 100 Q168 100 168 112 Q168 124 152 124" stroke="#f59e0b" stroke-width="2" fill="none" />
      </g>

      <!-- 交易箭头 -->
      <path
        d="M200 160 Q240 130 280 160"
        stroke="#8b5cf6"
        stroke-width="2.5"
        stroke-dasharray="6 4"
        fill="none"
        opacity="0.6"
      />
      <polygon points="278,156 286,160 278,164" fill="#8b5cf6" opacity="0.6" />

      <!-- 星星装饰 -->
      <path
        class="sparkle sparkle-1"
        d="M400 200 L402 206 L408 208 L402 210 L400 216 L398 210 L392 208 L398 206 Z"
        fill="#fbbf24"
      />
      <path
        class="sparkle sparkle-2"
        d="M80 200 L81.5 204 L86 205.5 L81.5 207 L80 211 L78.5 207 L74 205.5 L78.5 204 Z"
        fill="#60a5fa"
      />
      <circle class="sparkle sparkle-3" cx="220" cy="80" r="4" fill="#f472b6" opacity="0.7" />

      <defs>
        <radialGradient id="sceneGlow" cx="0.5" cy="0.5" r="0.5">
          <stop offset="0%" stop-color="#e0e7ff" />
          <stop offset="100%" stop-color="#fce7f3" stop-opacity="0" />
        </radialGradient>
      </defs>
    </svg>

    <ul class="auth-features">
      <li>
        <span class="feature-dot dot-blue" />
        教材、数码、生活用品一站淘
      </li>
      <li>
        <span class="feature-dot dot-pink" />
        校内同学交易，更放心
      </li>
      <li>
        <span class="feature-dot dot-purple" />
        发布闲置，让好物继续发光
      </li>
    </ul>
  </div>
</template>

<style scoped>
.auth-illustration {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 24px;
}

.auth-scene {
  width: 100%;
  max-width: 400px;
  height: auto;
}

.float-item {
  animation: float-y 5s ease-in-out infinite;
}

.float-1 {
  animation-delay: 0s;
}

.float-2 {
  animation-delay: -1.5s;
}

.float-3 {
  animation-delay: -3s;
}

.sparkle {
  animation: sparkle-pulse 3s ease-in-out infinite;
}

.sparkle-2 {
  animation-delay: -1s;
}

.sparkle-3 {
  animation-delay: -2s;
}

@keyframes float-y {
  0%,
  100% {
    transform: translateY(0);
  }
  50% {
    transform: translateY(-10px);
  }
}

@keyframes sparkle-pulse {
  0%,
  100% {
    opacity: 0.5;
    transform: scale(1);
  }
  50% {
    opacity: 1;
    transform: scale(1.15);
  }
}

.auth-features {
  list-style: none;
  margin: 20px 0 0;
  padding: 0;
  width: 100%;
  max-width: 320px;
}

.auth-features li {
  display: flex;
  align-items: center;
  gap: 10px;
  margin-bottom: 12px;
  font-size: 14px;
  color: #64748b;
  line-height: 1.5;
}

.feature-dot {
  flex-shrink: 0;
  width: 8px;
  height: 8px;
  border-radius: 50%;
}

.dot-blue {
  background: #60a5fa;
  box-shadow: 0 0 0 3px rgba(96, 165, 250, 0.25);
}

.dot-pink {
  background: #f472b6;
  box-shadow: 0 0 0 3px rgba(244, 114, 182, 0.25);
}

.dot-purple {
  background: #a78bfa;
  box-shadow: 0 0 0 3px rgba(167, 139, 250, 0.25);
}
</style>
