using CL.ActiveEngine.Core.Models;
using CL.ActiveEngine.Core.Models.Find;
using CL.Entity.SyncAD;
using Newtonsoft.Json.Linq;
using PasswordGenerator;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync.Extensions
{
    public static class MappingApiColumns
    {
        public static void MapColumns(this string content,
            IEnumerable<ColumnAttributeMapping> syncColumns,
            SyncDriver driver,
            Dictionary<string, BasicData> mapperList,
            IPassword generator)
        {
            var result = JArray.Parse(content).Children<JObject>();
            foreach (var item in result)
            {

                BasicData basicData = new BasicData();
                basicData.Items = new List<DbMapperAD>();
                MapItem(item, syncColumns, basicData, generator, driver, mapperList);

            }
        }
        public static Tuple<Dictionary<string, BasicData>, object, object>
            MapColumn(this string content,
           IEnumerable<ColumnAttributeMapping> syncColumns,
           SyncDriver driver,
           IPassword generator)
        {
            Dictionary<string, BasicData> mapperList = new Dictionary<string, BasicData>();
            var item = JObject.Parse(content);
            BasicData basicData = new BasicData();
            basicData.Items = new List<DbMapperAD>();
            MapItem(item, syncColumns, basicData, generator, driver, mapperList);
            //Adding Create/update date
            var entryDate = GetValue(item, driver.OrderByName);
            var updateDate = GetValue(item, driver.UpdateChekerName);
            return new Tuple<Dictionary<string, BasicData>, object, object>(mapperList, entryDate, updateDate);
        }
        public static void MapItem(JObject item,
            IEnumerable<ColumnAttributeMapping> syncColumns, BasicData basicData,
            IPassword generator,
            SyncDriver driver, Dictionary<string, BasicData> mapperList)
        {
            bool ItemValid = true;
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
                        columnBuilder.Append(GetValue(item, ccol));
                        //Append the values of each col in seprate
                        if (cols.Count() > 1)
                            map.AddItem(ccol, GetValue(item, ccol));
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
                    basicData.Password = string.Concat(driver.PasswordSuffix, GetValue(item, driver.PasswordSuffixValue));
                else
                {

                    basicData.Password = generator.Next();
                }

            }
            if (!mapperList.ContainsKey(GetValue(item, driver.PKName)) && ItemValid)
            {
                mapperList.Add(GetValue(item, driver.PKName), basicData);
            }
        }
        public static bool MapItemColumns(this string content, BasicData basicData
            , IEnumerable<ColumnAttributeMapping> syncColumns, SyncDriver driver)
        {
            //Parse Content 
            var jsonItem = JObject.Parse(content);
            bool itemValid;

            //Set default value for item valid
            itemValid = true;

            basicData.Items = new List<DbMapperAD>();

            //Added Entry Date
            DbMapperAD map = new DbMapperAD();
            map.ColumnName = driver.OrderByName;
            map.ColumnValue = GetValue(jsonItem, driver.OrderByName);

            basicData.Items.Add(map);
            //Added update date
            map = new DbMapperAD();
            map.ColumnName = driver.UpdateChekerName;
            map.ColumnValue = GetValue(jsonItem, driver.UpdateChekerName);
            basicData.Items.Add(map);

            foreach (var column in syncColumns)
            {
                map = new DbMapperAD();
                StringBuilder columnBuilder = new StringBuilder();
                var cols = column.ColumnName.Split(',');
                map.ColumnName = column.ColumnName;
                int colIndex = 1;
                foreach (var ccol in cols)
                {
                    //Check if item is valid or Noe
                    if (column.MinLength.HasValue)
                    {
                        var itemValue = GetValue(jsonItem, column.ColumnName); //Get the value
                                                                               //Then check if value null or not
                        if (!string.IsNullOrEmpty(itemValue) && itemValue.Length < column.MinLength)
                        {
                            itemValid = false;
                            map.IsValid = itemValid;
                        }
                    }

                    if (column.DynamicType == true) //Mean value from db
                    {
                        columnBuilder.Append(GetValue(jsonItem, ccol));
                        //Append the values of each col in seprate
                        if (cols.Count() > 1)
                            map.AddItem(ccol, GetValue(jsonItem, ccol));
                        if (colIndex < cols.Count())
                            columnBuilder.Append(" ");
                        colIndex++;
                    }
                    else //static Value
                    {
                        columnBuilder.Append(ccol);
                    }
                }
                map.ColumnValue = columnBuilder.ToString();
                map.AttributeName = column.AttributeName;
                map.ItemName = column.ItemName;
                map.MinLengthe = column.MinLength;
                basicData.Items.Add(map);
            }
            return itemValid;
        }
        public static List<ItemData> MapFindColumns(this string content, int syncID, string itemName,
            string createdAt, string updateAt)
        {
            var result = JArray.Parse(content).Children<JObject>();
            var itemList = new List<ItemData>();
            foreach (var item in result)
            {
                var data = new ItemData();
                data.SyncDriverID = syncID;
                data.CreatedAt = GetValueDate(item, createdAt);
                data.UpdatedAt = GetValueDate(item, updateAt);
                data.ItemName = itemName.ToUpper();
                data.ItemValue = GetValue(item, itemName);
                itemList.Add(data);
            }
            return itemList;
        }
        private static string GetValue(JObject item, string columnName)
        {
            return item.GetValue(columnName, StringComparison.OrdinalIgnoreCase)?.Value<string>();
        }
        private static DateTime? GetValueDate(JObject item, string columnName)
        {
            var itemVal= item.GetValue(columnName, StringComparison.OrdinalIgnoreCase)?.Value<DateTime?>();
            return itemVal;
        }

    }
}
