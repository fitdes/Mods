using MODS.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace MODS.Tools
{
    public class PdfDataTags
    {
        public static TableData ExtractPdfData(string fullText, int thisPage)
        {
            //list for ConcaweGasoline pdf fields
            List<BookEnd> bookEnds = ConcaweGasoline();

            TableData tableData = new TableData
            {
                TableRows = new List<TableRow>()
            };

            if (thisPage == 0)
            {
                tableData.TableRows.Add(new TableRow
                {
                    Columns = new List<TableColumn>
                    {
                        new TableColumn{Value = "Test"},
                        new TableColumn{Value = "Result"},
                        new TableColumn{Value = "Import"}
                    }
                });
            }

            foreach (BookEnd bookEnd in bookEnds)
            {
                TableRow row = FuelCertStringToList.ExtractString(fullText, bookEnd);

                if (row.Columns[1].Value != string.Empty)
                {
                    tableData.TableRows.Add(row);
                }
            }
            return tableData;
        }

        public class BookEnd
        {
            public string Column { get; set; } = string.Empty;
            public string StrStart { get; set; } = string.Empty;
            public string StrEnd { get; set; } = string.Empty;
            public string StrMiddle { get; set; } = string.Empty;
            public int Chars { get; set; }
            public double LimMin { get; set; }
            public double LimMax { get; set; }
            public BookEnd(string column, string strStart, string strMiddle, string strEnd, int chars, double limMin, double limMax)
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

        public class DataandSourceDoc
        {
            //holds fuel datas and source pdf as byte array
            public List<TableRow> TableRow { get; set; }
            public byte[] SourceFile { get; set; }
            public DataandSourceDoc(List<TableRow> tableRow, byte[] sourceFile)
            {
                TableRow = tableRow;
                SourceFile = sourceFile;
            }
        }

        public class TableData
        {
            public List<TableRow> TableRows;
        }

        private static List<BookEnd> ConcaweGasoline()
        {
            double nullDub = -999.999;
            List<BookEnd> bookEnds = new List<BookEnd>
            {
                //start, method/unit and end strings
                //new BookEnd("R.O.N.", "RON", "EN ISO 5164", "MON", 4, 101.5, 102.5),
                //new BookEnd("M.O.N.", "MON", "EN ISO 5163", "Density", 3, 85.0, nullDub),
                //new BookEnd("Carbon", "Carbon", "ASTM D6730 mod% m/m", "Hydrogen", 4, nullDub, nullDub),
                //new BookEnd("Hydrogen", "Hydrogen", "ASTM D6730 mod% m/m", "OxygenASTM", 4, nullDub, nullDub),
                //new BookEnd("Density at 15°C", "Density", "ISO 12185kg/L", "DVPE", 5, 0.7200, 0.7750),
                //new BookEnd("Initial boiling point", "IBP", "EN ISO 3405ºC", "10% Volume Evaporated", 3, nullDub, nullDub),
                //new BookEnd("Temp at 10% vap rec", "10% Volume Evaporated", "EN ISO 3405ºC", "20%", 3, nullDub, nullDub),
                //new BookEnd("Temp at 20% vap rec", "20% Volume Evaporated", "EN ISO 3405ºC", "30%", 3, nullDub, nullDub),
                //new BookEnd("Temp at 30% vap rec", "30% Volume Evaporated", "EN ISO 3405ºC", "40%", 3, nullDub, nullDub),
                //new BookEnd("Temp at 40% vap rec", "40% Volume Evaporated", "EN ISO 3405ºC", "50%", 3, nullDub, nullDub),
                //new BookEnd("Temp at 50% vap rec", "50% Volume Evaporated", "EN ISO 3405ºC", "60%", 4, nullDub, nullDub),
                //new BookEnd("Temp at 60% vap rec", "60% Volume Evaporated", "EN ISO 3405ºC", "70%", 4, nullDub, nullDub),
                //new BookEnd("Temp at 70% vap rec", "70% Volume Evaporated", "EN ISO 3405ºC", "80%", 4, nullDub, nullDub),
                //new BookEnd("Temp at 80% vap rec", "80% Volume Evaporated", "EN ISO 3405ºC", "90%", 4, nullDub, nullDub),
                //new BookEnd("Temp at 90% vap rec", "90% Volume Evaporated", "EN ISO 3405ºC", "95%", 4, nullDub, nullDub),
                //new BookEnd("Final boiling point", "FBP", "EN ISO 3405ºC", "Residue", 4, nullDub, 210.0),
                //new BookEnd("% vap evap at 70°C", "E70", "EN ISO 3405% v/v", "E100", 3, 20.0, 48.0),
                //new BookEnd("% vap evap at 100°C", "E100", "EN ISO 3405% v/v", "E150", 3, 46.0, 71.0),
                //new BookEnd("% vap evap at 150°C", "E150", "EN ISO 3405% v/v", "E180", 3, 75.0, nullDub),
                //new BookEnd("% vap evap at 180°C", "E180", "EN ISO 3405% v/v", "IBP", 3, nullDub, nullDub),
                //new BookEnd("Residue", "Residue", "EN ISO 3405% v/v", "Sample", 2, nullDub, 2.0),
                //new BookEnd("Oxygen", "Oxygen", "ASTM D6730 mod% m/m", "Gross", 3, 1.90, 2.10),
                //new BookEnd("Ethanol", "Ethanol", "ASTM D6730 mod% v/v", "MTBE", 2, 3.7, 4.1),
                //new BookEnd("Net calorific value (LHV)", "Net Calorific Value", "ASTM D240MJ/kg", "Report", 4, nullDub, nullDub),
                //new BookEnd("Gross calorific value", "Gross Calorific Value", "ASTM D240MJ/kg", "Net", 4, nullDub, nullDub),
                //new BookEnd("Sulphur content", "Sulfur", "EN ISO 20846mg/kg", "Aromatics", 2, nullDub, 10.0)

                new BookEnd("RON", "RON", "EN ISO 5164", "MON", 4, 101.5, 102.5),
                new BookEnd("MON", "MON", "EN ISO 5163", "Density", 3, 85.0, nullDub),
                new BookEnd("Density @ 15°C", "Density", "ISO 12185kg/L", "DVPE", 5, 0.7200, 0.7750),
                new BookEnd("Sulfur", "Sulfur", "EN ISO 20846mg/kg", "Aromatics", 2, nullDub, 10.0),
                new BookEnd("Ethanol", "Ethanol", "ASTM D6730 mod% v/v", "MTBE", 2, 3.7, 4.1),
                new BookEnd("Carbon", "Carbon", "ASTM D6730 mod% m/m", "Hydrogen", 4, nullDub, nullDub),
                new BookEnd("Hydrogen", "Hydrogen", "ASTM D6730 mod% m/m", "OxygenASTM", 4, nullDub, nullDub),
                new BookEnd("Oxygen", "Oxygen", "ASTM D6730 mod% m/m", "Gross", 3, 1.90, 2.10),
                new BookEnd("Gross Cal. Val.", "Gross Calorific Value", "ASTM D240MJ/kg", "Net", 4, nullDub, nullDub),
                new BookEnd("Net Cal. Val.", "Net Calorific Value", "ASTM D240MJ/kg", "Report", 4, nullDub, nullDub),
                new BookEnd("E70", "E70", "EN ISO 3405% v/v", "E100", 3, 20.0, 48.0),
                new BookEnd("E100", "E100", "EN ISO 3405% v/v", "E150", 3, 46.0, 71.0),
                new BookEnd("E150", "E150", "EN ISO 3405% v/v", "E180", 3, 75.0, nullDub),
                new BookEnd("E180", "E180", "EN ISO 3405% v/v", "IBP", 3, nullDub, nullDub),
                new BookEnd("IBP", "IBP", "EN ISO 3405ºC", "10% Volume Evaporated", 3, nullDub, nullDub),
                new BookEnd("10% Vol. Evap.", "10% Volume Evaporated", "EN ISO 3405ºC", "20%", 3, nullDub, nullDub),
                new BookEnd("20% Vol. Evap.", "20% Volume Evaporated", "EN ISO 3405ºC", "30%", 3, nullDub, nullDub),
                new BookEnd("30% Vol. Evap.", "30% Volume Evaporated", "EN ISO 3405ºC", "40%", 3, nullDub, nullDub),
                new BookEnd("40% Vol. Evap.", "40% Volume Evaporated", "EN ISO 3405ºC", "50%", 3, nullDub, nullDub),
                new BookEnd("50% Vol. Evap.", "50% Volume Evaporated", "EN ISO 3405ºC", "60%", 4, nullDub, nullDub),
                new BookEnd("60% Vol. Evap.", "60% Volume Evaporated", "EN ISO 3405ºC", "70%", 4, nullDub, nullDub),
                new BookEnd("70% Vol. Evap.", "70% Volume Evaporated", "EN ISO 3405ºC", "80%", 4, nullDub, nullDub),
                new BookEnd("80% Vol. Evap.", "80% Volume Evaporated", "EN ISO 3405ºC", "90%", 4, nullDub, nullDub),
                new BookEnd("90% Vol. Evap.", "90% Volume Evaporated", "EN ISO 3405ºC", "95%", 4, nullDub, nullDub),
                new BookEnd("FBP", "FBP", "EN ISO 3405ºC", "Residue", 4, nullDub, 210.0),
                new BookEnd("Residue", "Residue", "EN ISO 3405% v/v", "Sample", 2, nullDub, 2.0)                
            };
            return bookEnds;
        }
    }
}