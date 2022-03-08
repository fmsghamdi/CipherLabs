using CL.ActiveEngine.Core.Models;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Core.Package.Pagination
{
    public class OracleDataPagination : PaginationBase
    {
        private readonly DbCommand _command;
        public OracleDataPagination(DbCommand command)

        {
            _command = command;
        }

        public override DbCommand CreateDataPage(PaginationSetting setting)
        {
            if (setting.SyncMode == SyncMode.Full)
                return CreateFullPagination(setting);
            return CreatePartialPagination(setting);
        }

        private DbCommand CreatePartialPagination(PaginationSetting setting)
        {
            //Convert the base command to oracle command
            var oracleCommand = _command as OracleCommand;
            var (skip, take) = CalculateTakeAndSkip(setting.CurrentPage, setting.pageSize);
            var schemaDb = DbFactory.CreateSchemaView(setting.DriverType);
            //Query of updates include PK ,Column Name ,Password, OrderBy ,TableName and UpdateBy
            _command.CommandText = _command.CommandText = string.Format(schemaDb.UpdatePaginationView, setting.PkName, setting.ColumnsName, setting.PasswordSuffixName??"0",
                     setting.OrderByName, setting.TableName, setting.OrderByName, setting.UpdateByName);
            //Create the parmList
            var parmNameList = DbFactory.CreateDbParameter(setting.DriverType);
            //Important to bind by name
            oracleCommand.BindByName = true;
            //Add last run
            var parmaDb = oracleCommand.CreateParameter();
            parmaDb.ParameterName = parmNameList.LastRun;
            parmaDb.DbType = System.Data.DbType.DateTime;
            parmaDb.Value = setting.LastRun.Value.AddDays(-30); //Reset the Value to 1 week later
            AddParameter(parmaDb);
            
            //:take and :skip does not inculude in the list of parmlist
            parmaDb = oracleCommand.CreateParameter();
            parmaDb.DbType = System.Data.DbType.Int32;
            parmaDb.ParameterName = ":take"; //Take
            parmaDb.Value = take;
            AddParameter(parmaDb);

            parmaDb = oracleCommand.CreateParameter();
            parmaDb.DbType = System.Data.DbType.Int32;
            parmaDb.ParameterName = ":skip"; //Skip
            parmaDb.Value = skip;
            AddParameter(parmaDb);
            return _command;
        }

        private (int skip, int take) CalculateTakeAndSkip(int currentPage, int pageSize)
        {
            int skip;
            int take;
            if (currentPage == 0)
            {
                skip = currentPage * pageSize;
                take = pageSize;
            }
            else
            {
                skip = (currentPage * pageSize) + 1;
                take = pageSize * (currentPage + 1);
            }
            return (skip, take);
        }

        private DbCommand CreateFullPagination(PaginationSetting setting)
        {
            var oracleCommand = _command as OracleCommand;
            oracleCommand.BindByName = true;
            var schemaDb = DbFactory.CreateSchemaView(setting.DriverType);
            //Build the command 
            //Remove the duplications of columsn
            oracleCommand.CommandText = string.Format(schemaDb.PaginationView, setting.PkName, setting.ColumnsName, setting.PasswordSuffixName??"0", setting.OrderByName, setting.TableName);
            var (skip, take) = CalculateTakeAndSkip(setting.CurrentPage, setting.pageSize);
            ////Add pk
            var parmaDb = oracleCommand.CreateParameter();
            //add current page
            parmaDb = oracleCommand.CreateParameter();
            parmaDb.ParameterName = ":take";
            parmaDb.Value = take;
            AddParameter(parmaDb);
            //add pagesize
            parmaDb = oracleCommand.CreateParameter();
            parmaDb.ParameterName = ":skip";
            parmaDb.Value = skip;
            AddParameter(parmaDb);
            return oracleCommand;
        }

        private void AddParameter(DbParameter parmaDb)
        {
            _command.Parameters.Add(parmaDb);
        }
        protected override void Dispose(bool disposing)
        {
            _command.Dispose();
            base.Dispose(disposing);
        }
    }
}
