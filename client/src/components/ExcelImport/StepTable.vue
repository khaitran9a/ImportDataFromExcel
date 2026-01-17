<script setup>
import { useImportStore } from '../../stores/importStore'
import { storeToRefs } from 'pinia'
import { ref, onMounted, watch } from 'vue'
import api from '../../services/api'

const store = useImportStore()
const { connectionInfo, tables, selectedTable, dbColumns, currentStep } = storeToRefs(store)

const isLoading = ref(false)
const error = ref('')

async function fetchTables() {
    isLoading.value = true
    try {
        const res = await api.getTables(connectionInfo.value)
        tables.value = res.data
    } catch (e) {
        error.value = 'Error fetching tables: ' + (e.response?.data?.error || e.message)
    } finally {
        isLoading.value = false
    }
}

async function fetchColumns() {
    if (!selectedTable.value) return
    try {
        const res = await api.getColumns(connectionInfo.value, selectedTable.value)
        dbColumns.value = res.data
    } catch (e) {
        console.error('Failed to get columns', e)
    }
}

watch(selectedTable, () => {
    fetchColumns()
})

onMounted(() => {
    if (tables.value.length === 0) fetchTables()
})

function next() {
    if (selectedTable.value) currentStep.value = 3
}

function back() {
    currentStep.value = 1
}
</script>

<template>
  <div class="p-8">
    <h2 class="text-xl font-semibold mb-6 flex items-center gap-2">
      <span class="w-8 h-8 rounded-full bg-blue-100 dark:bg-blue-900 text-blue-600 dark:text-blue-300 flex items-center justify-center text-sm">2</span>
      Select Target Table
    </h2>
    
    <div class="max-w-2xl mx-auto space-y-6">
        <div>
            <label class="block text-sm font-medium mb-1">Target Table</label>
            <select v-model="selectedTable" class="w-full px-4 py-2 rounded-lg border dark:bg-gray-700 dark:border-gray-600 focus:ring-2 focus:ring-blue-500 outline-none bg-white text-slate-900 dark:text-white">
                <option value="" disabled>-- Select a table --</option>
                <option v-for="t in tables" :key="t" :value="t">{{ t }}</option>
            </select>
            <div v-if="isLoading" class="text-sm text-blue-500 mt-2">Loading tables...</div>
        </div>

        <div v-if="selectedTable" class="bg-gray-50 dark:bg-gray-700/50 rounded-lg p-4 border dark:border-gray-600">
             <h3 class="text-sm font-semibold mb-3 text-slate-500">Columns in {{ selectedTable }}</h3>
             <div class="flex flex-wrap gap-2">
                 <span v-for="col in dbColumns" :key="col.name" class="px-2 py-1 bg-white dark:bg-gray-800 rounded border dark:border-gray-600 text-xs text-slate-600 dark:text-slate-300 flex items-center gap-1">
                     <span class="font-medium">{{ col.name }}</span>
                     <span class="opacity-50">({{ col.dataType }})</span>
                 </span>
             </div>
        </div>
    </div>
    
    <div class="mt-8 flex justify-between pt-6 border-t dark:border-gray-700">
      <button @click="back" class="px-6 py-2 text-slate-500 hover:text-slate-700 dark:text-slate-400 dark:hover:text-slate-200">Back</button>
      <button @click="next" :disabled="!selectedTable" class="px-6 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50">Next Step</button>
    </div>
  </div>
</template>
