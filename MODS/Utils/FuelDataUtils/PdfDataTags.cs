using System;
using System.Collections.Generic;
using MODS.FormsTablesLib;

namespace MODS.Utils.FuelDataUtils
{
    public class PdfDataTags
    {
        public class BookEnd
        {
            public string Column { get; set; } = string.Empty;
            public string StrStart { get; set; } = string.Empty;
            public string StrEnd { get; set; } = string.Empty;
            public string StrMiddle { get; set; } = string.Empty;
            public int Chars { get; set; }
            public double LimMin { get; set; }
            public double LimMax { get; set; }
            public BookEnd(string column, string strStart, string strMiddle, string strEnd, int chars, double limMin = -99999, double limMax = 99999)
            {
                Column = column;
                StrStart = strStart;
                StrMiddle = strMiddle;
                StrEnd = strEnd;
                Chars = chars;
                LimMin = limMin;
                LimMax = limMax;
            }
        }
        //Class of fuel data categories
        public class FuelData
        {
            public string Test { get; set; }
            public string Method { get; set; }
            public string Unit { get; set; }
            public string LimMax { get; set; }
            public string LimMin { get; set; }
            public string Result { get; set; }
        }
        public class SupplierData
        {
            public string FuelBlendNo { get; set; }
            public string FuelType { get; set; }
            public string Customer { get; set; }
            public string Contact { get; set; }
            public string OrderNo { get; set; }
            public DateTime Date { get; set; }
            public string SampleRecCondition { get; set; }
            public DateTime DateRec { get; set; }
            public string Notes { get; set; }
            public string WhoAuth { get; set; }
            public DateTime DateAuth { get; set; }
        }

        public class TableData
        {
            public List<List<string>> TableRows;
        }

        public class MetaData
        {
            public string FileName { get; set; }
            public string FuelType { get; set; }
            public string FuelBlend { get; set; }
            public string Date { get; set; }
            public MetaData(string fileName, string fuelType, string fuelBlend, string date)
            {
                FileName = fileName;
                FuelType = fuelType;
                FuelBlend = fuelBlend;
                Date = date;
            }
        }

        public class DataAndSourceDoc
        {
            //holds fuel datas and source pdf as byte array
            public List<List<string>> TableRows { get; set; }
            public byte[] SourceFileBytes { get; set; }
            public MetaData MetaData { get; set; }
            public DataAndSourceDoc(List<List<string>> tableRow, byte[] sourceFileBytes,
                MetaData metaData)
            {
                TableRows = tableRow;
                SourceFileBytes = sourceFileBytes;
                MetaData = metaData;
            }
        }
    }
}