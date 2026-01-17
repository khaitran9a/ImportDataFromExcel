<script setup>
import { useImportStore } from '../../stores/importStore'
import { storeToRefs } from 'pinia'
import { ref, watch } from 'vue'
import api from '../../services/api'

const store = useImportStore()
const { excelFile, sheets, selectedSheet, currentStep, excelHeaders } = storeToRefs(store)

const uploading = ref(false)
const error = ref('')
const filePath = ref('') // Temporary local ref or store? Store needs it for ImportRequest. 
// Store needs filePath actually. `excelFile` is the File object, but backend needs path on server (from upload response).
// I should add `serverFilePath` to store.

async function handleFileUpload(event) {
    const file = event.target.files[0]
    if (!file) return
    
    uploading.value = true
    error.value = ''
    
    try {
        const formData = new FormData()
        formData.append('file', file)
        
        const res = await api.uploadFile(formData)
        // Store metadata
        excelFile.value = { name: file.name, size: file.size, path: res.data.filePath }
        sheets.value = res.data.sheets
        if (sheets.value.length > 0) selectedSheet.value = sheets.value[0]
        
    } catch (e) {
        error.value = 'Upload failed: ' + (e.response?.data?.error || e.message)
    } finally {
        uploading.value = false
    }
}

async function fetchHeaders() {
    if (!excelFile.value?.path || !selectedSheet.value) return
    try {
        const res = await api.getPreview(excelFile.value.path, selectedSheet.value)
        excelHeaders.value = res.data.headers
    } catch (e) {
        console.error('Failed to fetch headers', e)
    }
}

watch(selectedSheet, fetchHeaders)

// Also fetch on initial if already selected (e.g. back navigation)
watch(() => excelFile.value, () => {
    if(excelFile.value && selectedSheet.value) fetchHeaders()
}, { immediate: true })


function next() {
    if (excelFile.value && selectedSheet.value) currentStep.value = 4
}
function back() { currentStep.value = 2 }
</script>

<template>
  <div class="p-8">
     <h2 class="text-xl font-semibold mb-6 flex items-center gap-2">
      <span class="w-8 h-8 rounded-full bg-blue-100 dark:bg-blue-900 text-blue-600 dark:text-blue-300 flex items-center justify-center text-sm">3</span>
      Upload Excel File
    </h2>

    <div class="max-w-xl mx-auto space-y-6">
        <div class="border-2 border-dashed border-gray-300 dark:border-gray-600 rounded-xl p-10 text-center hover:bg-gray-50 dark:hover:bg-gray-800/50 transition-colors cursor-pointer relative">
            <input type="file" accept=".xlsx, .xls" class="absolute inset-0 w-full h-full opacity-0 cursor-pointer" @change="handleFileUpload" />
            <div class="flex flex-col items-center gap-3">
                 <div v-if="uploading" class="animate-spin w-8 h-8 border-4 border-blue-500 border-t-transparent rounded-full"></div>
                 <svg v-else-if="!excelFile" xmlns="http://www.w3.org/2000/svg" width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" class="text-slate-400"><path d="M14.5 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V7.5L14.5 2z"/><polyline points="14 2 14 8 20 8"/></svg>
                 <svg v-else xmlns="http://www.w3.org/2000/svg" width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" class="text-green-500"><path d="M14.5 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V7.5L14.5 2z"/><polyline points="14 2 14 8 20 8"/></svg>
                 
                 <div v-if="!excelFile && !uploading">
                    <p class="font-medium">Click to upload or drag file here</p>
                    <p class="text-sm text-slate-400 mt-1">Supports .xlsx, .xls</p>
                 </div>
                 <div v-if="excelFile">
                    <p class="font-medium text-blue-600">{{ excelFile.name }}</p>
                    <p class="text-sm text-slate-400 mt-1">{{ (excelFile.size / 1024 / 1024).toFixed(2) }} MB</p>
                 </div>
            </div>
        </div>

        <div v-if="error" class="text-red-500 text-center">{{ error }}</div>

        <div v-if="excelFile && sheets.length > 0">
             <label class="block text-sm font-medium mb-1">Select Sheet</label>
             <select v-model="selectedSheet" class="w-full px-4 py-2 rounded-lg border dark:bg-gray-700 dark:border-gray-600">
                 <option v-for="sheet in sheets" :key="sheet" :value="sheet">{{ sheet }}</option>
             </select>
        </div>
    </div>

    <div class="mt-8 flex justify-between pt-6 border-t dark:border-gray-700">
      <button @click="back" class="px-6 py-2 text-slate-500 hover:text-slate-700">Back</button>
      <button @click="next" :disabled="!excelFile || !selectedSheet" class="px-6 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50">Next Step</button>
    </div>
  </div>
</template>
