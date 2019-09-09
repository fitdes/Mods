using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;

namespace MODS.Utils.TestCellChangelogUtils
{
    public static class SubmitEFTable
    {
        public static int PID(InternalTestCellChangelogPID cellChangelogPID, TestEngContext context, bool isPuma)
        {
            CellChangePid pid = new CellChangePid
            {
                Proportional = cellChangelogPID.pidP,
                Integral = cellChangelogPID.pidI,
                Derivative = cellChangelogPID.pidD,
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
            return pid.CellChangePidid;
        }

        public static (int? cellChangeChannelsId, int nameTable) Channels(TestEngContext context, string ddChannelName, string newChannelName, int channelNumber, int channelTypeId)
        {
            // to return channelNameId for input into channels table

            int nameTable = 0; // 1 = mahle channel name; 2 = uncontrolled name

            // Check existence in MahleName list
            int? mahleNameId = context.NormNames
            .Where(x => x.NormName == newChannelName)
            .Select(y => y.NormNameId)
            .DefaultIfEmpty(0)
            .First();

            // Check existence in Uncontrolled list
            int? channelNameId = context.ChannelNames
            .Where(x => x.ChannelName == newChannelName)
            .Select(y => y.ChannelNameId)
            .DefaultIfEmpty(0)
            .First();

            // Set if name exists in table
            nameTable = mahleNameId != 0 ? 1 : channelNameId != 0 ? 2 : 0;

            // check if new channel name is blank
            string _channelName = newChannelName ?? ddChannelName;

            // submit channel name into database if doesn't exist
            if (_channelName != null)
            {
                if (nameTable == 0)
                {
                    // add in channel
                    ChannelNames channelNames = new ChannelNames
                    {
                        ChannelName = _channelName,
                        Updated = DateTime.Now
                    };
                    context.ChannelNames.Add(channelNames);
                    context.SaveChanges();
                    channelNameId = channelNames.ChannelNameId;
                }

                mahleNameId = mahleNameId == 0 ? null : mahleNameId;
                channelNameId = channelNameId == 0 ? null : channelNameId;

                // Create new cellChangeChannels entry
                CellChangeChannels cellChangeChannels = new CellChangeChannels
                {
                    ChannelNumber = channelNumber,
                    ChannelTypesId = channelTypeId,
                    ChannelCompatibilityId = 1,
                    ChannelNameId = channelNameId,
                    NormNameId = mahleNameId,
                    Updated = DateTime.Now
                };

                context.CellChangeChannels.Add(cellChangeChannels);
                context.SaveChanges();
                return (cellChangeChannels.CellChangeChannelsId, nameTable);
            }
            else
            {
                return (null, -1);
            }
        }
    }
}
