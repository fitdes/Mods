using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using MODS.Tools;
using MODS.TestEngDbModels;

namespace MODS.Models
{
    /// <summary>
    /// Simple view model class to demonstrate a stored procedure
    /// </summary>
    public class DashDataViewModel
    {
        /// <summary> https://www.c-sharpcorner.com/article/asp-net-core-entity-framework-call-store-procedure/
        /// Gets channel name property
        /// </summary>
        [Required]
        [Display(Name = "Channel name")]
        public string Channel { get; set; }

        [Display(Name = "Channel from live data table")]
        public List<SpGetLiveDataChannel> GetLiveDataChannels { get; set; }


    }
}
