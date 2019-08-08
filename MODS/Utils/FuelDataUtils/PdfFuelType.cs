using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Utils.FuelDataUtils
{
    public class PdfFuelType
    {
        public static string Fuel(string s)
        {
            List<string> fuelInfo = new List<string>();
            if (s.Contains("R95") || s.Contains("95RON"))
            {
                return FuelGlobalNames.gas_95;
            }
            else
            {
                if (s.Contains("R98") || s.Contains("98RON") || s.Contains("98 RON"))
                {
                    return FuelGlobalNames.gas_98;
                }
                else
                {
                    //if (s.Contains("R100"))
                    //{
                    //    return 3;
                    //}
                    //else
                    //{
                    if (s.Contains("R102"))
                    {
                        return FuelGlobalNames.gas_102;
                    }
                    else
                    {
                        if (s.Contains("Diesel"))
                        {
                            return FuelGlobalNames.diesel;
                        }
                        else
                        {
                            return "";
                        }
                    }
                }
            }
        }
    }
}

/*
 *R95/R98/10 --> 95.0 ~ 95.5 
 *R95 --> 95.0 ~ 95.5 
 *R100 --> 99.5 ~ 100.5
 *R98 NOT R95 --> 97.5 ~ 98.5
 *R102 --> 101.5 ~ 102.5
 *Diesel
 */
