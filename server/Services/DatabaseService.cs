using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using server.Models;

namespace server.Services;

public class DatabaseService : IDatabaseService
{
    public async Task<bool> TestConnection(DbConnectionInfo connection)
    {
        using var conn = new SqlConnection(connection.GetConnectionString());
        await conn.OpenAsync();
        return true;
    }

    public async Task<List<string>> GetTables(DbConnectionInfo connection)
    {
        using var conn = new SqlConnection(connection.GetConnectionString());
        var tables = await conn.QueryAsync<string>("SELECT TABLE_SCHEMA + '.' + TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE' ORDER BY TABLE_NAME");
        return tables.ToList();
    }

    public async Task<List<ColumnInfo>> GetColumns(DbConnectionInfo connection, string tableName)
    {
        using var conn = new SqlConnection(connection.GetConnectionString());
        // Handle schema.table split
        var parts = tableName.Split('.');
        string schema = parts.Length > 1 ? parts[0] : "dbo";
        string table = parts.Length > 1 ? parts[1] : parts[0];

        var sql = @"
            SELECT COLUMN_NAME as Name, DATA_TYPE as DataType, IS_NULLABLE as IsNullable 
            FROM INFORMATION_SCHEMA.COLUMNS 
            WHERE TABLE_NAME = @Table AND TABLE_SCHEMA = @Schema";
            
        var columns = await conn.QueryAsync<dynamic>(sql, new { Table = table, Schema = schema });
        
        return columns.Select(c => new ColumnInfo 
        { 
            Name = c.Name, 
            DataType = c.DataType, 
            IsNullable = c.IsNullable == "YES" 
        }).ToList();
    }

    public async Task<ImportResult> ImportData(ImportRequest request, DataTable data)
    {
        var result = new ImportResult();
        using var conn = new SqlConnection(request.Connection.GetConnectionString());
        await conn.OpenAsync();

        // Prepare batches
        int batchSize = 500;
        var rows = data.AsEnumerable().ToList();
        result.TotalRows = rows.Count;
        
        int processed = 0;
        while (processed < rows.Count)
        {
            var batchRows = rows.Skip(processed).Take(batchSize).CopyToDataTable();

            try
            {
                // Try Bulk Import First
                await BulkInsert(conn, request.TableName, batchRows, request.Mapping);
                result.Inserted += batchRows.Rows.Count;
            }
            catch (Exception ex)
            {
                // Batch failed
                if (request.Options.ContinueOnError)
                {
                    // Fallback to Row-by-Row to save valid rows and log specific errors
                    await RowByRowInsert(conn, request, batchRows, result);
                }
                else
                {
                     result.Errors += batchRows.Rows.Count;
                     result.ErrorLogs.Add($"Batch Error (rows {processed}-{processed+batchRows.Rows.Count}): {ex.Message}");
                     if (!request.Options.ContinueOnError) return result;
                }
            }
            
            processed += batchSize;
        }

        return result;
    }

    private async Task BulkInsert(SqlConnection conn, string tableName, DataTable batch, Dictionary<string, string> mapping)
    {
        using var transaction = conn.BeginTransaction();
        try
        {
            using var bulk = new SqlBulkCopy(conn, SqlBulkCopyOptions.KeepIdentity | SqlBulkCopyOptions.FireTriggers, transaction);
            bulk.DestinationTableName = tableName;

            foreach (var map in mapping)
            {
                // map.Key is DB Column, map.Value is Excel Header
                if (!string.IsNullOrEmpty(map.Value) && batch.Columns.Contains(map.Value))
                {
                    bulk.ColumnMappings.Add(map.Value, map.Key);
                }
            }

            await bulk.WriteToServerAsync(batch);
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private async Task RowByRowInsert(SqlConnection conn, ImportRequest request, DataTable batch, ImportResult result)
    {
        foreach (DataRow row in batch.Rows)
        {
            using var transaction = conn.BeginTransaction();
            try
            {
                // Build INSERT statement dynamically
                var cols = new List<string>();
                var paramsNames = new List<string>();
                var p = new DynamicParameters();

                foreach (var map in request.Mapping)
                {
                    if (!string.IsNullOrEmpty(map.Value) && batch.Columns.Contains(map.Value))
                    {
                        cols.Add($"[{map.Key}]");
                        paramsNames.Add($"@{map.Key}");
                        p.Add($"@{map.Key}", row[map.Value]);
                    }
                }

                var sql = $"INSERT INTO {request.TableName} ({string.Join(",", cols)}) VALUES ({string.Join(",", paramsNames)})";
                
                await conn.ExecuteAsync(sql, p, transaction: transaction);
                await transaction.CommitAsync();
                result.Inserted++;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                result.Errors++;
                // Try to identify row
                string rowId = row[0] != null ? row[0].ToString() : "Unknown"; 
                result.ErrorLogs.Add($"Row Error (ID: {rowId}): {ex.Message}");
            }
        }
    }
}
