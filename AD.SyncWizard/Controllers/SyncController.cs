using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Threading.Tasks;
using AD.SyncWizard.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DB.Sample.Sql.Controllers
{
    public class SyncController : Controller
    {
       

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(DbSetting setting)
        {
            var tableList = GetTableFromDb(setting);
            ViewBag.TableList = new SelectList(tableList,"TableName","TableName");
            return View("TableList");
        }       
        public IActionResult TableList()
        {
            return View();
        }
        [HttpPost]
        public IActionResult TableList(string tableName)
        {
            List<DbColumn> columnList = GetTableCoulumn(tableName);
            ViewBag.ColumnList = columnList;
            //Get Attribute List
            List<ActiveDirecotryAttribute> attributeList = GetActiveDirectoryAttribute();
            ViewBag.AttributeList = attributeList;
            return View("ColumnList");
        }

        private List<ActiveDirecotryAttribute> GetActiveDirectoryAttribute()
        {
            var attributeList = new List<ActiveDirecotryAttribute>();
            var context = new DirectoryContext(DirectoryContextType.Forest);

            using (var schema = ActiveDirectorySchema.GetSchema(context))
            {
                var schemalist = schema;
                var userClass = schema.FindClass("user");
                foreach (ActiveDirectorySchemaProperty property in userClass.OptionalProperties)
                {
                    attributeList.Add(new ActiveDirecotryAttribute
                    {
                        AttributeName = property.Name
                    });
                }
            }
            return attributeList;
        }

        private static List<DbColumn> GetTableCoulumn(string tableName)
        {
            SqlConnection connection = new SqlConnection("Server=.;Database=UQU;Trusted_Connection=True;MultipleActiveResultSets=true");
            connection.Open();
            SqlCommand command = new SqlCommand($"select * from INFORMATION_SCHEMA.COLUMNS where Table_Name=N'{tableName}'", connection);
            var reader = command.ExecuteReader();
            List<DbColumn> columnList = new List<DbColumn>();
            while (reader.Read())
            {
                columnList.Add(new DbColumn
                {
                    TableName = reader["TABLE_NAME"].ToString(),
                    ColumnName = reader["COLUMN_NAME"].ToString()
                });
            }

            return columnList;
        }

        private IEnumerable<DbTable> GetTableFromDb(DbSetting setting)
        {
            SqlConnection connection = new SqlConnection("Server=.;Database=UQU;Trusted_Connection=True;MultipleActiveResultSets=true");
            connection.Open();
            SqlCommand command = new SqlCommand("select * from INFORMATION_SCHEMA.TABLES", connection);
            var reader = command.ExecuteReader();
            List<DbTable> tableList = new List<DbTable>();
            while (reader.Read())
            {
                tableList.Add(new DbTable { TableName = reader["TABLE_NAME"]?.ToString() });
            }
            return tableList;
        }
    }
}