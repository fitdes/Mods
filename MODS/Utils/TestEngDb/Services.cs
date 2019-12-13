using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class Services
    {
        public int ServicesId { get; set; }
        public string ServicesName { get; set; }
        public DateTime? ServicesLastMessageTime { get; set; }
        public string ServicesLastMessage { get; set; }
        public DateTime? ServicesLastErrorTime { get; set; }
        public string ServicesLastErrorMessage { get; set; }
        public DateTime? ServicesLastUpdated { get; set; }
    }
}
