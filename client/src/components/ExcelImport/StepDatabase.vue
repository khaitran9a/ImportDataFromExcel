<script setup>
import { useImportStore } from '../../stores/importStore'
import { storeToRefs } from 'pinia'
import { ref } from 'vue'
import api from '../../services/api'

const store = useImportStore()
const { connectionInfo, isConnected, currentStep } = storeToRefs(store)
const isLoading = ref(false)
const error = ref('')

async function connect() {
  isLoading.value = true
  error.value = ''
  try {
    await api.testConnection(connectionInfo.value)
    isConnected.value = true
    error.value = ''
  } catch (e) {
    error.value = 'Failed to connect: ' + (e.response?.data?.error || e.message)
    isConnected.value = false
  } finally {
    isLoading.value = false
  }
}

function next() {
  if (isConnected.value) currentStep.value = 2
}
</script>

<template>
  <div class="p-8">
    <h2 class="text-xl font-semibold mb-6 flex items-center gap-2">
      <span class="w-8 h-8 rounded-full bg-blue-100 dark:bg-blue-900 text-blue-600 dark:text-blue-300 flex items-center justify-center text-sm">1</span>
      Database Connection
    </h2>

    <div class="grid grid-cols-1 md:grid-cols-2 gap-6 max-w-4xl mx-auto">
      <div class="space-y-4">
        <div>
          <label class="block text-sm font-medium mb-1">Server Address</label>
          <input v-model="connectionInfo.server" type="text" class="w-full px-4 py-2 rounded-lg border dark:bg-gray-700 dark:border-gray-600 focus:ring-2 focus:ring-blue-500 outline-none transition-all" placeholder="e.g. 10.0.0.200\SQL2019STD" />
        </div>
        <div>
          <label class="block text-sm font-medium mb-1">Database Name</label>
          <input v-model="connectionInfo.database" type="text" class="w-full px-4 py-2 rounded-lg border dark:bg-gray-700 dark:border-gray-600 focus:ring-2 focus:ring-blue-500 outline-none transition-all" placeholder="e.g. MY_DB" />
        </div>
        <div>
          <label class="block text-sm font-medium mb-1">Username</label>
          <input v-model="connectionInfo.username" type="text" class="w-full px-4 py-2 rounded-lg border dark:bg-gray-700 dark:border-gray-600 focus:ring-2 focus:ring-blue-500 outline-none transition-all" placeholder="sa" />
        </div>
        <div>
          <label class="block text-sm font-medium mb-1">Password</label>
          <input v-model="connectionInfo.password" type="password" class="w-full px-4 py-2 rounded-lg border dark:bg-gray-700 dark:border-gray-600 focus:ring-2 focus:ring-blue-500 outline-none transition-all" placeholder="••••••••" />
        </div>

        <div v-if="error" class="p-3 bg-red-50 dark:bg-red-900/30 text-red-600 dark:text-red-400 rounded-lg text-sm">
          {{ error }}
        </div>

        <button 
          @click="connect"
          :disabled="isLoading"
          class="w-full py-2.5 px-4 bg-gray-900 dark:bg-white text-white dark:text-gray-900 rounded-lg font-medium hover:bg-gray-800 dark:hover:bg-gray-100 transition-all disabled:opacity-50 flex items-center justify-center gap-2"
        >
          <span v-if="isLoading" class="w-4 h-4 border-2 border-current border-t-transparent rounded-full animate-spin"></span>
          {{ isConnected ? '✅ Connected' : 'Connect to Database' }}
        </button>
      </div>

      <!-- Info / Illustration -->
      <div class="hidden md:flex items-center justify-center bg-gray-50 dark:bg-gray-700/50 rounded-xl p-8 border border-dashed border-gray-200 dark:border-gray-600">
        <div class="text-center space-y-2 opacity-60">
           <svg xmlns="http://www.w3.org/2000/svg" width="64" height="64" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" class="mx-auto"><ellipse cx="12" cy="5" rx="9" ry="3"/><path d="M21 12c0 1.66-4 3-9 3s-9-1.34-9-3"/><path d="M3 5v14c0 1.66 4 3 9 3s9-1.34 9-3V5"/></svg>
           <p class="text-sm">Enter your SQL Server details to proceed.</p>
        </div>
      </div>
    </div>

    <!-- Actions -->
    <div class="mt-8 flex justify-end pt-6 border-t dark:border-gray-700">
      <button 
        @click="next"
        :disabled="!isConnected"
        class="px-6 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed flex items-center gap-2"
      >
        Next Step
        <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14"/><path d="m12 5 7 7-7 7"/></svg>
      </button>
    </div>
  </div>
</template>
