import axios from 'axios'

const api = axios.create({
    baseURL: 'http://localhost:8080/api'
})

export default {
    testConnection: (info) => api.post('/db/test-connection', info),
    getTables: (info) => api.post('/db/tables', info),
    getColumns: (info, tableName) => api.post('/db/columns', { connection: info, tableName }),
    uploadFile: (formData) => api.post('/excel/upload', formData, { headers: { 'Content-Type': 'multipart/form-data' } }),
    getPreview: (filePath, sheetName) => api.post('/excel/preview', { filePath, sheetName }),
    importData: (request) => api.post('/excel/import', request)
}
