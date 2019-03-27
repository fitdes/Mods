using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Tools
{
    public class PdfBookends
    {
        public static List<PdfDataTags.BookEnd> GenerateBookends(string fuel)
        {
            List<PdfDataTags.BookEnd> bookEnds = new List<PdfDataTags.BookEnd>();
            if (fuel == GlobalNames.gas_95)
            {
                bookEnds.AddRange(Gas_95E10());
            }
            else if (fuel == GlobalNames.gas_98)
            {
                bookEnds.AddRange(Gas_98E0());
            }
            else if (fuel == GlobalNames.diesel)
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
                //new PdfDataTags.BookEnd("Fuel Blend No", "Fuel Blend No:", "", "Contact:", 11),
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
                //new PdfDataTags.BookEnd("Fuel Blend No", "Fuel Blend No:", "", "Contact:", 11),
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
                //new PdfDataTags.BookEnd("Fuel Blend No", "Fuel Blend No:", "", "Contact:", 11),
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
