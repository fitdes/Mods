using MODS.Utils.TestEngDb;
using System;
using System.Collections.Generic;

namespace MODS.Utils.FuelDataUtils
{
    public static class FuelPDFToParameters
    {
        public static FuelType Assign(FuelType fuelType, List<decimal> values)
        {
            if (fuelType.FuelType1.Contains("95") || fuelType.FuelType1.Contains("98"))
            {
                fuelType.Ron = values[0];
                fuelType.Mon = values[1];
                fuelType.Density = values[2];
                fuelType.Sulfur = values[3];
                fuelType.Ethanol = values[4];
                fuelType.Carbon = values[5];
                fuelType.Hydrogen = values[6];
                fuelType.Oxygen = values[7];
                fuelType.GrossCalVal = values[8];
                fuelType.NetCalVal = values[9];
                fuelType.E70 = values[10];
                fuelType.E100 = values[11];
                fuelType.E150 = values[12];
                fuelType.E180 = values[13];
                fuelType.Ibp = values[14];
                fuelType.VolEvap10 = values[15];
                fuelType.VolEvap20 = values[16];
                fuelType.VolEvap30 = values[17];
                fuelType.VolEvap40 = values[18];
                fuelType.VolEvap50 = values[19];
                fuelType.VolEvap60 = values[20];
                fuelType.VolEvap70 = values[21];
                fuelType.VolEvap80 = values[22];
                fuelType.VolEvap90 = values[23];
                fuelType.Fbp = values[24];
                fuelType.Residue = values[25];
                fuelType.HcRatio = values[26];
                fuelType.OcRatio = values[27];
                fuelType.AfrStoich = values[28];
                fuelType.AfrStoichOxy = values[29];
                fuelType.Hpluscpluso = values[30];
            }
            else if (fuelType.FuelType1.Contains("102"))
            {
                fuelType.Ron = values[0];
                fuelType.Mon = values[1];
                fuelType.Density = values[2];
                fuelType.Sulfur = values[3];
                fuelType.Ethanol = values[4];
                fuelType.Carbon = values[5];
                fuelType.Hydrogen = values[6];
                fuelType.Oxygen = values[7];
                fuelType.GrossCalVal = values[8];
                fuelType.NetCalVal = values[9];
                fuelType.E70 = values[10];
                fuelType.E100 = values[11];
                fuelType.E150 = values[12];
                fuelType.E180 = values[13];
                fuelType.Ibp = values[14];
                fuelType.VolEvap10 = values[15];
                fuelType.VolEvap20 = values[16];
                fuelType.VolEvap30 = values[17];
                fuelType.VolEvap40 = values[18];
                fuelType.VolEvap50 = values[19];
                fuelType.VolEvap60 = values[20];
                fuelType.VolEvap70 = values[21];
                fuelType.VolEvap80 = values[22];
                fuelType.VolEvap90 = values[23];
                fuelType.Fbp = values[24];
                fuelType.Residue = values[25];
                fuelType.HcRatio = values[26];
                fuelType.OcRatio = values[27];
                fuelType.AfrStoich = values[28];
                fuelType.AfrStoichOxy = values[29];
                fuelType.Hpluscpluso = values[30];
            }
            else //diesel
            {
                fuelType.CetaneNo = values[0];
                fuelType.Density = values[1];
                fuelType.Cfpp = values[2];
                fuelType.Sulfur = values[3];
                fuelType.FameContent = values[4];
                fuelType.Carbon = values[5];
                fuelType.Hydrogen = values[6];
                fuelType.Oxygen = values[7];
                fuelType.GrossCalVal = values[8];
                fuelType.NetCalVal = values[9];
            }
            return fuelType;
        }
    }
}
