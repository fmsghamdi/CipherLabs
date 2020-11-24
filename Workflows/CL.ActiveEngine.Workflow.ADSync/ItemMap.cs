using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Core.Data.Automation;
using CL.ActiveEngine.Core.Models;
using CL.Entity.SyncAD;
using Newtonsoft.Json;
using PasswordGenerator;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync
{
    public class ItemMap
    {
        private readonly ActiveContext _context;
        public ItemMap(ActiveContext context)
        {
            _context = context;
        }
        public async Task<(object entryDate, object updateDate)> StartItemMapAsync(SyncDriver driver, int transactionID, List<ColumnAttributeMapping> syncColumns, Dictionary<string, BasicData> mapperList, DbCommand command, IPassword generator, bool runAsJob = true)
        {
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (reader.Read())
                {
                    //Reset flag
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
                                var itemValue = reader[ccol] as string;
                                //Check the length
                                if (itemValue != null && column.MinLength.HasValue && itemValue.Length < column.MinLength)
                                {
                                    ItemValid = false;
                                    if (transactionID > 0) //Mean sync not single
                                    {
                                        UpdateLogsAsync(_context, transactionID, reader[driver.PKName].ToString(), ActionTypeOption.Policy,
                                          $"The Value of {column.ItemName} less than ploicy= {column.MinLength}");
                                    }
                                    break;
                                }
                                columnBuilder.Append(column.Prefix);
                                columnBuilder.Append(reader[ccol]);
                                //Append the values of each col in seprate
                                if (cols.Count() > 1)
                                    map.AddItem(ccol, reader[ccol]);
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
                            basicData.Password = string.Concat(driver.PasswordSuffix, reader[driver.PasswordSuffixValue]);
                        else
                        {

                            basicData.Password = generator.Next();
                        }

                    }
                    if (!mapperList.ContainsKey(reader[driver.PKName].ToString()) && ItemValid)
                    {
                        //Adding entry Date and Edit date of row
                        //var map = new DbMapperAD();
                        //map.ColumnName = driver.OrderByName;
                        //map.ColumnValue = reader[driver.OrderByName];
                        //basicData.Items.Add(map);
                        ////Adding edit date
                        //map = new DbMapperAD();
                        //map.ColumnName = driver.UpdateChekerName;
                        //map.ColumnValue = reader[driver.UpdateChekerName];
                        //basicData.Items.Add(map);

                        mapperList.Add(reader[driver.PKName].ToString(), basicData);
                        if (!runAsJob) //If run from job no need for entryDate and editDate
                            return (reader[driver.OrderByName], reader[driver.UpdateChekerName]);
                    }

                }
                return (null, null);
            }
        }
        public async Task<List<string>> StartItemDeprovisionAsync(string itemID, DbCommand command)
        {
            string itemValue = string.Empty;
            List<string> itemList = new List<string>();
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (reader.Read())
                {
                    //get item
                    itemValue = reader[itemID] as string;
                    itemList.Add(itemValue);
                }
            }
            return itemList; 
        }
        private void UpdateLogsAsync(ActiveContext context, int transactionID, string key, ActionTypeOption actionType, string message, Dictionary<string, object> userData = null)
        {
            context.SyncLogs.Add(new SyncLog
            {
                CreateAt = DateTime.Now,
                Message = message ?? "Item Successfully Synced ",
                ActionType = actionType,
                ItemID = key,
                SyncTransactionID = transactionID,
                Data = userData != null ? JsonConvert.SerializeObject(userData) : null
            });

        }
    }
}
