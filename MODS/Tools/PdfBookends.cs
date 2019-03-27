using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Tools
{
    public class PdfBookends
    {
        private static readonly string methodEvap3405 = "EN ISO 3405ºC";
        private static readonly string[] methodEvap = { "EN ISO 3405ºC", "ASTM D86ºC" };

        public static List<PdfDataTags.BookEnd> GenerateBookends(int fuel)
        {
            List<PdfDataTags.BookEnd> bookEnds = new List<PdfDataTags.BookEnd>();
            switch (fuel)
            {
                case 1:
                    bookEnds.AddRange(Gas_95E10());
                    break;
                case 2:
                    bookEnds.AddRange(Gas_98E0());
                    break;
                case 3:
                    bookEnds.Add(new PdfDataTags.BookEnd("RON", "RON", "EN ISO 5164", "MON", 4, 99.5, 100.5));
                    break;
                case 4:
                    bookEnds.Add(new PdfDataTags.BookEnd("RON", "RON", "EN ISO 5164", "MON", 4, 101.5, 102.5));
                    break;
                case 5:
                    bookEnds.AddRange(Diesel());
                    break;
                default:
                    bookEnds.AddRange(Gas_98E0());
                    break;
            }

            return bookEnds;
        }

        private static List<PdfDataTags.BookEnd> CommonGasoline()
        {
            double nullVal = -999.999;
            List<PdfDataTags.BookEnd> bookEnds = new List<PdfDataTags.BookEnd>
            {
                new PdfDataTags.BookEnd("MON", "MON", "EN ISO 5163", "Density", 3, 85.0, nullVal),
                new PdfDataTags.BookEnd("Density @ 15°C", "Density", "ISO 12185kg/L", "DVPE", 5, 0.7200, 0.7750),
                new PdfDataTags.BookEnd("Sulfur", "Sulfur", "EN ISO 20846mg/kg", "Aromatics", 2, nullVal, 10.0),
                new PdfDataTags.BookEnd("Ethanol", "Ethanol", "ASTM D6730 mod% v/v", "MTBE", 2, 3.7, 4.1),
                new PdfDataTags.BookEnd("Carbon", "Carbon", "ASTM D6730 mod% m/m", "Hydrogen", 4, nullVal, nullVal),
                new PdfDataTags.BookEnd("Hydrogen", "Hydrogen", "ASTM D6730 mod% m/m", "OxygenASTM", 4, nullVal, nullVal),
                new PdfDataTags.BookEnd("Oxygen", "Oxygen", "ASTM D6730 mod% m/m", "Gross", 3, 1.90, 2.10),
                new PdfDataTags.BookEnd("Gross Cal. Val.", "Gross Calorific Value", "ASTM D240MJ/kg", "Net", 4, nullVal, nullVal),
                new PdfDataTags.BookEnd("Net Cal. Val.", "Net Calorific Value", "ASTM D240MJ/kg", "Report", 4, nullVal, nullVal),
                new PdfDataTags.BookEnd("E70", "E70", "EN ISO 3405% v/v", "E100", 3, 20.0, 48.0),
                new PdfDataTags.BookEnd("E100", "E100", "EN ISO 3405% v/v", "E150", 3, 46.0, 71.0),
                new PdfDataTags.BookEnd("E150", "E150", "EN ISO 3405% v/v", "E180", 3, 75.0, nullVal),
                new PdfDataTags.BookEnd("E180", "E180", "EN ISO 3405% v/v", "IBP", 3, nullVal, nullVal),
                new PdfDataTags.BookEnd("IBP", "IBP", methodEvap3405, "10% Volume Evaporated", 3, nullVal, nullVal),
                new PdfDataTags.BookEnd("10% Vol. Evap.", "10% Volume Evaporated", methodEvap3405, "20%", 3, nullVal, nullVal),
                new PdfDataTags.BookEnd("20% Vol. Evap.", "20% Volume Evaporated", methodEvap3405, "30%", 3, nullVal, nullVal),
                new PdfDataTags.BookEnd("30% Vol. Evap.", "30% Volume Evaporated", methodEvap3405, "40%", 3, nullVal, nullVal),
                new PdfDataTags.BookEnd("40% Vol. Evap.", "40% Volume Evaporated", methodEvap3405, "50%", 3, nullVal, nullVal),
                new PdfDataTags.BookEnd("50% Vol. Evap.", "50% Volume Evaporated", methodEvap3405, "60%", 4, nullVal, nullVal),
                new PdfDataTags.BookEnd("60% Vol. Evap.", "60% Volume Evaporated", methodEvap3405, "70%", 4, nullVal, nullVal),
                new PdfDataTags.BookEnd("70% Vol. Evap.", "70% Volume Evaporated", methodEvap3405, "80%", 4, nullVal, nullVal),
                new PdfDataTags.BookEnd("80% Vol. Evap.", "80% Volume Evaporated", methodEvap3405, "90%", 4, nullVal, nullVal),
                new PdfDataTags.BookEnd("90% Vol. Evap.", "90% Volume Evaporated", methodEvap3405, "95%", 4, nullVal, nullVal),
                new PdfDataTags.BookEnd("FBP", "FBP", methodEvap3405, "Residue", 4, nullVal, 210.0),
                new PdfDataTags.BookEnd("Residue", "Residue", "EN ISO 3405% v/v", "Sample", 2, nullVal, 2.0)
            };
            return bookEnds;
        }

        private static List<PdfDataTags.BookEnd> Gas_95E10()
        {
            List<PdfDataTags.BookEnd> bookEnds = new List<PdfDataTags.BookEnd>
            {
                new PdfDataTags.BookEnd("Fuel Blend No", "Fuel Blend No:", "", "Contact:", 11),
                new PdfDataTags.BookEnd("RON", "RON", "EN ISO 5164", "MON", 3, 95.0, 96.0),
                new PdfDataTags.BookEnd("MON", "MON", "EN ISO 5163", "Density", 3),
                new PdfDataTags.BookEnd("Density", "15°C", "ISO 12185", "DVPE", 5, 0.7200, 0.7750),
                new PdfDataTags.BookEnd("Sulfur", "Sulfur", "EN ISO 20846", "Water", 2, '\0', 10.0),
                new PdfDataTags.BookEnd("Ethanol", "Ethanol", "ASTM D6730 mod", "i-Propanol", 3, 9.5, 10.5),
                new PdfDataTags.BookEnd("Carbon", "Carbon", "ASTM D6730 mod", "Hydrogen", 4),
                new PdfDataTags.BookEnd("Hydrogen", "Hydrogen", "ASTM D6730 mod", "OxygenASTM", 4),
                new PdfDataTags.BookEnd("Oxygen", "OxygenASTM", "ASTM D6730 mod", "C/H", 3),
                new PdfDataTags.BookEnd("Gross Cal. Val.", "Gross Calorific Value", "ASTM D3338 mod", "Net", 4),
                new PdfDataTags.BookEnd("Net Cal. Val.", "Net Calorific Value", "ASTM D3338", "Report", 4),
                new PdfDataTags.BookEnd("E70", "E70", "ASTM D86", "E100", 3, 34.0, 46.0),
                new PdfDataTags.BookEnd("E100", "E100", "ASTM D86", "E150", 3, 54.0, 62.0),
                new PdfDataTags.BookEnd("E150", "E150", "ASTM D86", "E180", 3, 86.0, 94.0),
                new PdfDataTags.BookEnd("E180", "E180", "ASTM D86", "IBP", 3),
                new PdfDataTags.BookEnd("IBP", "IBP", "ASTM D86", "10%", 3),
                new PdfDataTags.BookEnd("10% Vol. Evap.", "10% Volume Evaporated", "ASTM D86", "20%", 3),
                new PdfDataTags.BookEnd("20% Vol. Evap.", "20% Volume Evaporated", "ASTM D86", "30%", 3),
                new PdfDataTags.BookEnd("30% Vol. Evap.", "30% Volume Evaporated", "ASTM D86", "40%", 3),
                new PdfDataTags.BookEnd("40% Vol. Evap.", "40% Volume Evaporated", "ASTM D86", "50%", 3),
                new PdfDataTags.BookEnd("50% Vol. Evap.", "50% Volume Evaporated", "ASTM D86", "60%", 3),
                new PdfDataTags.BookEnd("60% Vol. Evap.", "60% Volume Evaporated", "ASTM D86", "70%", 4),
                new PdfDataTags.BookEnd("70% Vol. Evap.", "70% Volume Evaporated", "ASTM D86", "80%", 4),
                new PdfDataTags.BookEnd("80% Vol. Evap.", "80% Volume Evaporated", "ASTM D86", "90%", 4),
                new PdfDataTags.BookEnd("90% Vol. Evap.", "90% Volume Evaporated", "ASTM D86", "95%", 4),
                new PdfDataTags.BookEnd("FBP", "FBP", "ASTM D86", "Residue", 4, 170.0, 195.0),
                new PdfDataTags.BookEnd("Residue", "Residue", "ASTM D86", "Sample", 2, '\0', 2.0)
            };
            return bookEnds;
        }

        private static List<PdfDataTags.BookEnd> Gas_98E0()
        {
            List<PdfDataTags.BookEnd> bookEnds = new List<PdfDataTags.BookEnd>
            {
                new PdfDataTags.BookEnd("Fuel Blend No", "Fuel Blend No:", "", "Contact:", 11),
                new PdfDataTags.BookEnd("RON", "RON", "EN ISO 5164", "MON", 3, 98.0, 99.5),
                new PdfDataTags.BookEnd("MON", "MON", "EN ISO 5163", "Density", 3),
                new PdfDataTags.BookEnd("Density", "15°C", "ISO 12185", "DVPE", 5),
                new PdfDataTags.BookEnd("Sulfur", "Sulfur", "EN ISO 20846", "PIONA", 2, '\0', 10.0),
                new PdfDataTags.BookEnd("Ethanol", "Ethanol", "ASTM D6730 mod", "MTBE", 2, '\0', 0.101),
                new PdfDataTags.BookEnd("Carbon", "Carbon", "ASTM D6730 mod", "Hydrogen", 4),
                new PdfDataTags.BookEnd("Hydrogen", "Hydrogen", "ASTM D6730 mod", "OxygenASTM", 4),
                new PdfDataTags.BookEnd("Oxygen", "OxygenASTM", "ASTM D6730 mod", "Gross", 3),
                new PdfDataTags.BookEnd("Gross Cal. Val.", "Gross Calorific Value", "ASTM D3338 mod", "Net", 4),
                new PdfDataTags.BookEnd("Net Cal. Val.", "Net Calorific Value", "ASTM D3338", "CONFIDENTIAL", 4),
                new PdfDataTags.BookEnd("E70", "E70", "ASTM D86", "E100", 3, 22.0, 50.0),
                new PdfDataTags.BookEnd("E100", "E100", "ASTM D86", "E150", 3, 46.0, 71.0),
                new PdfDataTags.BookEnd("E150", "E150", "ASTM D86", "E180", 3, 75.0),
                new PdfDataTags.BookEnd("E180", "E180", "ASTM D86", "IBP", 3),
                new PdfDataTags.BookEnd("IBP", "IBP", "ASTM D86", "10%", 3),
                new PdfDataTags.BookEnd("10% Vol. Evap.", "10% Volume Evaporated", "ASTM D86", "20%", 3),
                new PdfDataTags.BookEnd("20% Vol. Evap.", "20% Volume Evaporated", "ASTM D86", "30%", 3),
                new PdfDataTags.BookEnd("30% Vol. Evap.", "30% Volume Evaporated", "ASTM D86", "40%", 3),
                new PdfDataTags.BookEnd("40% Vol. Evap.", "40% Volume Evaporated", "ASTM D86", "50%", 3),
                new PdfDataTags.BookEnd("50% Vol. Evap.", "50% Volume Evaporated", "ASTM D86", "60%", 3),
                new PdfDataTags.BookEnd("60% Vol. Evap.", "60% Volume Evaporated", "ASTM D86", "70%", 4),
                new PdfDataTags.BookEnd("70% Vol. Evap.", "70% Volume Evaporated", "ASTM D86", "80%", 4),
                new PdfDataTags.BookEnd("80% Vol. Evap.", "80% Volume Evaporated", "ASTM D86", "90%", 4),
                new PdfDataTags.BookEnd("90% Vol. Evap.", "90% Volume Evaporated", "ASTM D86", "95%", 4),
                new PdfDataTags.BookEnd("FBP", "FBP", "ASTM D86", "Residue", 4, '\0', 210.0),
                new PdfDataTags.BookEnd("Residue", "Residue", "ASTM D86", "Sample", 2)
            };
            return bookEnds;
        }

        private static List<PdfDataTags.BookEnd> Diesel()
        {
            List<PdfDataTags.BookEnd> bookEnds = new List<PdfDataTags.BookEnd>
            {
                new PdfDataTags.BookEnd("Fuel Blend No", "Fuel Blend No:", "", "Contact:", 11),
                new PdfDataTags.BookEnd("RON", "RON", "EN ISO 5164", "MON", 3, 98.0, 99.5),
                new PdfDataTags.BookEnd("MON", "MON", "EN ISO 5163", "Density", 3),
                new PdfDataTags.BookEnd("Density", "15°C", "ISO 12185", "DVPE", 5),
                new PdfDataTags.BookEnd("Sulfur", "Sulfur", "EN ISO 20846", "PIONA", 2, '\0', 10.0),
                new PdfDataTags.BookEnd("Ethanol", "Ethanol", "ASTM D6730 mod", "MTBE", 2, '\0', 0.101),
                new PdfDataTags.BookEnd("Carbon", "Carbon", "ASTM D6730 mod", "Hydrogen", 4),
                new PdfDataTags.BookEnd("Hydrogen", "Hydrogen", "ASTM D6730 mod", "OxygenASTM", 4),
                new PdfDataTags.BookEnd("Oxygen", "OxygenASTM", "ASTM D6730 mod", "Gross", 3),
                new PdfDataTags.BookEnd("Gross Cal. Val.", "Gross Calorific Value", "ASTM D3338 mod", "Net", 4),
                new PdfDataTags.BookEnd("Net Cal. Val.", "Net Calorific Value", "ASTM D3338", "CONFIDENTIAL", 4),
                new PdfDataTags.BookEnd("E70", "E70", "ASTM D86", "E100", 3, 22.0, 50.0),
                new PdfDataTags.BookEnd("E100", "E100", "ASTM D86", "E150", 3, 46.0, 71.0),
                new PdfDataTags.BookEnd("E150", "E150", "ASTM D86", "E180", 3, 75.0, '\0'),
                new PdfDataTags.BookEnd("E180", "E180", "ASTM D86", "IBP", 3),
                new PdfDataTags.BookEnd("IBP", "IBP", "ASTM D86", "10%", 3),
                new PdfDataTags.BookEnd("10% Vol. Evap.", "10% Volume Evaporated", "ASTM D86", "20%", 3),
                new PdfDataTags.BookEnd("20% Vol. Evap.", "20% Volume Evaporated", "ASTM D86", "30%", 3),
                new PdfDataTags.BookEnd("30% Vol. Evap.", "30% Volume Evaporated", "ASTM D86", "40%", 3),
                new PdfDataTags.BookEnd("40% Vol. Evap.", "40% Volume Evaporated", "ASTM D86", "50%", 3),
                new PdfDataTags.BookEnd("50% Vol. Evap.", "50% Volume Evaporated", "ASTM D86", "60%", 3),
                new PdfDataTags.BookEnd("60% Vol. Evap.", "60% Volume Evaporated", "ASTM D86", "70%", 4),
                new PdfDataTags.BookEnd("70% Vol. Evap.", "70% Volume Evaporated", "ASTM D86", "80%", 4),
                new PdfDataTags.BookEnd("80% Vol. Evap.", "80% Volume Evaporated", "ASTM D86", "90%", 4),
                new PdfDataTags.BookEnd("90% Vol. Evap.", "90% Volume Evaporated", "ASTM D86", "95%", 4),
                new PdfDataTags.BookEnd("FBP", "FBP", "ASTM D86", "Residue", 4, '\0', 210.0),
                new PdfDataTags.BookEnd("Residue", "Residue", "ASTM D86", "Sample", 2)
            };
            return bookEnds;
        }


        private static List<PdfDataTags.BookEnd> CommonDiesel()
        {
            double nullVal = -999.999;
            List<PdfDataTags.BookEnd> bookEnds = new List<PdfDataTags.BookEnd>
            {
                new PdfDataTags.BookEnd("MON", "MON", "EN ISO 5163", "Density", 3, 85.0, nullVal),

                new PdfDataTags.BookEnd("Residue", "Residue", "EN ISO 3405% v/v", "Sample", 2, nullVal, 2.0)
                };
            return bookEnds;
        }
    }
}
