import { defineStore } from 'pinia'
import { ref } from 'vue'

export const useImportStore = defineStore('import', () => {
    // Step Control
    const currentStep = ref(1)

    // Step 1: Database
    const connectionInfo = ref({
        server: '127.0.0.1',
        database: '',
        username: 'sa',
        password: ''
    })
    const isConnected = ref(false)

    // Step 2: Table
    const tables = ref([])
    const selectedTable = ref('')
    const dbColumns = ref([]) // { Name, Type, IsNullable }

    // Step 3: Excel
    const excelFile = ref(null)
    const sheets = ref([])
    const selectedSheet = ref('')
    const excelHeaders = ref([])

    // Step 4: Mapping
    const mapping = ref({}) // { DbColumn: ExcelHeader }

    // Step 5: Preview & Import
    const previewData = ref({ headers: [], rows: [], validCount: 0, errorCount: 0 })
    const importOptions = ref({
        mode: 'insert', // insert, upsert
        continueOnError: true,
        deleteFileAfter: false
    })
    const executionLog = ref([])
    const importResult = ref(null)

    function reset() {
        currentStep.value = 1
        isConnected.value = false
        tables.value = []
        selectedTable.value = ''
        dbColumns.value = []
        excelFile.value = null
        sheets.value = []
        excelHeaders.value = []
        mapping.value = {}
        previewData.value = { headers: [], rows: [], validCount: 0, errorCount: 0 }
        executionLog.value = []
        importResult.value = null
    }

    return {
        currentStep,
        connectionInfo,
        isConnected,
        tables,
        selectedTable,
        dbColumns,
        excelFile,
        sheets,
        selectedSheet,
        excelHeaders,
        mapping,
        previewData,
        importOptions,
        executionLog,
        importResult,
        reset
    }
})
