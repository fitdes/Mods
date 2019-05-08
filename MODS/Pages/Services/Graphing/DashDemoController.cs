using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MODS.TestEngDbModels;
using System.Data.Entity.Core.Objects;

namespace MODS.Pages.Services.Graphing
{
    public class DashDemoController : Controller
    {
        [HttpPost]
        public string Insert(string name, string age, string standard, string percent, string address, string status)
        {
            using (var context = new TestEngContext())
            {
                ObjectParameter result = new ObjectParameter("result", typeof(String));
                ObjectParameter createdId = new ObjectParameter("createdId", typeof(String));
               // context.LiveData(name, address, Convert.ToInt32(age), standard, Convert.ToDecimal(percent), Convert.ToBoolean(Convert.ToInt32(status)), result, createdId);
                return result.Value.ToString();
            }
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}