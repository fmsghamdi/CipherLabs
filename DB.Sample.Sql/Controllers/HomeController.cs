using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using DB.Sample.Sql.Models;
using System.Data.SqlClient;

namespace DB.Sample.Sql.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult SQL()
        {
            SqlConnection connection = new SqlConnection("Server=.;Database=UQU;Trusted_Connection=True;MultipleActiveResultSets=true");
            connection.Open();
            SqlCommand command = new SqlCommand("select * from INFORMATION_SCHEMA.TABLES", connection);
            var reader = command.ExecuteReader();
            while(reader.Read())
            {
                var result = reader["TABLE_NAME"].ToString();
            }
;            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
