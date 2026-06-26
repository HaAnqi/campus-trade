<script setup lang="ts">
import { ref, nextTick, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { Service, Promotion, ChatDotRound, QuestionFilled } from '@element-plus/icons-vue'
import { chatWithSupport, getSupportFaq, type FaqCategory } from '@/api/support'

interface ChatMessage {
  role: 'user' | 'bot'
  text: string
  tag?: string
}

const router = useRouter()
const messages = ref<ChatMessage[]>([])
const input = ref('')
const loading = ref(false)
const suggestions = ref<string[]>([])
const faqCatalog = ref<FaqCategory[]>([])
const faqOpen = ref<string[]>([])
const listRef = ref<HTMLElement | null>(null)

async function scrollBottom() {
  await nextTick()
  if (listRef.value) listRef.value.scrollTop = listRef.value.scrollHeight
}

async function send(text?: string) {
  const msg = (text ?? input.value).trim()
  if (!msg || loading.value) return
  messages.value.push({ role: 'user', text: msg })
  input.value = ''
  loading.value = true
  await scrollBottom()
  try {
    const res = await chatWithSupport(msg)
    messages.value.push({
      role: 'bot',
      text: res.reply,
      tag: res.matchedQuestion ? `匹配：${res.matchedQuestion}` : undefined,
    })
    suggestions.value = res.suggestions
  } catch {
    messages.value.push({
      role: 'bot',
      text: '网络异常，已切换为本地常见问题模式。复杂问题请前往「反馈申诉」提交工单。',
    })
  } finally {
    loading.value = false
    await scrollBottom()
  }
}

onMounted(async () => {
  loading.value = true
  try {
    const [welcome, faq] = await Promise.all([chatWithSupport(''), getSupportFaq()])
    messages.value.push({ role: 'bot', text: welcome.reply })
    suggestions.value = welcome.suggestions
    faqCatalog.value = faq
  } finally {
    loading.value = false
  }
})
</script>

<template>
  <div class="chat-page">
    <div class="chat-layout">
      <aside class="faq-panel">
        <div class="faq-head">
          <el-icon><QuestionFilled /></el-icon>
          <span>常见问题</span>
        </div>
        <el-collapse v-model="faqOpen" class="faq-collapse">
          <el-collapse-item v-for="cat in faqCatalog" :key="cat.category" :title="cat.category" :name="cat.category">
            <button
              v-for="item in cat.items"
              :key="item.question"
              type="button"
              class="faq-item"
              @click="send(item.question)"
            >
              {{ item.question }}
            </button>
          </el-collapse-item>
        </el-collapse>
      </aside>

      <div class="chat-shell">
        <header class="chat-header">
          <div class="header-icon">
            <el-icon :size="28"><Service /></el-icon>
          </div>
          <div class="header-text">
            <h1>智能客服</h1>
            <p>内置 {{ faqCatalog.reduce((n, c) => n + c.items.length, 0) }} 条常见问答，免费自动回复</p>
          </div>
          <el-button class="feedback-btn" round @click="router.push({ name: 'support-feedback' })">
            <el-icon><Promotion /></el-icon>
            人工申诉
          </el-button>
        </header>

        <div ref="listRef" class="chat-body">
          <div v-if="!messages.length && loading" class="chat-empty">
            <el-icon :size="48" color="#cbd5e1"><ChatDotRound /></el-icon>
            <p>加载中…</p>
          </div>
          <div v-for="(m, i) in messages" :key="i" :class="['msg-row', m.role]">
            <div class="msg-avatar">{{ m.role === 'bot' ? '🤖' : '🙂' }}</div>
            <div class="msg-content">
              <p v-if="m.tag" class="msg-tag">{{ m.tag }}</p>
              <div class="msg-bubble">{{ m.text }}</div>
            </div>
          </div>
          <div v-if="loading && messages.length" class="msg-row bot">
            <div class="msg-avatar">🤖</div>
            <div class="msg-bubble typing">
              <span class="dot" /><span class="dot" /><span class="dot" />
            </div>
          </div>
        </div>

        <div v-if="suggestions.length" class="quick-bar">
          <span class="quick-label">猜你想问</span>
          <el-button
            v-for="s in suggestions"
            :key="s"
            size="small"
            round
            plain
            type="primary"
            @click="send(s)"
          >
            {{ s }}
          </el-button>
        </div>

        <footer class="chat-footer">
          <el-input
            v-model="input"
            size="large"
            placeholder="输入问题，Enter 发送"
            :disabled="loading"
            @keyup.enter="send()"
          />
          <el-button type="primary" size="large" :loading="loading" @click="send()">发送</el-button>
        </footer>
      </div>
    </div>
  </div>
</template>

<style scoped>
.chat-page {
  min-height: calc(100vh - 180px);
  padding: 8px 16px 24px;
}
.chat-layout {
  max-width: 1100px;
  margin: 0 auto;
  display: grid;
  grid-template-columns: 280px 1fr;
  gap: 16px;
  align-items: start;
}
.faq-panel {
  background: #fff;
  border-radius: 16px;
  border: 1px solid rgba(139, 92, 246, 0.12);
  padding: 16px;
  max-height: 680px;
  overflow-y: auto;
  position: sticky;
  top: 80px;
}
.faq-head {
  display: flex;
  align-items: center;
  gap: 8px;
  font-weight: 600;
  color: #4338ca;
  margin-bottom: 12px;
}
.faq-collapse {
  border: none;
}
.faq-collapse :deep(.el-collapse-item__header) {
  font-size: 13px;
  font-weight: 600;
  color: #475569;
  border-bottom-color: #f1f5f9;
}
.faq-item {
  display: block;
  width: 100%;
  text-align: left;
  padding: 8px 10px;
  margin-bottom: 4px;
  border: none;
  border-radius: 8px;
  background: #f8fafc;
  color: #334155;
  font-size: 12px;
  line-height: 1.5;
  cursor: pointer;
  transition: background 0.15s;
}
.faq-item:hover {
  background: #ede9fe;
  color: #4338ca;
}
.chat-shell {
  display: flex;
  flex-direction: column;
  background: #fff;
  border-radius: 20px;
  box-shadow: 0 12px 40px rgba(99, 102, 241, 0.12);
  border: 1px solid rgba(139, 92, 246, 0.1);
  overflow: hidden;
  min-height: 620px;
}
.chat-header {
  display: flex;
  align-items: center;
  gap: 16px;
  padding: 20px 24px;
  background: linear-gradient(135deg, #6366f1, #a855f7);
  color: #fff;
}
.header-icon {
  width: 52px;
  height: 52px;
  border-radius: 14px;
  background: rgba(255, 255, 255, 0.2);
  display: flex;
  align-items: center;
  justify-content: center;
}
.header-text {
  flex: 1;
}
.header-text h1 {
  margin: 0 0 4px;
  font-size: 20px;
}
.header-text p {
  margin: 0;
  font-size: 13px;
  opacity: 0.9;
}
.feedback-btn {
  background: rgba(255, 255, 255, 0.95);
  color: #6366f1;
  border: none;
}
.chat-body {
  flex: 1;
  min-height: 320px;
  max-height: 420px;
  overflow-y: auto;
  padding: 20px 24px;
  background: #f8fafc;
}
.chat-empty {
  height: 100%;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  color: #94a3b8;
  gap: 12px;
}
.msg-row {
  display: flex;
  gap: 10px;
  margin-bottom: 16px;
}
.msg-row.user {
  flex-direction: row-reverse;
}
.msg-avatar {
  width: 36px;
  height: 36px;
  border-radius: 50%;
  background: #e2e8f0;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 18px;
  flex-shrink: 0;
}
.msg-content {
  max-width: 78%;
}
.msg-tag {
  margin: 0 0 4px;
  font-size: 11px;
  color: #6366f1;
}
.msg-bubble {
  padding: 12px 16px;
  border-radius: 16px;
  background: #fff;
  line-height: 1.65;
  font-size: 14px;
  color: #334155;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.06);
  white-space: pre-wrap;
}
.msg-row.user .msg-bubble {
  background: linear-gradient(135deg, #6366f1, #8b5cf6);
  color: #fff;
}
.typing {
  display: flex;
  gap: 4px;
  align-items: center;
  padding: 16px;
}
.dot {
  width: 8px;
  height: 8px;
  border-radius: 50%;
  background: #94a3b8;
  animation: bounce 1.2s infinite;
}
.dot:nth-child(2) { animation-delay: 0.2s; }
.dot:nth-child(3) { animation-delay: 0.4s; }
@keyframes bounce {
  0%, 80%, 100% { transform: translateY(0); }
  40% { transform: translateY(-6px); }
}
.quick-bar {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  align-items: center;
  padding: 12px 24px;
  border-top: 1px solid #f1f5f9;
}
.quick-label {
  font-size: 12px;
  color: #64748b;
  margin-right: 4px;
}
.chat-footer {
  display: flex;
  gap: 10px;
  padding: 16px 24px 20px;
  background: #fff;
}
@media (max-width: 900px) {
  .chat-layout {
    grid-template-columns: 1fr;
  }
  .faq-panel {
    position: static;
    max-height: 240px;
  }
}
</style>
