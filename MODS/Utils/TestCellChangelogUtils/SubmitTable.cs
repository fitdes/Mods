using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MODS.Utils.TestEngDb;

namespace MODS.Utils.TestCellChangelogUtils
{
    public static class SubmitTable
    {
        public static int SubmitPIDValues(TestCellChangelogPID cellChangelogPID, TestEngContext context, bool isPuma)
        {
            //get cellChangeId
            int cellChangeType = 3;
            int cellChangeId = GetCellChangeId(context, cellChangeType);

            CellChangePid pid = new CellChangePid
            {
                Proportional = cellChangelogPID.pidP,
                Integral = cellChangelogPID.pidI,
                Derivative = cellChangelogPID.pidD,
                CellChangeId = cellChangeId
            };
            if (isPuma)
            {
                pid.DerivativeT = cellChangelogPID.pidT1;
                pid.XMin1 = cellChangelogPID.xMin1;
                pid.XMax1 = cellChangelogPID.xMax1;
                pid.YMin1 = cellChangelogPID.yMin1;
                pid.YMax1 = cellChangelogPID.yMax1;
                pid.XMin2 = cellChangelogPID.xMin2;
                pid.XMax2 = cellChangelogPID.xMax2;
                pid.YMin2 = cellChangelogPID.yMin2;
                pid.YMax2 = cellChangelogPID.yMax2;

                pid.PidPswitchId = context.PidSwitch
            .Where(x => x.PidSwitch1 == cellChangelogPID.pSwitch)
            .Single()
            .PidSwitchId;

                pid.PidDswitchId = context.PidSwitch
            .Where(x => x.PidSwitch1 == cellChangelogPID.dSwitch)
            .Single()
            .PidSwitchId;
            }
            context.CellChangePid.Add(pid);
            context.SaveChanges();
            return cellChangeId;
        }

        public static int SubmitControllerValues(TestCellChangelogController cellChangelogController, TestEngContext context, bool isPuma)
        {
            //get cellChangeId
            int cellChangeType = 2;
            int cellChangeId = GetCellChangeId(context, cellChangeType);



            CellChangeController cellChangeController = new CellChangeController
            {
                CellChangeId = cellChangeId,
                ChannelNameId = context.ChannelName
                .Where(x => x.ChannelName1 == cellChangelogController.ChannelName)
                .Single()
                .ChannelNameId
            
                //ChannelDescriptionId = context.ChannelDescription
                //.Where(x => x.)



                //                public string ChannelType { get; set; } = "default";
                //public int? ChannelNumber { get; set; } = 0;
                //public string ChannelName { get; set; }
            };

            return cellChangeId;
        }

        public static int GetCellChangeId(TestEngContext context, int cellChangeType)
        {
            int cellChangeId = 0;
            //Create cellChangeId
            CellChange cellChange = new CellChange
            {
                CellChangeTypeId = context.CellChangeType
                .Where(x => x.CellChangeTypeId == cellChangeType)
                .Single()
                .CellChangeTypeId
            };
            context.CellChange.Add(cellChange);
            context.SaveChanges();
            cellChangeId = cellChange.CellChangeId;
            return cellChangeId;
        }
    }
}
