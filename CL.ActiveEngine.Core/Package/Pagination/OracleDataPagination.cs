using CL.ActiveEngine.Core.Models;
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
        int skip = 0,take=0;
        public override DbCommand CreateDataPage(PaginationSetting setting)
        {
            if (setting.SyncMode == SyncMode.Full)
                return CreateFullPagination(setting);
            return CreatePartialPagination(setting);
        }

        private DbCommand CreatePartialPagination(PaginationSetting setting)
        {

            var schemaDb = DbFactory.CreateSchemaView(setting.DriverType);
            _command.CommandText = string.Format(schemaDb.UpdatePaginationView, setting.PkName
                            , setting.ColumnsName, setting.PasswordSuffixName, setting.TableName, setting.OrderByName, setting.UpdateByName);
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
            //Add last runh
            parmaDb = _command.CreateParameter();
            parmaDb.ParameterName = parmNameList.LastRun;
            parmaDb.Value = setting.pageSize;
            AddParameter(parmaDb);
            return _command;
        }

        private DbCommand CreateFullPagination(PaginationSetting setting)
        {
            var schemaDb = DbFactory.CreateSchemaView(setting.DriverType);
            //Build the command 
            //Remove the duplications of columsn
            _command.CommandText = string.Format(schemaDb.PaginationView, setting.PkName, setting.ColumnsName, setting.PasswordSuffixName, setting.TableName, setting.OrderByName);
            var parmNameList = DbFactory.CreateDbParameter(setting.DriverType);
            ////Add pk
            var parmaDb = _command.CreateParameter();       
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
