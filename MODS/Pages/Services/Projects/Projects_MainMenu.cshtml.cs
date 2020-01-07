using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MODS.Utils.EngineTestRecordUtils;
using MODS.Utils.FormUtils;
using MODS.Utils.SessionUtils;
using MODS.Utils.TableUtils;
using MODS.Utils.TestEngDb;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;


namespace MODS.Pages.Services.Projects
{
    [BindProperties]
    public class Projects_MainMenu : PageModel
    {
        //project/engine selection
        public Project pro { get; set; }
        public Eng eng { get; set; }

    }
}
