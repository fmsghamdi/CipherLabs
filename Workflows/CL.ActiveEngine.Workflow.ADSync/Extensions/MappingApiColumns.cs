using CL.ActiveEngine.Core.Models;
using CL.Entity.SyncAD;
using Newtonsoft.Json.Linq;
using PasswordGenerator;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync.Extensions
{
    public static class MappingApiColumns
    {
        public static Dictionary<string,BasicData> MapColumns(this string content,
            IEnumerable<ColumnAttributeMapping> syncColumns,
            SyncDriver driver, 
            Dictionary<string, BasicData> mapperList,
            IPassword generator)
        {
            var result = JArray.Parse(content).Children<JObject>();
            foreach (var item in result)
            {
                bool ItemValid = true;
                BasicData basicData = new BasicData();
                basicData.Items = new List<DbMapperAD>();

                foreach (var column in syncColumns)
                {
                    DbMapperAD map = new DbMapperAD();
                    StringBuilder columnBuilder = new StringBuilder();
                    var cols = column.ColumnName.Split(',');
                    int colIndex = 1;
                    foreach (var ccol in cols)
                    {

                        if (column.DynamicType == true) //Mean value from db
                        {
                            string itemValue = GetValue(item, column.ColumnName);
                            //Check the length
                            if (itemValue != null && column.MinLength.HasValue && itemValue.Length < column.MinLength)
                            {
                                ItemValid = false;
                                break;
                            }
                            columnBuilder.Append(column.Prefix);
                            columnBuilder.Append(GetValue(item,ccol));
                            //Append the values of each col in seprate
                            if (cols.Count() > 1)
                                map.AddItem(ccol, GetValue(item,ccol));
                            if (colIndex < cols.Count())
                                columnBuilder.Append(" ");
                            colIndex++;
                        }
                        else //static Value
                        {
                            columnBuilder.Append(ccol);
                        }
                    }
                    //check if valid or not
                    if (!ItemValid)
                    {

                        //remove object of map
                        basicData.Items.Remove(map);
                        //exist the loop
                        break;
                    }
                    if (column.TitleCase)
                        map.ColumnValue = CultureInfo.CurrentCulture.TextInfo.ToTitleCase((columnBuilder.ToString() + column.PostFix ?? ""));
                    else
                        map.ColumnValue = columnBuilder.ToString() + column.PostFix ?? "";
                    map.AttributeName = column.AttributeName;
                    map.ItemName = column.ItemName;
                    map.ColumnName = column.ColumnName;
                    basicData.Items.Add(map);

                    //Set Password
                    if (driver.PasswordType == PaswordTypeOption.Fixed)
                        basicData.Password = driver.PasswordFixedValue;
                    else if (driver.PasswordType == PaswordTypeOption.Pattern)
                        basicData.Password = string.Concat(driver.PasswordSuffix,GetValue(item,driver.PasswordSuffixValue));
                    else
                    {

                        basicData.Password = generator.Next();
                    }

                }
                if (!mapperList.ContainsKey(GetValue(item,driver.PKName)) && ItemValid)
                {
                    

                    mapperList.Add(GetValue(item,driver.PKName), basicData);
                    //if (!runAsJob) //If run from job no need for entryDate and editDate
                    //    return (reader[driver.OrderByName], reader[driver.UpdateChekerName]);
                }
            }
            return null;
        }

        private static string GetValue(JObject item, string columnName)
        {
            return item.GetValue(columnName, StringComparison.OrdinalIgnoreCase)?.Value<string>();
        }
    }
}
