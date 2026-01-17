<script setup>
import { useImportStore } from '../../stores/importStore'
import { storeToRefs } from 'pinia'
import { ref, onMounted } from 'vue'

const store = useImportStore()
const { currentStep, dbColumns, excelHeaders, mapping } = storeToRefs(store)

function autoMap() {
    const newMapping = {}
    dbColumns.value.forEach(col => {
        // Find best match
        const match = excelHeaders.value.find(h => 
            h.toLowerCase() === col.name.toLowerCase() ||
            h.toLowerCase().replace(/_/g, '') === col.name.toLowerCase().replace(/_/g, '')
        )
        if (match) newMapping[col.name] = match
        else newMapping[col.name] = ''
    })
    mapping.value = newMapping
}

onMounted(() => {
    if (Object.keys(mapping.value).length === 0) autoMap()
})

function next() { currentStep.value = 5 }
function back() { currentStep.value = 3 }
</script>

<template>
  <div class="p-8">
    <div class="flex justify-between items-center mb-6">
       <h2 class="text-xl font-semibold flex items-center gap-2">
         <span class="w-8 h-8 rounded-full bg-blue-100 dark:bg-blue-900 text-blue-600 dark:text-blue-300 flex items-center justify-center text-sm">4</span>
         Map Columns
       </h2>
       <button @click="autoMap" class="text-sm text-blue-600 hover:text-blue-800 dark:text-blue-400 font-medium">↺ Auto Map</button>
    </div>

    <div class="border rounded-lg overflow-hidden dark:border-gray-700">
        <div class="grid grid-cols-2 bg-gray-50 dark:bg-gray-800 p-3 font-semibold text-sm border-b dark:border-gray-700">
            <div>Database Column</div>
            <div>Excel Header</div>
        </div>
        <div class="max-h-[400px] overflow-y-auto">
            <div v-for="col in dbColumns" :key="col.name" class="grid grid-cols-2 p-3 border-b last:border-0 dark:border-gray-700 items-center hover:bg-gray-50 dark:hover:bg-gray-700/50">
                <div class="flex flex-col">
                    <span class="font-medium flex items-center gap-1" :class="!col.isNullable ? 'text-slate-900 dark:text-slate-200' : 'text-slate-600 dark:text-slate-400'">
                        {{ col.name }} 
                        <span v-if="!col.isNullable" class="text-red-500 text-xs" title="Required">*</span>
                    </span>
                    <span class="text-xs text-slate-400">{{ col.dataType }}</span>
                </div>
                <div>
                    <select v-model="mapping[col.name]" class="w-full px-3 py-1.5 rounded border dark:bg-gray-800 dark:border-gray-600 text-sm">
                        <option value="">-- Ignore --</option>
                        <option v-for="h in excelHeaders" :key="h" :value="h">{{ h }}</option>
                    </select>
                </div>
            </div>
        </div>
    </div>
    
    <div class="mt-8 flex justify-between pt-6 border-t dark:border-gray-700">
      <button @click="back" class="px-6 py-2 text-slate-500 hover:text-slate-700">Back</button>
      <button @click="next" class="px-6 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 shadow-lg shadow-blue-600/20">Next Step</button>
    </div>
  </div>
</template>
