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
    public class DeprovisionPagination : PaginationBase
    {
        private readonly DbCommand _command;
        public DeprovisionPagination(DbCommand command)
        {
            _command = command;
        }
        public override DbCommand CreateDataPage(PaginationSetting settings)
        {
            if (settings.DriverType == DbType.Oracle)
                return CreateOralcePagination(settings);
            return CreateSqlPagination(settings);
        }
        private DbCommand CreateSqlPagination(PaginationSetting setting)
        {

            var schemaDb = DbFactory.CreateSchemaView(setting.DriverType);
            //Build the command 
            //Remove the duplications of columsn
            _command.CommandText =string.Format(schemaDb.BetweenPaginationDeprovisionView,setting.PkName,setting.TableName);
            var parmNameList = DbFactory.CreateDbParameter(setting.DriverType);
           
            var parmaDb = _command.CreateParameter();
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
        private DbCommand CreateOralcePagination(PaginationSetting setting)
        {
            var oracleCommand = _command as OracleCommand;
            oracleCommand.BindByName = true;
            var schemaDb = DbFactory.CreateSchemaView(setting.DriverType);
            //Build the command 
            //Remove the duplications of columsn
            oracleCommand.CommandText = string.Format(schemaDb.BetweenPaginationDeprovisionView, setting.PkName,setting.TableName);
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
        protected override void Dispose(bool disposing)
        {
            _command.Dispose();
            base.Dispose(disposing);
        }
    }
}
