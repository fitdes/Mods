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
                    Channel = context.LiveDataChannelNames.Where(a => a.LiveDataChannelId == chanId).Select(a => a.LiveDataChannelName).FirstOrDefault()
                })
                .Distinct()
                .OrderBy(d => d.DateTime)
                .ToList();

            return chartDatas;
        }

        public static List<ChartData> GetDataBetweenGlobal(TestEngContext context, string locID, string from, string to)
        {
            TestEngContext testEngContext = new TestEngContext();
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

        public static List<ResFinToJson> GetResidencyData(TestEngContext context, int locID, int itemID, string tableName)
        {
            List<ResidencyData> resData = new List<ResidencyData>();

            int _locId = Convert.ToInt16(locID);
            int _itemId = Convert.ToInt16(itemID);

            List<dynamic> query = new List<dynamic>();

            // new SqlQuery to respond with individual time frames when multiple instances occur e.g. turbo on two seperate engines
            List<EngLinkedResidencySqlResult> queryNew = new List<EngLinkedResidencySqlResult>();

            switch (tableName)
            {
                case "eng":
                    queryNew = ComponentQueries.EngSelect(context, locID, itemID);
                    break;
                case "cam":
                    queryNew = ComponentQueries.CamSelect(context, locID, itemID);
                    break;
                case "dyn":
                    queryNew = ComponentQueries.DynSelect(context, locID, itemID);
                    break;
                case "hea":
                    queryNew = ComponentQueries.HeaSelect(context, locID, itemID);
                    break;
                case "inj":
                    queryNew = ComponentQueries.InjSelect(context, locID, itemID);
                    break;
                case "tur":
                    queryNew = ComponentQueries.TurSelect(context, locID, itemID);
                    break;
                case "pis":
                    queryNew = ComponentQueries.PisSelect(context, locID, itemID);
                    break;
                default:
                    queryNew = ComponentQueries.EngSelect(context, locID, itemID);
                    break;
            }

            // Add sum of results in preparation of multiple engines being used on a component
            List<ResFinToJson> resFinToJsons = MergeResData.CombineResJsonStrucs(queryNew);

            //return resData;
            return resFinToJsons;
        }
    }
}
