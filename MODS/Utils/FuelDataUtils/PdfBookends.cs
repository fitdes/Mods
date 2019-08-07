using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Utils.FuelDataUtils
{
    public class PdfBookends
    {
        public static List<PdfDataTags.BookEnd> GenerateBookends(string fuel)
        {
            List<PdfDataTags.BookEnd> bookEnds = new List<PdfDataTags.BookEnd>();
            //foreach (string fuelType in

            if (fuel == FuelGlobalNames.gas_95)
            {
                bookEnds.AddRange(Gas_95E10());
            }
            else if (fuel == FuelGlobalNames.gas_98)
            {
                bookEnds.AddRange(Gas_98E0());
            }
            else if (fuel == FuelGlobalNames.gas_102)
            {
                bookEnds.AddRange(Gas_102());
            }
            else if (fuel == FuelGlobalNames.diesel)
            {
                bookEnds.AddRange(Diesel());
            }
            else
            {
                bookEnds.AddRange(Gas_98E0());
            }
            return bookEnds;
        }

        private static List<PdfDataTags.BookEnd> Gas_95E10()
        {
            List<PdfDataTags.BookEnd> bookEnds = new List<PdfDataTags.BookEnd>
            {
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

        private static List<PdfDataTags.BookEnd> Gas_102()
        {
            List<PdfDataTags.BookEnd> bookEnds = new List<PdfDataTags.BookEnd>
            {
                new PdfDataTags.BookEnd("RON", "RON", "EN ISO 5164", "MON", 4, 101.5, 102.5),
                new PdfDataTags.BookEnd("MON", "MON", "EN ISO 5163", "Density", 3),
                new PdfDataTags.BookEnd("Density", "15°C", "ISO 12185", "DVPE", 5),
                new PdfDataTags.BookEnd("Sulfur", "Sulfur", "EN ISO 20846", "PIONA", 2, '\0', 10.0),
                new PdfDataTags.BookEnd("Ethanol", "Ethanol", "ASTM D6730 mod", "MTBE", 2, 3.7, 4.1),
                new PdfDataTags.BookEnd("Carbon", "Carbon", "ASTM D6730 mod", "Hydrogen", 4),
                new PdfDataTags.BookEnd("Hydrogen", "Hydrogen", "ASTM D6730 mod", "OxygenASTM", 4),
                new PdfDataTags.BookEnd("Oxygen", "OxygenASTM", "ASTM D6730 mod", "Gross", 3),
                new PdfDataTags.BookEnd("Gross Cal. Val.", "Gross Calorific Value", "ASTM D240", "Net", 4),
                new PdfDataTags.BookEnd("Net Cal. Val.", "Net Calorific Value", "ASTM D240", "CONFIDENTIAL", 4),
                new PdfDataTags.BookEnd("E70", "E70", "EN ISO 3405", "E100", 3, 20.0, 48.0),
                new PdfDataTags.BookEnd("E100", "E100", "EN ISO 3405", "E150", 3, 46.0, 71.0),
                new PdfDataTags.BookEnd("E150", "E150", "EN ISO 3405", "E180", 3, 75.0),
                new PdfDataTags.BookEnd("E180", "E180", "EN ISO 3405", "IBP", 3),
                new PdfDataTags.BookEnd("IBP", "IBP", "EN ISO 3405", "10%", 3),
                new PdfDataTags.BookEnd("10% Vol. Evap.", "10% Volume Evaporated", "EN ISO 3405", "20%", 3),
                new PdfDataTags.BookEnd("20% Vol. Evap.", "20% Volume Evaporated", "EN ISO 3405", "30%", 3),
                new PdfDataTags.BookEnd("30% Vol. Evap.", "30% Volume Evaporated", "EN ISO 3405", "40%", 3),
                new PdfDataTags.BookEnd("40% Vol. Evap.", "40% Volume Evaporated", "EN ISO 3405", "50%", 3),
                new PdfDataTags.BookEnd("50% Vol. Evap.", "50% Volume Evaporated", "EN ISO 3405", "60%", 4),
                new PdfDataTags.BookEnd("60% Vol. Evap.", "60% Volume Evaporated", "EN ISO 3405", "70%", 4),
                new PdfDataTags.BookEnd("70% Vol. Evap.", "70% Volume Evaporated", "EN ISO 3405", "80%", 4),
                new PdfDataTags.BookEnd("80% Vol. Evap.", "80% Volume Evaporated", "EN ISO 3405", "90%", 4),
                new PdfDataTags.BookEnd("90% Vol. Evap.", "90% Volume Evaporated", "EN ISO 3405", "95%", 4),
                new PdfDataTags.BookEnd("FBP", "FBP", "EN ISO 3405", "Residue", 4, '\0', 210.0),
                new PdfDataTags.BookEnd("Residue", "Residue", "EN ISO 3405", "Sample", 2)
            };
            return bookEnds;
        }

        private static List<PdfDataTags.BookEnd> Diesel()
        {
            List<PdfDataTags.BookEnd> bookEnds = new List<PdfDataTags.BookEnd>
            {
                new PdfDataTags.BookEnd("Cetane Number", "Cetane Number", "ASTM D613", "Density", 3),
                new PdfDataTags.BookEnd("Density @ 15°C", "Density @ 15°C", "EN ISO 12185 zxz ASTM D4052", "Sulfur", 5),
                new PdfDataTags.BookEnd("CFPP", "CFPP", "EN 116", "Sulfur", 2),
                new PdfDataTags.BookEnd("Sulfur", "Sulfur", "IP 490", "FAME", 2),
                new PdfDataTags.BookEnd("FAME Content", "FAME Content", "EN 14078", "Carbon", 2),
                new PdfDataTags.BookEnd("Carbon", "Carbon", "ASTM D5291", "Hydrogen", 4),
                new PdfDataTags.BookEnd("Hydrogen", "Hydrogen", "ASTM D5291", "Oxygen", 4),
                new PdfDataTags.BookEnd("Oxygen", "Oxygen", "ASTM D6730 mod", "Gross", 3),
                new PdfDataTags.BookEnd("Gross Cal. Val.", "Gross Calorific Value", "ASTM D240", "Net", 4),
                new PdfDataTags.BookEnd("Net Cal. Val.", "Net Calorific Value", "ASTM D240", "Sample", 4)
            };
            return bookEnds;
        }
    }
}
