using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using MODS.Pages.Services.Charting;
using MODS.Utils.ChartingUtils.ComponentQueries;
using MODS.Utils.TestEngDb;
using static MODS.Pages.Services.Charting.DashModel;

namespace MODS.Tools
{
    public class ChartLinqQueries
    {
        public static List<ChartData> GetDataBetween(TestEngContext context, string column, string locID, string from, string to)
        {
            int chanId = context.LiveDataChannelNames
                .Where(a => a.LiveDataChannelName == column)
                .Select(a => a.LiveDataChannelId)
                .FirstOrDefault();

            DateTime _from = Convert.ToDateTime(from);
            DateTime _to = Convert.ToDateTime(to).AddDays(1);
            int _locId = Convert.ToInt16(locID);

            List<ChartData> chartDatas = context.LiveData1
                .Where(d => d.Time >= _from && d.Time <= _to && d.LocationTypeId == _locId && d.LiveDataChannelId == chanId)
                .Select(d => new ChartData
                {
                    DateTime = d.Time,
                    Value = Convert.ToString(d.ChannelValue),
                    Label = Convert.ToString(d.LogNo),
                    Location = Convert.ToString(d.LocationTypeId),
                    Channel = "" //unnecessary and slows query down a lot   context.LiveDataChannelNames.Where(a => a.LiveDataChannelId == chanId).Select(a => a.LiveDataChannelName).FirstOrDefault()
                })
                .Distinct()
                .OrderBy(d => d.DateTime)
                .ToList();

            return chartDatas;
        }

        public static List<ChartData> GetDataBetweenGlobal(TestEngContext context, string locID, string from, string to)
        {
            DateTime _from = Convert.ToDateTime(from);
            DateTime _to = Convert.ToDateTime(to).AddDays(1);
            int _locId = Convert.ToInt16(locID);
            List<ChartData> chartDatas = context.LiveData1
                .Where(d => d.Time >= _from && d.Time <= _to && d.LocationTypeId == _locId)
                .Select(d => new ChartData
                {
                    DateTime = d.Time,
                    Value = Convert.ToString(d.ChannelValue),
                    Label = Convert.ToString(d.LogNo),
                    Location = Convert.ToString(d.LocationTypeId),
                    Channel = context.LiveDataChannelNames.Where(a => a.LiveDataChannelId == d.LiveDataChannelId).Select(a => a.LiveDataChannelName).FirstOrDefault()
                })
                .OrderBy(d => d.DateTime)
                .ToList();

            return chartDatas;
        }

        public static List<ResFinToJson> GetResidencyData(TestEngContext context, int itemID, string tableName)
        {
            List<ResidencyData> resData = new List<ResidencyData>();

            int _itemId = Convert.ToInt16(itemID);

            List<dynamic> query = new List<dynamic>();

            // new SqlQuery to respond with individual time frames when multiple instances occur e.g. turbo on two seperate engines
            List<EngLinkedResidencySqlResult> queryNew = new List<EngLinkedResidencySqlResult>();

            switch (tableName)
            {
                case "eng":
                    queryNew = ResidencyLinqQueries.GenSelect(context, itemID);
                    break;
                case "cam":
                    queryNew = ResidencyLinqQueries.CamSelect(context, itemID);
                    break;
                case "dyn":
                    queryNew = ResidencyLinqQueries.DynSelect(context, itemID);
                    break;
                case "hea":
                    queryNew = ResidencyLinqQueries.HeaSelect(context, itemID);
                    break;
                case "inj":
                    queryNew = ResidencyLinqQueries.InjSelect(context, itemID);
                    break;
                case "tur":
                    queryNew = ResidencyLinqQueries.TurSelect(context, itemID);
                    break;
                case "pis":
                    queryNew = ResidencyLinqQueries.PisSelect(context, itemID);
                    break;
                default:
                    queryNew = ResidencyLinqQueries.GenSelect(context, itemID);
                    break;
            }

            // Add sum of results in preparation of multiple engines being used on a component
            List<ResFinToJson> resFinToJsons = MergeResData.CombineResJsonStrucs(queryNew);

            //return resData;
            return resFinToJsons;
        }
    }
}
