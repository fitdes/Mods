using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using MODS.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace MODS.Tools
{
    public class PdfDataTags
    {
        //public static TableData ExtractPdfData(string fullText, List<BookEnd> bookEnds)
        //{
        //    TableData tableData = new TableData
        //    {
        //        TableRows = new List<TableRow>()
        //    };

        //    //if (thisPage == 0)
        //    //{

        //    //}

        //    //fuel 1 = 95 RON
        //    //fuel 2 = 98 RON
        //    //fuel 3 = 100 RON
        //    //fuel 4 = 102 RON
        //    //fuel 5 = diesel

        //    //List<BookEnd> bookEnds = new List<BookEnd>();
        //    //bookEnds = PdfBookends.GenerateBookends(fuel);

        //    //find date in first page

        //    tableData.TableRows.Add(new TableRow
        //    {
        //        Columns = new List<TableColumn>
        //            {
        //                new TableColumn{Value = "Test"},
        //                new TableColumn{Value = "Result"},
        //                new TableColumn{Value = "Info"}
        //            }
        //    });

        //    TableRow row = FuelCertStringToList.ExtractDate(fullText);
        //    tableData.TableRows.Add(row);

        //    foreach (BookEnd bookEnd in bookEnds)
        //    {
        //        row = FuelCertStringToList.ExtractString(fullText, bookEnd);

        //        if (row.Columns[1].Value != string.Empty)
        //        {
        //            tableData.TableRows.Add(row);
        //        }
        //    }
        //    return tableData;
        //}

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
            public List<TableRow> TableRows;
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
            public List<TableRow> TableRow { get; set; }
            public byte[] SourceFileBytes { get; set; }
            public MetaData MetaData { get; set; }
            public DataAndSourceDoc(List<TableRow> tableRow, byte[] sourceFileBytes,
                MetaData metaData)
            {
                TableRow = tableRow;
                SourceFileBytes = sourceFileBytes;
                MetaData = metaData;
            }
        }

        //public class DataAndSourceDoc
        //{
        //    //holds fuel datas and source pdf as byte array
        //    public List<TableRow> TableRow { get; set; }
        //    public byte[] SourceFileBytes { get; set; }
        //    public string FileName { get; set; }
        //    //public string Supplier { get; set; }
        //    public string FuelType { get; set; }
        //    public DataAndSourceDoc(List<TableRow> tableRow, byte[] sourceFileBytes,
        //        string fileName, /*string supplier = "", */string fuelType = "")
        //    {
        //        TableRow = tableRow;
        //        SourceFileBytes = sourceFileBytes;
        //        FileName = fileName;
        //        //Supplier = supplier;
        //        FuelType = fuelType;
        //    }
        //}

    }
}