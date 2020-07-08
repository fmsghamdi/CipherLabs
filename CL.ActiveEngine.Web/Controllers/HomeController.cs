using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CL.ActiveEngine.Web.Models;
using CL.ActiveEngine.Core.Data;
using System.IO;
using Microsoft.EntityFrameworkCore;
using CL.ActiveEngine.Core.Data.Automation;
using CL.ActiveEngine.Core.Models.Analytics;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Information;

namespace CL.ActiveEngine.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ActiveContext _context;
        public HomeController(ActiveContext context)
        {
            var path = Directory.GetCurrentDirectory();
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            await SetWeeklySummaryBag();
            await SetDashboardBag();
            return View();
        }

        private async Task SetWeeklySummaryBag()
        {
            var data = await _context.TransactionSummaries.ToListAsync();
            //Create DateTimeList
            //var dateList = new List<DateTime>();
            //var actionList = new List<ActionTypeOption>
            //{
            //    ActionTypeOption.Create,
            //    ActionTypeOption.Update,
            //    ActionTypeOption.Error,
            //    ActionTypeOption.Constraint,
            //    ActionTypeOption.Policy
            //};
            var transactions = new List<TransactionSummary>();
            var dataByDate = data.GroupBy(d => d.MyDay);
            foreach (var dd in dataByDate)
            {
                var total = dd.Where(d => d.ActionType == ActionTypeOption.Create).Select(t => t.TotalTransaction).FirstOrDefault();
                var totalUpdate = dd.Where(d => d.ActionType == ActionTypeOption.Update).Select(t => t.TotalTransaction).FirstOrDefault();
                var totalErrors = dd.Where(d => d.ActionType == ActionTypeOption.Error
                || d.ActionType == ActionTypeOption.Constraint
                || d.ActionType == ActionTypeOption.Pipeline
                || d.ActionType == ActionTypeOption.Policy).Select(t => t.TotalTransaction).FirstOrDefault();
                transactions.Add(new TransactionSummary { ActionType = ActionTypeOption.Create, TotalTransaction = total, MyDay = dd.Key });
                transactions.Add(new TransactionSummary { ActionType = ActionTypeOption.Update, TotalTransaction = totalUpdate, MyDay = dd.Key });
                transactions.Add(new TransactionSummary { ActionType = ActionTypeOption.Error, TotalTransaction = totalErrors, MyDay = dd.Key });
            }
            //for (int i = 6; i >= 0; i--)
            //{

            //    dateList.Add(DateTime.Now.AddDays(i * -1));
            //}
            //var allTransaction = new List<TrnsactionChart>();
            //dateList.ForEach(date =>
            //{
            //    var result = data.Where(d => d.MyDay.Date == date.Date);
            //    TrnsactionChart chart = new TrnsactionChart();
            //    chart.DateLabel = date.Date;
            //    chart.TrnsactionNumbers = new List<TrnsactionNumber>();
            //    foreach (var action in actionList)
            //    {
            //        var actionData = result.Where(a => a.ActionType == action).Select(a => new TrnsactionNumber { ActionType = a.ActionType, Total = a.TotalTransaction }).FirstOrDefault();
            //        if (actionData != null)
            //            chart.TrnsactionNumbers.Add(actionData);
            //        else
            //            chart.TrnsactionNumbers.Add(new TrnsactionNumber { ActionType = action, Total = 0 });

            //    }
            //    allTransaction.Add(chart);
            //});
            ViewBag.WeeklySummary = transactions;


        }

        private async Task SetDashboardBag()
        {
            var totalUsers = await _context.SyncLogs.CountAsync();
            ViewBag.TotalUser = totalUsers;
            //success
            var successUser = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Create || s.ActionType == ActionTypeOption.Update).CountAsync();
            ViewBag.Success = successUser;
            //faileds
            //var failedUsers = await _context.SyncLogs.Where(s => s.ActionType >= ActionTypeOption.Error && s.ActionType <= ActionTypeOption.Constraint).CountAsync();
            //ViewBag.Failed = failedUsers;

            //Total Create
            ViewBag.Create = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Create).CountAsync();
            //Total Update
            ViewBag.Update = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Update).CountAsync();
            //Total Error
            ViewBag.Error = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Error
            || s.ActionType == ActionTypeOption.Constraint || s.ActionType == ActionTypeOption.Policy).CountAsync();
            //Total constraint violation
            //ViewBag.Constraint = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Constraint).CountAsync();
            ////Total Policy violation
            //ViewBag.Policy = await _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Policy).CountAsync();
        }
        //public IActionResult Migrate()
        //{
        //    var updateItem = _context.SyncLogs.Where(s => s.ActionType == ActionTypeOption.Update).FirstOrDefault();
        //    var dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(updateItem.Data);
        //    var newDict = new Dictionary<string, string>();
        //    List<ItemUpdateDetail> details = new List<ItemUpdateDetail>();
        //    List<ItemUpdateDetail> updatedDetails = new List<ItemUpdateDetail>();
        //    string value;
        //    foreach (var item in dict)
        //    {
        //        var detail = new ItemUpdateDetail();
        //        if (item.Key.Contains("Old"))
        //        {
        //            value = item.Key.Replace("Old", "").Trim();
        //            detail.OldValue = item.Value;
        //        }
        //        else
        //        {
        //            value = item.Key.Replace("New", "").Trim();
        //            detail.NewValue = item.Value;
        //        }
        //        detail.AttributeName = value;
        //        details.Add(detail);
               
        //    }
        //    var detailGrouped = details.GroupBy(s => s.AttributeName);
        //    foreach(var gg in detailGrouped)
        //    {
        //        var myKey = gg.Key;
        //        var oldValue = gg.Where(g => g.NewValue == null).Select(g=>g.OldValue).FirstOrDefault();
        //        var newValue = gg.Where(g => g.OldValue == null).Select(g=>g.NewValue).FirstOrDefault();
        //        var itemUpdate = new ItemUpdateDetail();
        //        itemUpdate.AttributeName = myKey;
        //        itemUpdate.OldValue = oldValue;
        //        itemUpdate.NewValue = newValue;
        //    }
        //    return View();
        //}
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
    public class ItemUpdateDetail
    {
        public string AttributeName { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
    }
    public class ValueDiff
    {
        public string OldValue { get; set; }
        public string NewValue { get; set; }
    }
}
