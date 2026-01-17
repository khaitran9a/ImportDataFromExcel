<script setup>
import { useImportStore } from '../../stores/importStore'
import { storeToRefs } from 'pinia'
import { computed, ref } from 'vue'
import { Database, Table, FileSpreadsheet, ArrowLeftRight, Play, CheckCircle } from 'lucide-vue-next'
import StepDatabase from './StepDatabase.vue'
import StepTable from './StepTable.vue'
import StepUpload from './StepUpload.vue'
import StepMapping from './StepMapping.vue'
import StepPreview from './StepPreview.vue'

const store = useImportStore()
const { currentStep } = storeToRefs(store)

const steps = [
  { id: 1, title: 'Database', icon: Database },
  { id: 2, title: 'Select Table', icon: Table },
  { id: 3, title: 'Upload Excel', icon: FileSpreadsheet },
  { id: 4, title: 'Map Columns', icon: ArrowLeftRight },
  { id: 5, title: 'Preview & Import', icon: Play },
]

const currentComponent = computed(() => {
  switch (currentStep.value) {
    case 1: return StepDatabase
    case 2: return StepTable
    case 3: return StepUpload
    case 4: return StepMapping
    case 5: return StepPreview
    default: return StepDatabase
  }
})
</script>

<template>
  <div class="max-w-6xl mx-auto px-4 py-8">
    <!-- Header -->
    <div class="mb-8 text-center">
      <h1 class="text-3xl font-bold bg-clip-text text-transparent bg-gradient-to-r from-blue-600 to-indigo-600 dark:from-blue-400 dark:to-indigo-400">
        Excel to SQL Server Import
      </h1>
      <p class="text-slate-500 dark:text-slate-400 mt-2">Import data from Excel to SQL Server effortlessly</p>
    </div>

    <!-- Stepper -->
    <div class="mb-8 overflow-x-auto">
      <div class="flex items-center justify-between min-w-[600px] relative">
        <!-- Progress Line -->
        <div class="absolute top-1/2 left-0 w-full h-1 bg-gray-200 dark:bg-gray-700 -z-10 transform -translate-y-1/2 rounded-full"></div>
        <div 
          class="absolute top-1/2 left-0 h-1 bg-blue-600 dark:bg-blue-500 -z-10 transform -translate-y-1/2 rounded-full transition-all duration-500"
          :style="{ width: `${((currentStep - 1) / (steps.length - 1)) * 100}%` }"
        ></div>

        <div v-for="step in steps" :key="step.id" class="flex flex-col items-center gap-2 cursor-pointer" @click="step.id < currentStep ? currentStep = step.id : null">
          <div 
            class="w-10 h-10 rounded-full flex items-center justify-center transition-all duration-300 border-2"
            :class="[
              currentStep === step.id 
                ? 'bg-blue-600 border-blue-600 text-white shadow-lg shadow-blue-500/30' 
                : currentStep > step.id 
                  ? 'bg-green-500 border-green-500 text-white'
                  : 'bg-white dark:bg-gray-800 border-gray-300 dark:border-gray-600 text-gray-400'
            ]"
          >
            <CheckCircle v-if="currentStep > step.id" class="w-5 h-5" />
            <component v-else :is="step.icon" class="w-5 h-5" />
          </div>
          <span 
            class="text-sm font-medium transition-colors duration-300"
            :class="currentStep >= step.id ? 'text-slate-900 dark:text-slate-200' : 'text-slate-400 dark:text-slate-500'"
          >
            {{ step.title }}
          </span>
        </div>
      </div>
    </div>

    <!-- Content -->
    <div class="bg-white dark:bg-gray-800 rounded-2xl shadow-xl border border-gray-100 dark:border-gray-700 overflow-hidden min-h-[500px] flex flex-col">
      <Transition name="fade" mode="out-in">
        <component :is="currentComponent" />
      </Transition>
    </div>
    
     <!-- Footer (Status) -->
    <div class="mt-4 text-center text-sm text-slate-400">
        Ready to process
    </div>
  </div>
</template>

<style scoped>
.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.3s ease;
}

.fade-enter-from,
.fade-leave-to {
  opacity: 0;
}
</style>
