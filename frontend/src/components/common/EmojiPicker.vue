<script setup lang="ts">
const emojis = [
  '😀', '😊', '🥰', '😎', '🤔', '😅', '😭', '😡',
  '👍', '👏', '🙏', '💪', '🎉', '❤️', '⭐', '🔥',
  '📚', '📱', '💻', '🎧', '☕', '🍜', '⚽', '🎮',
  '✅', '❌', '💰', '🛒', '📦', '🏫', '🚲', '🌟',
]

const emit = defineEmits<{ pick: [emoji: string] }>()
</script>

<template>
  <div class="emoji-picker">
    <button
      v-for="e in emojis"
      :key="e"
      type="button"
      class="emoji-btn"
      @click="emit('pick', e)"
    >
      {{ e }}
    </button>
  </div>
</template>

<style scoped>
.emoji-picker {
  display: grid;
  grid-template-columns: repeat(8, 32px);
  gap: 4px;
  padding: 4px;
  width: 280px;
  max-width: 100%;
  box-sizing: border-box;
  overflow: hidden;
}

.emoji-btn {
  border: none;
  background: transparent;
  font-size: 22px;
  line-height: 32px;
  width: 32px;
  height: 32px;
  padding: 0;
  border-radius: 8px;
  cursor: pointer;
  transition: background 0.15s, transform 0.1s;
}

.emoji-btn:hover {
  background: rgba(139, 92, 246, 0.12);
  transform: scale(1.08);
}
</style>
