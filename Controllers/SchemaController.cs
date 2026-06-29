using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using college_project.Models;
using System.Data;

namespace college_project.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SchemaController : ControllerBase
{
    private readonly CollegeDbContext _context;

    public SchemaController(CollegeDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetSchema()
    {
        var schemaList = new List<ColumnSchemaDto>();
        using (var command = _context.Database.GetDbConnection().CreateCommand())
        {
            command.CommandText = @"
                SELECT 
                    TABLE_SCHEMA AS TableSchema,
                    TABLE_NAME AS TableName, 
                    COLUMN_NAME AS ColumnName, 
                    DATA_TYPE AS DataType, 
                    CHARACTER_MAXIMUM_LENGTH AS MaxLength
                FROM INFORMATION_SCHEMA.COLUMNS 
                WHERE TABLE_SCHEMA = 'public' AND TABLE_NAME NOT IN ('sysdiagrams', '__EFMigrationsHistory')
                ORDER BY TABLE_NAME, ORDINAL_POSITION";
            
            await _context.Database.OpenConnectionAsync();
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    schemaList.Add(new ColumnSchemaDto
                    {
                        TableSchema = reader.GetString(0),
                        TableName = reader.GetString(1),
                        ColumnName = reader.GetString(2),
                        DataType = reader.GetString(3),
                        MaxLength = reader.IsDBNull(4) ? null : reader.GetInt32(4)
                    });
                }
            }
        }

        var grouped = schemaList.GroupBy(c => c.TableName)
            .Select(g => new TableSchemaDto
            {
                TableName = g.Key,
                Columns = g.Select(c => new ColumnDto
                {
                    ColumnName = c.ColumnName,
                    DataType = c.DataType,
                    MaxLength = c.MaxLength
                }).ToList()
            }).ToList();

        return Ok(grouped);
    }
}

public class ColumnSchemaDto
{
    public string TableSchema { get; set; } = string.Empty;
    public string TableName { get; set; } = string.Empty;
    public string ColumnName { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public int? MaxLength { get; set; }
}

public class TableSchemaDto
{
    public string TableName { get; set; } = string.Empty;
    public List<ColumnDto> Columns { get; set; } = new();
}

public class ColumnDto
{
    public string ColumnName { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public int? MaxLength { get; set; }
}
