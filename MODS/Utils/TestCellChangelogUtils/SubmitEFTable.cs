using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using MODS.Utils.SessionUtils;
using MODS.Utils.TestEngDb;

namespace MODS.Utils.TestCellChangelogUtils
{
    public static class SubmitEFTable
    {
        public static int SubmitPIDValues(InternalTestCellChangelogPID cellChangelogPID, TestEngContext context, bool isPuma)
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

        public static int SubmitControllerValues(TestEngContext context, int channelsId)
        {
            //get cellChangeId
            int cellChangeType = 2;
            int cellChangeId = GetCellChangeId(context, cellChangeType);

            #region Combined with statement below
            //int tempChanNameId = context.ChannelName
            //    .Where(x => x.ChannelName1 == cellChangelogController.ChannelName)
            //    .Single()
            //    .ChannelNameId;
            #endregion

            CellChangeController cellChangeController = new CellChangeController
            {
                CellChangeId = cellChangeId,
                #region Combined with statement below
                //ChannelsId = context.Channels
                //.Where(x => x.ChannelNameId == tempChanNameId)
                //.Single()
                //.ChannelsId
                #endregion
                ChannelsId = channelsId
            };
            context.CellChangeController.Add(cellChangeController);
            context.SaveChanges();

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

        public static (int chanId, int table) NewChannelName(TestEngContext context, string newChannelName)
        {
            // to return channelNameId for input into channels table
            int chanId = 0;
            int table = 0;

            // submit channel name into database if doesn't exist
            if (newChannelName != null)
            {
                // Check existence in MahleName list
                int mahleNameId = context.NormNames
                    .Where(x => x.NormName == newChannelName)
                    .Select(y => y.NormNameId)
                    .DefaultIfEmpty(0)
                    .First();
                if (mahleNameId > 0)
                {
                    table = 1;
                    // Check if in uncontrolled list
                    int? channelNameId = context.ChannelName
                    .Where(x => x.NormNameId == mahleNameId)
                    .Select(y => y.NormNameId)
                    .DefaultIfEmpty(0)
                    .First();

                    if (channelNameId > 0)
                    {
                        //return (int)channelNameId;
                        chanId = (int)channelNameId;
                        table = 2;
                    }
                    else
                    {
                        // create entry and return channelNameId
                        ChannelName channelName = new ChannelName
                        {
                            NormNameId = mahleNameId,
                            ChannelNameUpdated = DateTime.Now
                        };
                        context.ChannelName.Add(channelName);
                        context.SaveChanges();
                        //return channelName.ChannelNameId;
                        chanId = channelName.ChannelNameId;
                    }
                }
                else
                {
                    // not in Mahle name db then check or add to uncontrolled list
                    int channelNameId = context.ChannelName
                        .Where(x => x.ChannelName1 == newChannelName)
                        .Select(y => y.ChannelNameId)
                        .DefaultIfEmpty(0)
                        .First();
                    if (channelNameId > 0)
                    {
                        //return channelNameId;
                        chanId = channelNameId;
                        table = 2;
                    }
                    else
                    {
                        // create entry and return channelNameId
                        ChannelName channelName = new ChannelName
                        {
                            ChannelName1 = newChannelName,
                            ChannelNameUpdated = DateTime.Now
                        };
                        context.ChannelName.Add(channelName);
                        context.SaveChanges();
                        //return channelName.ChannelNameId;
                        chanId = channelName.ChannelNameId;
                    }
                }
            }
            else
            {
                // Channel name from list

                // to do - find where listed and post back info


                chanId = -1; // null
            }
            return (chanId, table);
        }

        public static int SubmitChannel(TestEngContext context, int channelNameId, int channelNum, int channelType)
        {
            // Check existence in channels list
            int channelsId = context.Channels
                .Where(x => x.ChannelNameId == channelNameId)
                .Select(y => y.ChannelsId)
                .DefaultIfEmpty(0)
                .First();

            if (channelsId > 0)
            {
                // Already exists, return value
                return channelsId;
            }
            else
            {
                // Create new entry
                Channels channels = new Channels
                {
                    ChannelNumber = channelNum,
                    ChannelTypesId = channelType,
                    ChannelCompatibilityId = 0,
                    ChannelNameId = channelNameId
                };
                context.Channels.Add(channels);
                context.SaveChanges();
                return channels.ChannelsId;
            }
        }
    }
}
