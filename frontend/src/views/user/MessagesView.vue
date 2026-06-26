<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import {
  User,
  Search,
  MoreFilled,
  CircleCheck,
  Picture,
  ChatDotRound,
} from '@element-plus/icons-vue'
import {
  getConversations,
  getConversation,
  sendMessage,
  markAsRead,
  notifyMessagesRead,
  type MessageItem,
  type ConversationItem,
} from '@/api/messages'
import { uploadImage } from '@/api/upload'
import { resolveMediaUrl } from '@/utils/media'
import { parseApiDate } from '@/utils/date'
import { getUserIdFromToken } from '@/utils/jwt'
import { getMyProfile, getUserPresence, getUserBrief } from '@/api/users'
import EmojiPicker from '@/components/common/EmojiPicker.vue'

const route = useRoute()
const router = useRouter()
const conversations = ref<ConversationItem[]>([])
const selectedUser = ref<ConversationItem | null>(null)
const messages = ref<MessageItem[]>([])
const newMessage = ref('')
const loading = ref(false)
const searchQuery = ref('')
const replyingTo = ref<MessageItem | null>(null)
const showEmoji = ref(false)
const imageInputRef = ref<HTMLInputElement | null>(null)
const sending = ref(false)
let presenceTimer: ReturnType<typeof setInterval> | null = null

const currentUserId = getUserIdFromToken()
const currentUserAvatar = ref('')

function loadCurrentUserAvatar() {
  try {
    const raw = localStorage.getItem('auth_user')
    if (raw) {
      const user = JSON.parse(raw) as { avatar?: string }
      if (user.avatar) {
        currentUserAvatar.value = resolveMediaUrl(user.avatar)
        return
      }
    }
  } catch {
    /* ignore */
  }
  currentUserAvatar.value = ''
}

async function refreshCurrentUserAvatar() {
  loadCurrentUserAvatar()
  if (!currentUserAvatar.value) {
    try {
      const profile = await getMyProfile()
      if (profile.avatar) {
        currentUserAvatar.value = resolveMediaUrl(profile.avatar)
        try {
          const raw = localStorage.getItem('auth_user')
          if (raw) {
            const user = JSON.parse(raw) as Record<string, unknown>
            user.avatar = profile.avatar
            localStorage.setItem('auth_user', JSON.stringify(user))
          }
        } catch {
          /* ignore */
        }
      }
    } catch {
      /* ignore */
    }
  }
}

function getAvatarUrl(avatar: string | undefined | null) {
  return avatar ? resolveMediaUrl(avatar) : ''
}

function getMessageAvatar(msg: MessageItem) {
  if (isSelfMessage(msg)) return currentUserAvatar.value
  return getAvatarUrl(msg.senderAvatar || selectedUser.value?.avatar)
}

const totalUnread = computed(() =>
  conversations.value.reduce((sum, c) => sum + c.unreadCount, 0),
)

const filteredConversations = computed(() => {
  const q = searchQuery.value.trim().toLowerCase()
  if (!q) return conversations.value
  return conversations.value.filter(
    (c) =>
      c.username.toLowerCase().includes(q) ||
      c.lastMessage.toLowerCase().includes(q),
  )
})

const selectedUserOnline = computed(() => selectedUser.value?.isOnline ?? false)

async function refreshPresence(userId: number) {
  try {
    const presence = await getUserPresence(userId)
    if (selectedUser.value?.userId === userId) {
      selectedUser.value = { ...selectedUser.value, isOnline: presence.isOnline }
    }
    const idx = conversations.value.findIndex((c) => c.userId === userId)
    if (idx >= 0) {
      conversations.value[idx] = { ...conversations.value[idx], isOnline: presence.isOnline }
    }
  } catch {
    /* ignore */
  }
}

function isImageMessage(content: string) {
  return content.startsWith('[img]')
}

function getMessageImageUrl(content: string) {
  return resolveMediaUrl(content.replace('[img]', ''))
}

function isFileMessage(content: string) {
  return content.startsWith('[file]')
}

function getFileLabel(content: string) {
  return content.replace('[file]', '').replace(/\s*\([^)]+\)$/, '')
}

function getFileUrl(content: string) {
  const match = content.match(/\((\/uploads[^)]+|https?:\/\/[^)]+)\)/)
  return match ? resolveMediaUrl(match[1]) : '#'
}

async function loadConversations() {
  loading.value = true
  try {
    conversations.value = await getConversations()
  } catch (err) {
    console.error('加载会话失败', err)
  } finally {
    loading.value = false
  }
}

async function selectConversation(user: ConversationItem) {
  selectedUser.value = user
  loading.value = true
  try {
    messages.value = await getConversation(user.userId)
    await markAsRead(user.userId)
    user.unreadCount = 0
    await loadConversations()
    await refreshPresence(user.userId)
    notifyMessagesRead()
  } catch (err) {
    console.error('加载消息失败', err)
  } finally {
    loading.value = false
  }
}

async function openConversationByUserId(userId: number) {
  let user = conversations.value.find((c) => c.userId === userId)
  if (!user) {
    try {
      const brief = await getUserBrief(userId)
      user = {
        userId: brief.userId,
        username: brief.username,
        avatar: '',
        lastMessage: '',
        lastTime: new Date().toISOString(),
        unreadCount: 0,
        isOnline: false,
      }
    } catch {
      user = {
        userId,
        username: `用户${userId}`,
        avatar: '',
        lastMessage: '',
        lastTime: new Date().toISOString(),
        unreadCount: 0,
        isOnline: false,
      }
    }
  }
  await selectConversation(user)
}

function goToUserProfile() {
  if (!selectedUser.value) return
  router.push({ name: 'user-shop', params: { id: String(selectedUser.value.userId) } })
}

async function handleSend(content?: string) {
  const text = (content ?? newMessage.value).trim()
  if (!text || !selectedUser.value || sending.value) return
  sending.value = true
  try {
    await sendMessage(selectedUser.value.userId, text)
    newMessage.value = ''
    replyingTo.value = null
    showEmoji.value = false
    await selectConversation(selectedUser.value)
    await loadConversations()
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '发送消息失败')
  } finally {
    sending.value = false
  }
}

function appendEmoji(emoji: string) {
  newMessage.value += emoji
  showEmoji.value = false
}

async function handleImageUpload(event: Event) {
  const input = event.target as HTMLInputElement
  const file = input.files?.[0]
  if (!file || !selectedUser.value) return
  sending.value = true
  try {
    const formData = new FormData()
    formData.append('file', file)
    const result = await uploadImage(formData)
    if (!result.url) {
      throw new Error('上传成功但未返回图片地址')
    }
    await sendMessage(selectedUser.value.userId, `[img]${result.url}`)
    await selectConversation(selectedUser.value)
    await loadConversations()
    ElMessage.success('图片已发送')
  } catch (err) {
    ElMessage.error(err instanceof Error ? err.message : '图片发送失败')
  } finally {
    sending.value = false
    input.value = ''
  }
}

function formatTime(time: string) {
  const date = parseApiDate(time)
  const now = new Date()
  const diff = now.getTime() - date.getTime()
  const days = Math.floor(diff / (1000 * 60 * 60 * 24))
  
  if (days === 0) {
    return date.toLocaleTimeString('zh-CN', { hour: '2-digit', minute: '2-digit' })
  } else if (days === 1) {
    return '昨天'
  } else if (days < 7) {
    return `${days}天前`
  } else {
    return date.toLocaleDateString('zh-CN')
  }
}

function isSelfMessage(msg: MessageItem) {
  return msg.senderId === currentUserId
}

function cancelReply() {
  replyingTo.value = null
}

onMounted(async () => {
  await refreshCurrentUserAvatar()
  window.addEventListener('profile-updated', loadCurrentUserAvatar)
  await loadConversations()
  const targetId = route.query.userId
  if (targetId) {
    await openConversationByUserId(Number(targetId))
  }
  presenceTimer = setInterval(() => {
    if (selectedUser.value) {
      void refreshPresence(selectedUser.value.userId)
    }
  }, 30000)
})

onUnmounted(() => {
  window.removeEventListener('profile-updated', loadCurrentUserAvatar)
  if (presenceTimer) clearInterval(presenceTimer)
})
</script>

<template>
  <div class="messages-page">
    <div class="messages-container">
      <div class="conversation-panel">
        <div class="panel-header">
          <div class="header-left">
            <div class="header-icon-wrapper">
              <el-icon class="header-icon"><User /></el-icon>
            </div>
            <h2 class="header-title">私信</h2>
            <span v-if="totalUnread > 0" class="conversation-count">{{ totalUnread }}</span>
          </div>
          <div class="header-actions">
            <button class="action-btn search-btn" title="搜索">
              <el-icon class="action-icon"><Search /></el-icon>
            </button>
            <button class="action-btn" title="更多">
              <svg class="action-icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                <circle cx="12" cy="12" r="1"/>
                <circle cx="12" cy="5" r="1"/>
                <circle cx="12" cy="19" r="1"/>
              </svg>
            </button>
          </div>
        </div>

        <div class="search-bar">
          <el-icon class="search-icon"><Search /></el-icon>
          <input
            v-model="searchQuery"
            link
            placeholder="搜索会话..."
            class="search-input"
          />
          <div class="search-glow"></div>
        </div>

        <div class="conversation-list">
          <div v-if="loading" class="loading-state">
            <el-skeleton animated :rows="3" />
          </div>
          <div v-else-if="filteredConversations.length === 0" class="empty-state">
            <div class="empty-icon-wrapper">
              <el-icon class="empty-icon"><Search /></el-icon>
            </div>
            <p class="empty-title">{{ searchQuery.trim() ? '未找到相关会话' : '暂无消息' }}</p>
            <p class="empty-desc">{{ searchQuery.trim() ? '换个关键词试试' : '开始与其他用户交流吧' }}</p>
          </div>
          <div
            v-for="conv in filteredConversations"
            :key="conv.userId"
            :class="['conversation-item', { active: selectedUser?.userId === conv.userId }]"
            @click="selectConversation(conv)"
          >
            <div class="avatar-wrapper">
              <div class="avatar">
                <img
                  v-if="getAvatarUrl(conv.avatar)"
                  :src="getAvatarUrl(conv.avatar)"
                  :alt="conv.username"
                  class="avatar-img"
                />
                <el-icon v-else class="avatar-icon"><User /></el-icon>
              </div>
              <div v-if="conv.isOnline" class="online-status"></div>
              <el-badge 
                v-if="conv.unreadCount > 0" 
                :value="conv.unreadCount" 
                class="unread-badge" 
                type="danger"
              />
            </div>
            <div class="conversation-info">
              <div class="conversation-header">
                <span class="username">{{ conv.username }}</span>
                <span class="message-time">{{ formatTime(conv.lastTime) }}</span>
              </div>
              <p class="last-message">{{ conv.lastMessage }}</p>
            </div>
            <div class="conversation-arrow">
              <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                <path d="M9 18l6-6-6-6" />
              </svg>
            </div>
          </div>
        </div>
      </div>

      <div class="chat-panel">
        <div v-if="!selectedUser" class="chat-empty-state">
          <div class="empty-illustration">
            <div class="illustration-bg"></div>
            <ChatDotRound class="illustration-icon" />
          </div>
          <h3 class="empty-title">选择一个会话</h3>
          <p class="empty-desc">点击左侧会话开始聊天</p>
        </div>
        <div v-else class="chat-content">
          <div class="chat-header">
            <div class="header-left">
              <div class="avatar-wrapper">
                <div class="avatar large">
                  <img
                    v-if="getAvatarUrl(selectedUser.avatar)"
                    :src="getAvatarUrl(selectedUser.avatar)"
                    :alt="selectedUser.username"
                    class="avatar-img"
                  />
                  <el-icon v-else class="avatar-icon"><User /></el-icon>
                </div>
                <div v-if="selectedUserOnline" class="online-status"></div>
              </div>
              <div class="user-info">
                <h3 class="user-name">{{ selectedUser.username }}</h3>
                <span class="user-status" :class="{ online: selectedUserOnline }">
                  {{ selectedUserOnline ? '在线' : '离线' }}
                </span>
              </div>
            </div>
            <div class="header-actions">
              <button class="action-btn" title="查看对方主页" @click="goToUserProfile">
                <el-icon class="action-icon"><MoreFilled /></el-icon>
              </button>
            </div>
          </div>

          <div class="messages-wrapper">
            <div v-if="loading" class="loading-messages">
              <el-skeleton animated :rows="5" />
            </div>
            <div v-else-if="messages.length === 0" class="empty-chat">
              <div class="start-chat">
                <ChatDotRound class="start-icon" />
                <p>开始与 {{ selectedUser.username }} 聊天吧</p>
              </div>
            </div>
            <div class="messages-list">
              <div
                v-for="msg in messages"
                :key="msg.messageId"
                :class="['message-wrapper', { self: isSelfMessage(msg) }]"
              >
                <div class="message-avatar">
                  <div class="avatar">
                    <img
                      v-if="getMessageAvatar(msg)"
                      :src="getMessageAvatar(msg)"
                      :alt="isSelfMessage(msg) ? '我' : selectedUser?.username"
                      class="avatar-img"
                    />
                    <el-icon v-else class="avatar-icon"><User /></el-icon>
                  </div>
                </div>
                <div class="message-content-wrapper">
                  <div 
                    :class="['message-bubble', { self: isSelfMessage(msg) }]"
                    @contextmenu.prevent="replyingTo = msg"
                  >
                    <div v-if="!isSelfMessage(msg)" class="message-header">
                      <span class="sender-name">{{ selectedUser.username }}</span>
                    </div>
                    <img
                      v-if="isImageMessage(msg.content)"
                      :src="getMessageImageUrl(msg.content)"
                      alt="图片消息"
                      class="message-image"
                    />
                    <a
                      v-else-if="isFileMessage(msg.content)"
                      :href="getFileUrl(msg.content)"
                      target="_blank"
                      rel="noopener"
                      class="message-file"
                    >
                      📎 {{ getFileLabel(msg.content) }}
                    </a>
                    <p v-else class="message-text">{{ msg.content }}</p>
                    <div class="message-footer">
                      <span class="message-time">{{ formatTime(msg.createdAt) }}</span>
                      <div v-if="isSelfMessage(msg)" class="message-status">
                        <CircleCheck class="status-icon" />
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>

          <div v-if="replyingTo" class="reply-preview">
            <button class="cancel-reply" @click="cancelReply">
              <svg class="cancel-icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                <path d="M18 6L6 18M6 6l12 12" />
              </svg>
            </button>
            <span class="reply-label">回复 {{ selectedUser.username }}:</span>
            <span class="reply-content">{{ replyingTo.content }}</span>
          </div>

          <div class="chat-input-area">
            <input ref="imageInputRef" type="file" accept="image/*" hidden @change="handleImageUpload" />
            <div class="input-tools">
              <button class="tool-btn" title="图片" type="button" @click="imageInputRef?.click()">
                <el-icon class="tool-icon"><Picture /></el-icon>
              </button>
              <el-popover v-model:visible="showEmoji" placement="top" :width="296" trigger="click">
                <template #reference>
                  <button class="tool-btn emoji-tool-btn" title="表情" type="button">
                    <span class="emoji-trigger">😊</span>
                  </button>
                </template>
                <EmojiPicker @pick="appendEmoji" />
              </el-popover>
            </div>
            <div class="input-wrapper">
              <div class="input-glow"></div>
              <el-input
                v-model="newMessage"
                placeholder="输入消息..."
                class="message-input"
                @keyup.enter="handleSend()"
              />
              <el-button
                type="primary"
                class="send-btn"
                :loading="sending"
                @click="handleSend()"
                :disabled="!newMessage.trim()"
              >
                发送
              </el-button>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.messages-page {
  min-height: calc(100vh - 100px);
  padding: 8px 0 0;
  background: transparent;
}

.messages-container {
  display: flex;
  height: calc(100vh - 140px);
  min-height: 680px;
  background: var(--ct-bg-card);
  border-radius: 24px;
  box-shadow: var(--ct-shadow-lg);
  overflow: hidden;
  border: 1px solid var(--ct-border);
  position: relative;
}

.messages-container::before {
  content: '';
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  height: 2px;
  background: linear-gradient(90deg, transparent, #1890ff, #764ba2, transparent);
}

.conversation-panel {
  width: 420px;
  border-right: 1px solid var(--ct-border);
  display: flex;
  flex-direction: column;
}

.panel-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 24px;
  border-bottom: 1px solid var(--ct-border);
  background: linear-gradient(135deg, rgba(24, 144, 255, 0.08), rgba(118, 75, 162, 0.05));
}

.header-left {
  display: flex;
  align-items: center;
  gap: 12px;
}

.header-icon-wrapper {
  width: 40px;
  height: 40px;
  background: linear-gradient(135deg, #1890ff, #764ba2);
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.header-icon {
  font-size: 20px;
  color: white;
}

.header-title {
  font-size: 18px;
  font-weight: 700;
  color: var(--ct-text-primary);
  margin: 0;
}

.conversation-count {
  padding: 4px 10px;
  background: rgba(24, 144, 255, 0.15);
  border-radius: 12px;
  font-size: 12px;
  color: #1890ff;
  font-weight: 500;
}

.header-actions {
  display: flex;
  gap: 8px;
}

.action-btn {
  width: 38px;
  height: 38px;
  border: none;
  background: rgba(255, 255, 255, 0.05);
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  transition: all 0.3s ease;
}

.action-btn:hover {
  background: rgba(24, 144, 255, 0.15);
}

.action-icon {
  font-size: 18px;
  color: var(--ct-text-secondary);
}

.search-bar {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 16px 24px;
  position: relative;
}

.search-glow {
  position: absolute;
  inset: 12px;
  border-radius: 14px;
  background: linear-gradient(135deg, rgba(24, 144, 255, 0.1), rgba(118, 75, 162, 0.1));
  opacity: 0;
  transition: opacity 0.3s ease;
  pointer-events: none;
  z-index: 0;
}

.search-bar:focus-within .search-glow {
  opacity: 1;
}

.search-icon {
  font-size: 16px;
  color: var(--ct-text-placeholder);
  flex-shrink: 0;
  position: relative;
  z-index: 1;
}

.search-input {
  flex: 1;
  background: rgba(255, 255, 255, 0.9);
  border: 1px solid rgba(139, 92, 246, 0.2);
  border-radius: 14px;
  padding: 12px 16px;
  color: #334155;
  font-size: 14px;
  outline: none;
  transition: all 0.3s ease;
  position: relative;
  z-index: 1;
}

.search-input:focus {
  border-color: #1890ff;
}

.search-input::placeholder {
  color: var(--ct-text-placeholder);
}

.conversation-list {
  flex: 1;
  overflow-y: auto;
  padding: 8px;
}

.loading-state {
  padding: 16px;
}

.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 80px 20px;
  color: var(--ct-text-secondary);
}

.empty-icon-wrapper {
  width: 100px;
  height: 100px;
  background: linear-gradient(135deg, rgba(24, 144, 255, 0.1), rgba(118, 75, 162, 0.1));
  border-radius: 32px;
  display: flex;
  align-items: center;
  justify-content: center;
  margin-bottom: 20px;
}

.empty-icon,
.illustration-icon,
.start-icon,
.action-icon {
  width: 1em;
  height: 1em;
  flex-shrink: 0;
}

.empty-icon {
  font-size: 48px;
  color: var(--ct-primary);
}

.empty-title {
  font-size: 16px;
  font-weight: 600;
  margin: 0 0 8px;
  color: var(--ct-text-primary);
}

.empty-desc {
  font-size: 14px;
  margin: 0;
}

.conversation-item {
  display: flex;
  align-items: center;
  gap: 14px;
  padding: 16px;
  border-radius: 16px;
  cursor: pointer;
  transition: all 0.3s ease;
  margin-bottom: 4px;
  position: relative;
}

.conversation-item:hover {
  background: var(--ct-bg-card-hover);
  transform: translateX(6px);
}

.conversation-item.active {
  background: linear-gradient(135deg, rgba(24, 144, 255, 0.12), rgba(118, 75, 162, 0.08));
  border: 1px solid rgba(24, 144, 255, 0.15);
}

.avatar-wrapper {
  position: relative;
  flex-shrink: 0;
}

.avatar {
  width: 52px;
  height: 52px;
  border-radius: 50%;
  background: linear-gradient(135deg, #1890ff, #764ba2);
  display: flex;
  align-items: center;
  justify-content: center;
  position: relative;
}

.avatar.large {
  width: 56px;
  height: 56px;
}

.avatar-icon {
  font-size: 24px;
  color: white;
}

.avatar-img {
  width: 100%;
  height: 100%;
  border-radius: 50%;
  object-fit: cover;
}

.online-status {
  position: absolute;
  bottom: 2px;
  right: 2px;
  width: 12px;
  height: 12px;
  background: #10b981;
  border-radius: 50%;
  border: 2px solid var(--ct-bg-card);
}

.unread-badge {
  --el-badge-font-size: 11px;
  --el-badge-padding: 0 6px;
  position: absolute;
  top: -4px;
  right: -4px;
}

.conversation-info {
  flex: 1;
  min-width: 0;
}

.conversation-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 6px;
}

.username {
  font-weight: 600;
  font-size: 15px;
  color: var(--ct-text-primary);
}

.message-time {
  font-size: 12px;
  color: var(--ct-text-placeholder);
}

.last-message {
  font-size: 13px;
  color: var(--ct-text-secondary);
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  margin: 0;
}

.conversation-arrow {
  width: 20px;
  height: 20px;
  color: var(--ct-text-placeholder);
  opacity: 0;
  transition: opacity 0.3s ease;
}

.conversation-item:hover .conversation-arrow,
.conversation-item.active .conversation-arrow {
  opacity: 1;
}

.chat-panel {
  flex: 1;
  display: flex;
  flex-direction: column;
}

.chat-empty-state {
  flex: 1;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  color: var(--ct-text-secondary);
}

.empty-illustration {
  position: relative;
  width: 160px;
  height: 160px;
  margin-bottom: 24px;
}

.illustration-bg {
  position: absolute;
  inset: 0;
  background: radial-gradient(circle, rgba(24, 144, 255, 0.1) 0%, transparent 70%);
  border-radius: 48px;
}

.illustration-icon {
  position: relative;
  font-size: 72px;
  color: var(--ct-primary);
}

.chat-content {
  display: flex;
  flex-direction: column;
  height: 100%;
}

.chat-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 20px 24px;
  border-bottom: 1px solid var(--ct-border);
  background: linear-gradient(135deg, rgba(24, 144, 255, 0.08), rgba(118, 75, 162, 0.05));
}

.user-info {
  display: flex;
  flex-direction: column;
  gap: 4px;
  margin-left: 14px;
}

.user-name {
  font-size: 16px;
  font-weight: 600;
  color: var(--ct-text-primary);
  margin: 0;
}

.user-status {
  font-size: 12px;
  color: #94a3b8;
}

.user-status.online {
  color: var(--ct-success);
}

.messages-wrapper {
  flex: 1;
  overflow-y: auto;
  padding: 24px;
  background: linear-gradient(180deg, var(--ct-bg-card) 0%, rgba(24, 144, 255, 0.02) 100%);
}

.loading-messages {
  padding: 16px;
}

.empty-chat {
  display: flex;
  align-items: center;
  justify-content: center;
  height: 100%;
}

.start-chat {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 16px;
  color: var(--ct-text-secondary);
}

.start-icon {
  font-size: 56px;
  color: var(--ct-primary);
  opacity: 0.5;
}

.start-chat p {
  font-size: 15px;
  margin: 0;
}

.messages-list {
  display: flex;
  flex-direction: column;
  gap: 24px;
}

.message-wrapper {
  display: flex;
  gap: 14px;
}

.message-wrapper.self {
  flex-direction: row-reverse;
}

.message-avatar {
  flex-shrink: 0;
}

.message-avatar .avatar {
  width: 44px;
  height: 44px;
  background: linear-gradient(135deg, #64748b, #475569);
}

.message-wrapper.self .message-avatar .avatar {
  background: linear-gradient(135deg, #1890ff, #764ba2);
}

.message-content-wrapper {
  max-width: 70%;
}

.message-bubble {
  background: var(--ct-bg-secondary);
  border-radius: 24px 24px 24px 8px;
  padding: 16px 20px;
  position: relative;
  box-shadow: var(--ct-shadow-sm);
  border: 1px solid rgba(255, 255, 255, 0.04);
}

.message-bubble.self {
  background: linear-gradient(135deg, #1890ff, #0050b3);
  border-radius: 24px 24px 8px 24px;
  border: none;
}

.message-header {
  margin-bottom: 8px;
}

.sender-name {
  font-size: 12px;
  font-weight: 600;
  color: var(--ct-text-secondary);
}

.message-text {
  font-size: 15px;
  line-height: 1.6;
  margin: 0 0 10px;
  color: var(--ct-text-primary);
}

.message-image {
  max-width: 200px;
  max-height: 200px;
  border-radius: 10px;
  margin-bottom: 8px;
  display: block;
}

.message-file {
  display: inline-block;
  margin-bottom: 8px;
  color: #6366f1;
  text-decoration: none;
  font-size: 14px;
}

.message-file:hover {
  text-decoration: underline;
}

.tool-icon {
  width: 20px;
  height: 20px;
  font-size: 18px;
}

.messages-page :deep(.avatar-icon),
.messages-page :deep(.header-icon),
.messages-page :deep(.action-icon),
.messages-page :deep(.start-icon),
.messages-page :deep(.illustration-icon),
.messages-page :deep(.empty-icon) {
  width: 1em;
  height: 1em;
}

.message-bubble.self .message-text {
  color: white;
}

.message-footer {
  display: flex;
  align-items: center;
  justify-content: flex-end;
  gap: 8px;
}

.message-bubble .message-footer {
  justify-content: flex-start;
}

.message-time {
  font-size: 11px;
  color: var(--ct-text-placeholder);
}

.message-bubble.self .message-time {
  color: rgba(255, 255, 255, 0.7);
}

.message-status {
  display: flex;
  align-items: center;
}

.status-icon {
  font-size: 14px;
  color: #10b981;
}

.reply-preview {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px 24px;
  background: rgba(24, 144, 255, 0.08);
  border-top: 1px solid var(--ct-border);
  border-bottom: 1px solid var(--ct-border);
}

.cancel-reply {
  width: 28px;
  height: 28px;
  border: none;
  background: rgba(255, 255, 255, 0.1);
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  transition: all 0.3s ease;
}

.cancel-reply:hover {
  background: rgba(239, 68, 68, 0.2);
}

.cancel-icon {
  font-size: 14px;
  color: var(--ct-text-secondary);
}

.reply-label {
  font-size: 13px;
  color: #1890ff;
  font-weight: 500;
}

.reply-content {
  font-size: 14px;
  color: var(--ct-text-primary);
  flex: 1;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.chat-input-area {
  padding: 16px 24px;
  border-top: 1px solid var(--ct-border);
  background: var(--ct-bg-card);
}

.input-tools {
  display: flex;
  gap: 12px;
  margin-bottom: 14px;
}

.tool-btn {
  width: 40px;
  height: 40px;
  border: none;
  background: var(--ct-bg-secondary);
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  transition: all 0.3s ease;
}

.tool-btn:hover {
  background: rgba(24, 144, 255, 0.15);
}

.tool-icon {
  font-size: 18px;
  color: var(--ct-text-secondary);
}

.emoji-trigger {
  font-size: 20px;
  line-height: 1;
}

.emoji-tool-btn:hover {
  background: rgba(251, 191, 36, 0.2);
}

.input-wrapper {
  display: flex;
  gap: 14px;
  position: relative;
}

.input-glow {
  position: absolute;
  inset: -2px;
  border-radius: 26px;
  background: linear-gradient(135deg, #1890ff, #764ba2);
  opacity: 0;
  transition: opacity 0.3s ease;
  z-index: 0;
}

.input-wrapper:focus-within .input-glow {
  opacity: 0.3;
}

.message-input {
  flex: 1;
  background: var(--ct-bg-secondary);
  border: 1px solid var(--ct-border);
  border-radius: 24px;
  z-index: 1;
}

.send-btn {
  background: linear-gradient(135deg, #1890ff, #0050b3);
  border: none;
  border-radius: 24px;
  padding: 14px 28px;
  font-weight: 600;
  box-shadow: 0 4px 20px rgba(24, 144, 255, 0.3);
  transition: all 0.3s ease;
  z-index: 1;
}

.send-btn:hover:not(:disabled) {
  transform: translateY(-2px);
  box-shadow: 0 6px 24px rgba(24, 144, 255, 0.4);
}

.send-btn:disabled {
  opacity: 0.5;
}

@media (max-width: 900px) {
  .conversation-panel {
    width: 320px;
  }
}

@media (max-width: 600px) {
  .messages-page {
    padding: 0;
  }
  
  .messages-container {
    border-radius: 0;
    height: calc(100vh - 60px);
  }
  
  .conversation-panel {
    width: 100%;
    position: absolute;
    z-index: 10;
    background: var(--ct-bg-card);
  }
  
  .chat-panel {
    width: 100%;
  }
}
</style>
