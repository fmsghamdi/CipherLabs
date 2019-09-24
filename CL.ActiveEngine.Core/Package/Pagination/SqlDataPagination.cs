using CL.ActiveEngine.Core.Models;
using System;
using System.Data.Common;

namespace CL.ActiveEngine.Core.Package.Pagination
{
    /// <summary>
    /// Handle the Sql server pagination for full and partial sync
    /// </summary>
    public class SqlDataPagination : PaginationBase
    {
        private readonly DbCommand _command;
        public SqlDataPagination(DbCommand command)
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
            //Pass zero of if password sunffex null
            var schemaDb = DbFactory.CreateSchemaView(setting.DriverType);
            _command.CommandText= string.Format(schemaDb.UpdatePaginationView, setting.PkName
                            ,setting.ColumnsName,setting.PasswordSuffixName??"0",setting.TableName,setting.OrderByName, setting.UpdateByName);
            //Create the parmList
            var parmNameList = DbFactory.CreateDbParameter(setting.DriverType);
            //Create command db
            var parmaDb = _command.CreateParameter();
            parmaDb = _command.CreateParameter();
            parmaDb.ParameterName = parmNameList.CurrentPage;
            parmaDb.Value = setting.CurrentPage;
            AddParameter(parmaDb);
            //add pagesize
            parmaDb = _command.CreateParameter();
            parmaDb.ParameterName = parmNameList.PageSize;
            parmaDb.Value = setting.pageSize;
            AddParameter(parmaDb);
            //Add last run
            parmaDb = _command.CreateParameter();
            parmaDb.ParameterName = parmNameList.LastRun;
            parmaDb.Value = setting.LastRun.Value.AddDays(-60);//Reset time to two month back
            AddParameter(parmaDb);
            return _command;
        }

        private DbCommand CreateFullPagination(PaginationSetting setting)
        {
            var schemaDb = DbFactory.CreateSchemaView(setting.DriverType);
            //Build the command 
            //Remove the duplications of columsn
            _command.CommandText = string.Format(schemaDb.PaginationView, setting.PkName, setting.ColumnsName, setting.PasswordSuffixName??"0", setting.TableName, setting.OrderByName);
            var parmNameList = DbFactory.CreateDbParameter(setting.DriverType);
            ////Add pk
            var parmaDb = _command.CreateParameter();
            //parmaDb.ParameterName = parmNameList.Pk;
            //parmaDb.Value = setting.PkName;
            //AddParameter(parmaDb);
            ////add column list
            //parmaDb = _command.CreateParameter();
            //parmaDb.ParameterName = parmNameList.ColumnList;
            //parmaDb.Value = setting.ColumnsName;
            //AddParameter(parmaDb);
            ////add password suffix value
            //parmaDb = _command.CreateParameter();
            //parmaDb.ParameterName = parmNameList.PasswordValue;
            //parmaDb.Value = setting.PasswordSuffixName;
            //AddParameter(parmaDb);
            ////Add table name
            //parmaDb = _command.CreateParameter();
            //parmaDb.ParameterName = parmNameList.TableName;
            //parmaDb.Value =setting.TableName;
            //AddParameter(parmaDb);
            ////Add order by name
            //parmaDb = _command.CreateParameter();
            //parmaDb.ParameterName = parmNameList.OrderBy;
            //parmaDb.Value = setting.OrderByName;
            //AddParameter(parmaDb);
            //add current page
            parmaDb = _command.CreateParameter();
            parmaDb.ParameterName = parmNameList.CurrentPage;
            parmaDb.Value = setting.CurrentPage;
            AddParameter(parmaDb);
            //add pagesize
            parmaDb = _command.CreateParameter();
            parmaDb.ParameterName = parmNameList.PageSize;
            parmaDb.Value = setting.pageSize;
            AddParameter(parmaDb);
            return _command;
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
