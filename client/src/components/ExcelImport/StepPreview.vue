<script setup>
import { useImportStore } from '../../stores/importStore'
import { storeToRefs } from 'pinia'
import { ref, onMounted } from 'vue'
import api from '../../services/api'

const store = useImportStore()
const { currentStep, excelFile, selectedSheet, previewData, mapping, connectionInfo, selectedTable, importOptions, importResult } = storeToRefs(store)

const isImporting = ref(false)
const error = ref('')

async function fetchPreview() {
    try {
        const res = await api.getPreview(excelFile.value.path, selectedSheet.value)
        previewData.value = res.data
    } catch (e) {
        error.value = 'Preview failed: ' + (e.response?.data?.error || e.message)
    }
}

async function runImport() {
    isImporting.value = true
    importResult.value = null
    try {
        const request = {
            connection: connectionInfo.value,
            tableName: selectedTable.value,
            filePath: excelFile.value.path,
            sheetName: selectedSheet.value,
            mapping: mapping.value,
            options: importOptions.value
        }
        const res = await api.importData(request)
        importResult.value = res.data
    } catch (e) {
         error.value = 'Import failed: ' + (e.response?.data?.error || e.message)
    } finally {
        isImporting.value = false
    }
}

onMounted(() => {
    fetchPreview()
})

function back() { currentStep.value = 4 }
</script>

<template>
  <div class="p-8">
    <h2 class="text-xl font-semibold mb-6 flex items-center gap-2">
      <span class="w-8 h-8 rounded-full bg-blue-100 dark:bg-blue-900 text-blue-600 dark:text-blue-300 flex items-center justify-center text-sm">5</span>
      Preview & Import
    </h2>

    <div v-if="error" class="bg-red-50 text-red-600 p-4 rounded mb-4">{{ error }}</div>

     <!-- Options -->
     <div v-if="!importResult" class="flex gap-6 mb-8 text-sm p-4 bg-gray-50 dark:bg-gray-700/50 rounded-lg">
         <label class="flex items-center gap-2 cursor-pointer select-none">
             <input type="checkbox" v-model="importOptions.continueOnError" class="text-blue-600 w-4 h-4 rounded">
             Continue on Error
         </label>
          <label class="flex items-center gap-2 cursor-pointer select-none">
             <input type="checkbox" v-model="importOptions.deleteFileAfter" class="text-blue-600 w-4 h-4 rounded">
             Delete file after import
         </label>
     </div>

     <!-- Preview Table -->
     <div v-if="!importResult && previewData.headers && previewData.headers.length > 0" class="mb-6">
         <h3 class="text-xs uppercase font-bold text-slate-400 mb-3 tracking-wider">Data Preview</h3>
         <div class="overflow-x-auto border rounded-xl dark:border-gray-700 shadow-sm">
             <table class="w-full text-sm text-left whitespace-nowrap">
                 <thead class="bg-gray-50 dark:bg-gray-800 text-slate-500">
                     <tr>
                         <th v-for="h in previewData.headers" :key="h" class="px-4 py-3 font-semibold text-xs uppercase">{{ h }}</th>
                     </tr>
                 </thead>
                 <tbody class="divide-y dark:divide-gray-700">
                     <tr v-for="(row, idx) in previewData.rows" :key="idx" class="hover:bg-gray-50 dark:hover:bg-gray-800/50 transition-colors">
                         <td v-for="h in previewData.headers" :key="h" class="px-4 py-2 border-r last:border-0 dark:border-gray-700">{{ row[h] }}</td>
                     </tr>
                 </tbody>
             </table>
         </div>
     </div>
     
     <div v-if="!importResult && (!previewData.headers || previewData.headers.length === 0) && !error" class="text-center py-10 text-slate-400">
         Loading preview...
     </div>

     <!-- Result View -->
     <div v-if="importResult" class="py-10 text-center animate-in fade-in slide-in-from-bottom-4 duration-500">
          <div class="w-20 h-20 bg-green-100 text-green-600 rounded-full flex items-center justify-center mx-auto mb-6 text-4xl shadow-green-200 shadow-xl">✓</div>
          <h3 class="text-2xl font-bold text-slate-800 dark:text-slate-100 mb-8">Import Completed Successfully</h3>
          
          <div class="grid grid-cols-3 gap-6 max-w-2xl mx-auto">
              <div class="p-6 bg-slate-50 dark:bg-gray-800 rounded-2xl border dark:border-gray-700">
                  <div class="text-3xl font-bold text-slate-800 dark:text-slate-100 mb-1">{{ importResult.totalRows }}</div>
                  <div class="text-xs uppercase text-slate-500 font-bold tracking-wider">Total Rows</div>
              </div>
               <div class="p-6 bg-green-50 dark:bg-green-900/10 rounded-2xl border border-green-100 dark:border-green-900/30">
                  <div class="text-3xl font-bold text-green-600">{{ importResult.inserted }}</div>
                  <div class="text-xs uppercase text-green-600 font-bold tracking-wider">Inserted</div>
              </div>
               <div class="p-6 bg-red-50 dark:bg-red-900/10 rounded-2xl border border-red-100 dark:border-red-900/30">
                  <div class="text-3xl font-bold text-red-600">{{ importResult.errors }}</div>
                  <div class="text-xs uppercase text-red-600 font-bold tracking-wider">Errors</div>
              </div>
          </div>
          
          <div v-if="importResult.errorLogs && importResult.errorLogs.length > 0" class="mt-8 text-left max-w-3xl mx-auto">
              <h4 class="text-sm font-bold text-red-600 mb-2">Error Log</h4>
              <div class="max-h-60 overflow-y-auto bg-slate-900 text-red-400 p-4 rounded-xl text-xs font-mono space-y-1">
                  <div v-for="(log, i) in importResult.errorLogs" :key="i">> {{ log }}</div>
              </div>
          </div>
     </div>

    <div class="mt-8 flex justify-between items-center pt-6 border-t dark:border-gray-700">
      <button @click="back" :disabled="isImporting" class="px-6 py-2 text-slate-500 hover:text-slate-700 font-medium">Back</button>
      
      <button v-if="!importResult" @click="runImport" :disabled="isImporting" class="px-8 py-2.5 bg-green-600 text-white rounded-lg hover:bg-green-700 shadow-lg shadow-green-600/20 flex items-center gap-2 disabled:opacity-50 disabled:shadow-none transition-all hover:scale-105 active:scale-95">
         <span v-if="isImporting" class="animate-spin w-4 h-4 border-2 border-white border-t-transparent rounded-full"></span>
         {{ isImporting ? 'Processing Import...' : 'Execute Import' }}
      </button>
      
      <button v-else @click="store.reset()" class="px-8 py-2.5 bg-slate-900 dark:bg-white text-white dark:text-slate-900 rounded-lg font-medium shadow-xl hover:shadow-2xl transition-all hover:scale-105">Start New Import</button>
    </div>
  </div>
</template>
