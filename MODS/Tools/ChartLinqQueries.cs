using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MODS.Utils.TestEngDb;
using MODS.Tools;
using static MODS.Pages.Services.Charting.DashModel;
using System.Reflection;

namespace MODS.Tools
{
    public class ChartLinqQueries
    {
        public static List<ChartData> GetDataBetween(TestEngContext context, string column, string locID, string from, string to)
        {
            DateTime _from = Convert.ToDateTime(from);
            DateTime _to = Convert.ToDateTime(to).AddDays(1);
            int _locId = Convert.ToInt16(locID);
            List<ChartData> chartDatas = context.LiveData
                .Where(d => d.Time >= _from && d.Time <= _to && d.LocationTypeId == _locId)
                .Select(d => new ChartData
                {
                    DateTime = d.Time,
                    Value = Convert.ToString(d.GetType().GetProperty(column).GetValue(d, null)),
                    Label = Convert.ToString(d.LogNo),
                    Location = Convert.ToString(d.LocationTypeId)
                })
                .OrderBy(d => d.DateTime)
                .ToList();
            return chartDatas;
        }

        public static DataTable GetDataBetweenGlobal(TestEngContext context, string locID, string from, string to)
        {
            List<string> _props = new List<string>();

            DataTable dt = new DataTable();

            DateTime _from = Convert.ToDateTime(from);
            DateTime _to = Convert.ToDateTime(to).AddDays(1);
            int _locId = Convert.ToInt16(locID);

            PropertyInfo[] props = context.LiveData.GetType().GetProperties();

            // Get headings
            foreach (PropertyInfo prop in typeof(LiveData).GetProperties())
            {
                _props.Add(prop.Name);
                dt.Columns.Add(prop.Name);
            }

            // Get data
            List<LiveData> _SqlResult = context.LiveData
                             .Where(d => d.Time >= _from && d.Time <= _to && d.LocationTypeId == _locId)
                             .Select(d => d)
                             .ToList();

            for (int i = 0; i < _SqlResult.Count; i++)
            {
                var item = _SqlResult[i];
                DataRow dr = dt.NewRow();
                foreach (string column in _props)
                {
                    dr[column] = Convert.ToString(item.GetType().GetProperty(column).GetValue(item, null));
                }
                dt.Rows.Add(dr);
            }

            //foreach (var item in _SqlResult)
            //{

            //}

            //var _newSqlResult = context.LiveData
            //                 .Where(d => d.Time >= _from && d.Time <= _to && d.LocationTypeId == _locId)
            //                 .Select(d => d)
            //                 .ToList();

            //DataTable ddt = new DataTable();


            // Convert to lists
            //List<List<string>> allData = new List<List<string>>();

            //for (int i = 0; i < _SqlResult.Count; i++)
            //{

            //}



            //chartDataGlobal = _SqlResult
            //    .Select(d=> new ChartDataGlobal
            //    {
            //        DateTime = d.Time,
            //        Value = _SqlResult.
            //    })

            // Get field properties
            //_props = context.LiveData.GetType().GetProperties()
            //    .Where(d => d.Name != "Tom")
            //    .Select(d => d.Name)
            //    .ToList();

            //foreach (var prop in context.LiveData.GetType().GetProperties())
            //{
            //    props.Add(prop.Name);
            //}

            //List<ChartDataGlobal> chartDataGlobal = context.LiveData
            //    .Where(d => d.Time >= _from && d.Time <= _to && d.LocationTypeId == _locId)
            //    .Select(d => new List<string>
            //    {

            //    })
            //    .OrderBy(d => d.DateTime)
            //List<List<string>> _valueArray = new List<List<string>>();

            //foreach (string channel in _props)
            //{
            //    List<string> _values = context.LiveData
            //        .Where(d => d.Time >= _from && d.Time <= _to && d.LocationTypeId == _locId)
            //        .Select(d => Convert.ToString(d.GetType().GetProperty(channel).GetValue(d, null)))
            //        .ToList();
            //    _valueArray.Add(_values);
            //}

            //List<ChartDataGlobal> chartDataGlobal = context.LiveData
            //    .Where(d => d.Time >= _from && d.Time <= _to && d.LocationTypeId == _locId)
            //    .Select(d => new ChartData
            //    {
            //        DateTime = d.Time,
            //        Value = new List<string>
            //        { (
            //            foreach (string channel in _props)
            //{
            //    Convert.ToString(d.GetType().GetProperty(channel).GetValue(d, null));
            //}


            //        )},
            //        Label = Convert.ToString(d.LogNo),
            //        Location = Convert.ToString(d.LocationTypeId)
            //    })
            //    .OrderBy(d => d.DateTime)
            //    .ToList<>;

            return dt;
        }

        public DataTable wtf()
        {
            DataTable dt = new DataTable();
            return dt;
        }

        public DataTable LINQResultToDataTable<T>(IEnumerable<T> Linqlist)
        {
            DataTable dt = new DataTable();

            PropertyInfo[] columns = null;

            if (Linqlist == null) return dt;

            foreach (T Record in Linqlist)
            {
                if (columns == null)
                {
                    columns = ((Type)Record.GetType()).GetProperties();
                    foreach (PropertyInfo GetProperty in columns)
                    {
                        Type colType = GetProperty.PropertyType;

                        if ((colType.IsGenericType) && (colType.GetGenericTypeDefinition()
                        == typeof(Nullable<>)))
                        {
                            colType = colType.GetGenericArguments()[0];
                        }
                        dt.Columns.Add(new DataColumn(GetProperty.Name, colType));
                    }
                }

                DataRow dr = dt.NewRow();

                foreach (PropertyInfo pinfo in columns)
                {
                    dr[pinfo.Name] = pinfo.GetValue(Record, null) == null ? DBNull.Value : pinfo.GetValue
                    (Record, null);
                }

                dt.Rows.Add(dr);
            }
            return dt;
        }
    }
}
