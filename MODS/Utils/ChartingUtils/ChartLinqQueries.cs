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


            //if (tableName == "eng") //https://www.c-sharpcorner.com/article/stored-procedure-with-linq-to-sql/
            //{
            //    query = EngSelect(context, locID, itemID);
            //}

            switch (tableName)
            {
                case "eng":
                    query = EngSelect(context, locID, itemID);
                    break;
                case "cam":
                    query = CamSelect(context, locID, itemID);
                    break;
                case "dyn":
                    query = DynSelect(context, locID, itemID);
                    break;
                case "hea":
                    query = HeaSelect(context, locID, itemID);
                    queryNew = ComponentQueries.HeaSelect(context, locID, itemID);
                    break;
                case "inj":
                    queryNew = ComponentQueries.InjSelect(context, locID, itemID);
                    break;
                //case "tur":
                //    tableData = TableSqlQuery.QueryBasic<Turbo>(select);
                //    break;
                //case "pis":
                //    tableData = TableSqlQuery.QueryBasic<Piston>(select);
                //    break;

                default:
                    query = CamSelect(context, locID, itemID);
                    break;
            }

            // Add sum of results in preparation of multiple engines being used on a component
            List<ResFinToJson> resFinToJsons = JsonFuns.CombineResJsonStrucs(queryNew);


            //// Parse SQL result
            //foreach (var _torqueGroup in query)
            //{
            //    List<SpeedGroupData> _speeds = new List<SpeedGroupData>();
            //    foreach (var SpeedRes in _torqueGroup.Speeds)
            //    {
            //        _speeds.Add(
            //            new SpeedGroupData
            //            {
            //                Speeds = SpeedRes.Speed.ToString(),
            //                Value = SpeedRes.Minutes.ToString()
            //            }
            //        );
            //    }

            //    ResidencyData torqueBracket = new ResidencyData
            //    {
            //        TorqueBand = _torqueGroup.Torque.ToString(),
            //        Entry = _speeds
            //    };

            //    // Add to output
            //    resData.Add(
            //        torqueBracket
            //        );
            //}

            //return resData;
            return resFinToJsons;
        }

        private static List<dynamic> EngSelect(TestEngContext context, int locId, int itemId)
        {
            var query = (from a in context.LiveData
                         join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
                         join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
                         //where a.LocationTypeId == locId
                         where a.EngSpeed > 50
                         && c.EngId == itemId
                         && c.EngUpdated < a.Time
                         group a by Math.Floor(Convert.ToDouble(a.EngTorqueObs / 100)) into torqueGroup
                         orderby torqueGroup.Key
                         select new
                         {
                             Torque = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
                             Speeds = from d in torqueGroup
                                      group d by (Math.Floor(Convert.ToDouble(d.EngSpeed / 500))) into speed
                                      orderby speed.Key
                                      select new
                                      {
                                          Speed = $"{500 * speed.Key} <> {500 + (500 * speed.Key)}",
                                          Minutes = speed.Count()
                                      }
                         }).ToDynamicList();
            return query;
        }

        private static List<dynamic> CamSelect(TestEngContext context, int locId, int itemId)
        {
            int _engId = context.CamConfig
                .Where(a => a.CamId1 == itemId || a.CamId2 == itemId || a.CamId3 == itemId || a.CamId4 == itemId)
                .Select(a => a.CamConfigId)
                .FirstOrDefault();

            var query = ResidencyPlotQuery.GenericSelect(context, _engId);

            //var query1 = (from a in context.LiveData
            //              join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //              join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            //              join d in context.CamConfig on c.EngId equals d.EngId
            //              join e in context.Cam on d.CamId1 equals e.CamId
            //              where a.EngSpeed > 50
            //              && e.CamId == itemId
            //              && c.EngUpdated < a.Time
            //              group a by Math.Floor(Convert.ToDouble(a.EngTorqueObs / 100)) into torqueGroup
            //              orderby torqueGroup.Key
            //              select new
            //              {
            //                  Torque = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
            //                  Speeds = from d in torqueGroup
            //                           group d by (Math.Floor(Convert.ToDouble(d.EngSpeed / 500))) into speed
            //                           orderby speed.Key
            //                           select new
            //                           {
            //                               Speed = $"{500 * speed.Key} <> {500 + (500 * speed.Key)}",
            //                               Minutes = speed.Count()
            //                           }
            //              }).ToList();

            //var query2 = (from a in context.LiveData
            //              join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //              join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            //              join d in context.CamConfig on c.EngId equals d.EngId
            //              join e in context.Cam on d.CamId2 equals e.CamId
            //              where a.EngSpeed > 50
            //              && e.CamId == itemId
            //              && c.EngUpdated < a.Time
            //              group a by Math.Floor(Convert.ToDouble(a.EngTorqueObs / 100)) into torqueGroup
            //              orderby torqueGroup.Key
            //              select new
            //              {
            //                  Torque = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
            //                  Speeds = from d in torqueGroup
            //                           group d by (Math.Floor(Convert.ToDouble(d.EngSpeed / 500))) into speed
            //                           orderby speed.Key
            //                           select new
            //                           {
            //                               Speed = $"{500 * speed.Key} <> {500 + (500 * speed.Key)}",
            //                               Minutes = speed.Count()
            //                           }
            //              }).ToList();

            //var query3 = (from a in context.LiveData
            //              join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //              join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            //              join d in context.CamConfig on c.EngId equals d.EngId
            //              join e in context.Cam on d.CamId3 equals e.CamId
            //              where a.EngSpeed > 50
            //              && e.CamId == itemId
            //              && c.EngUpdated < a.Time
            //              group a by Math.Floor(Convert.ToDouble(a.EngTorqueObs / 100)) into torqueGroup
            //              orderby torqueGroup.Key
            //              select new
            //              {
            //                  Torque = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
            //                  Speeds = from d in torqueGroup
            //                           group d by (Math.Floor(Convert.ToDouble(d.EngSpeed / 500))) into speed
            //                           orderby speed.Key
            //                           select new
            //                           {
            //                               Speed = $"{500 * speed.Key} <> {500 + (500 * speed.Key)}",
            //                               Minutes = speed.Count()
            //                           }
            //              }).ToList();

            //var query4 = (from a in context.LiveData
            //              join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
            //              join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
            //              join d in context.CamConfig on c.EngId equals d.EngId
            //              join e in context.Cam on d.CamId4 equals e.CamId
            //              where a.EngSpeed > 50
            //              && e.CamId == itemId
            //              && c.EngUpdated < a.Time
            //              group a by Math.Floor(Convert.ToDouble(a.EngTorqueObs / 100)) into torqueGroup
            //              orderby torqueGroup.Key
            //              select new
            //              {
            //                  Torque = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
            //                  Speeds = from d in torqueGroup
            //                           group d by (Math.Floor(Convert.ToDouble(d.EngSpeed / 500))) into speed
            //                           orderby speed.Key
            //                           select new
            //                           {
            //                               Speed = $"{500 * speed.Key} <> {500 + (500 * speed.Key)}",
            //                               Minutes = speed.Count()
            //                           }
            //              }).ToList();

            //var query = query1.Union(query2).Union(query3).Union(query4).ToDynamicList();

            return query;
        }

        private static List<dynamic> DynSelect(TestEngContext context, int locId, int itemId)
        {
            var query = (from a in context.LiveData
                         join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
                         join c in context.Eng on b.LocationTypeId equals c.LocationTypeId

                         join d in context.Dyno on c.LocationTypeId equals d.LocationTypeId

                         where a.EngSpeed > 50
                         && c.EngId == itemId
                         && c.EngUpdated < a.Time
                         group a by Math.Floor(Convert.ToDouble(a.EngTorqueObs / 100)) into torqueGroup
                         orderby torqueGroup.Key
                         select new
                         {
                             Torque = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
                             Speeds = from d in torqueGroup
                                      group d by (Math.Floor(Convert.ToDouble(d.EngSpeed / 500))) into speed
                                      orderby speed.Key
                                      select new
                                      {
                                          Speed = $"{500 * speed.Key} <> {500 + (500 * speed.Key)}",
                                          Minutes = speed.Count()
                                      }
                         }).ToDynamicList();
            return query;
        }

        private static List<dynamic> HeaSelect(TestEngContext context, int locId, int itemId)
        {
            var query1 = (from a in context.LiveData
                          join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
                          join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
                          join d in context.HeadConfig on c.EngId equals d.EngId
                          join e in context.Head on d.HeadId1 equals e.HeadId
                          where a.EngSpeed > 50
                          && e.HeadId == itemId
                          && c.EngUpdated < a.Time
                          group a by Math.Floor(Convert.ToDouble(a.EngTorqueObs / 100)) into torqueGroup
                          orderby torqueGroup.Key
                          select new
                          {
                              Torque = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
                              Speeds = from d in torqueGroup
                                       group d by (Math.Floor(Convert.ToDouble(d.EngSpeed / 500))) into speed
                                       orderby speed.Key
                                       select new
                                       {
                                           Speed = $"{500 * speed.Key} <> {500 + (500 * speed.Key)}",
                                           Minutes = speed.Count()
                                       }
                          }).ToList();

            var query2 = (from a in context.LiveData
                          join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
                          join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
                          join d in context.HeadConfig on c.EngId equals d.EngId
                          join e in context.Head on d.HeadId2 equals e.HeadId
                          where a.EngSpeed > 50
                          && e.HeadId == itemId
                          && c.EngUpdated < a.Time
                          group a by Math.Floor(Convert.ToDouble(a.EngTorqueObs / 100)) into torqueGroup
                          orderby torqueGroup.Key
                          select new
                          {
                              Torque = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
                              Speeds = from d in torqueGroup
                                       group d by (Math.Floor(Convert.ToDouble(d.EngSpeed / 500))) into speed
                                       orderby speed.Key
                                       select new
                                       {
                                           Speed = $"{500 * speed.Key} <> {500 + (500 * speed.Key)}",
                                           Minutes = speed.Count()
                                       }
                          }).ToList();

            var query3 = (from a in context.LiveData
                          join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
                          join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
                          join d in context.HeadConfig on c.EngId equals d.EngId
                          join e in context.Head on d.HeadId3 equals e.HeadId
                          where a.EngSpeed > 50
                          && e.HeadId == itemId
                          && c.EngUpdated < a.Time
                          group a by Math.Floor(Convert.ToDouble(a.EngTorqueObs / 100)) into torqueGroup
                          orderby torqueGroup.Key
                          select new
                          {
                              Torque = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
                              Speeds = from d in torqueGroup
                                       group d by (Math.Floor(Convert.ToDouble(d.EngSpeed / 500))) into speed
                                       orderby speed.Key
                                       select new
                                       {
                                           Speed = $"{500 * speed.Key} <> {500 + (500 * speed.Key)}",
                                           Minutes = speed.Count()
                                       }
                          }).ToList();

            var query4 = (from a in context.LiveData
                          join b in context.LocationType on a.LocationTypeId equals b.LocationTypeId
                          join c in context.Eng on b.LocationTypeId equals c.LocationTypeId
                          join d in context.HeadConfig on c.EngId equals d.EngId
                          join e in context.Head on d.HeadId4 equals e.HeadId
                          where a.EngSpeed > 50
                          && e.HeadId == itemId
                          && c.EngUpdated < a.Time
                          group a by Math.Floor(Convert.ToDouble(a.EngTorqueObs / 100)) into torqueGroup
                          orderby torqueGroup.Key
                          select new
                          {
                              Torque = $"{100 * torqueGroup.Key} <> {100 + (100 * torqueGroup.Key)}",
                              Speeds = from d in torqueGroup
                                       group d by (Math.Floor(Convert.ToDouble(d.EngSpeed / 500))) into speed
                                       orderby speed.Key
                                       select new
                                       {
                                           Speed = $"{500 * speed.Key} <> {500 + (500 * speed.Key)}",
                                           Minutes = speed.Count()
                                       }
                          }).ToList();

            var query = query1.Union(query2).Union(query3).Union(query4).ToDynamicList();

            return query;
        }
    }
}
