using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Data;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.IO;
using ExcelDataReader;
using MODS.Utils.ETSCheckerUtils;
using Microsoft.Extensions.FileProviders;

namespace MODS.Utils.ETSCheckerUtils
{
    public class ETS
    {
        public static List<List<string>> getETS(string fileName, DataSet ds, string cellLoc)
        {
            List<DataSet> ETSs = getETSDataset(fileName, ds);

            if (cellLoc != "All Cells")
            {
                DataSet ETS;
                List<List<string>> etsLL = new List<List<string>>();
                int cellNo = Convert.ToInt16(Regex.Match(cellLoc, @"(?<=Cell)[01][0-9]").Value);            //If individual cell selected from dropdown then get cell number
                if (ETSs.Count() == 12)
                {
                    ETS = ETSs[cellNo - 1];                     //If dataset list has 12 elements (i.e. input file is ETS timeline) then get that cell's ETS
                }
                else
                {
                    ETS = ETSs[0];                              //Else get the first and only dataset in list as the cell's ETS
                    //return new List<List<string>> { new List<string> { ETS.Tables[0].TableName } };
                }
                if (ETS.Tables.Count > 0)
                {
                    etsLL = DStoLists.readETS(ETS);           //If ETS is valid then convert dataset to list of list of strings
                }
                else
                {
                    //Message saying enter valid ETS 
                }
                return etsLL;
            }
            else
            {
                //Loop for all data tables
                return new List<List<string>>();
            }
        }

        private static List<DataSet> getETSDataset(string fileName, DataSet dataSet)
        {
            try
            {
                List<string> ETSlocs = new List<string>();
                List<DataSet> ETSs = new List<DataSet>();
                if (fileName.Contains("Timeline"))
                {
                    ETSlocs = DStoLists.readTimeline(dataSet);        //If input file is the ETS timeline then get locations of all cell's ETS from input dataset
                    foreach (string loc in ETSlocs)
                    {
                        string filePath = string.Empty;
                        if (loc.Contains("ETS Store"))
                        {
                            filePath = Regex.Match(loc, @"(?<=ETS Store\\).*$").Value;
                        }
                        else
                        {
                            filePath = loc;
                        }
                        try
                        {
                            IFileProvider fileProvider = new PhysicalFileProvider(@"\\10.147.210.4\ETS Documents\ETS Store\");
                            var fileInfo = fileProvider.GetFileInfo(filePath);

                            //IFileProvider fileProvider = new PhysicalFileProvider(@"C:\TestEngineering\");
                            //var fileInfo = fileProvider.GetFileInfo(@"MCTB V12 Eng 53921_X0_150hr High Speed Test_ETS.xlsm");
                            Stream s = fileInfo.CreateReadStream();
                            IExcelDataReader excelReader = ExcelReaderFactory.CreateOpenXmlReader(s);           //Convert each ETS to dataset then add to list
                            DataSet ds = excelReader.AsDataSet();
                            ETSs.Add(ds);
                            s.Dispose();
                            
                        }
                        catch (FileNotFoundException ex)
                        {
                            ETSs.Add(new DataSet());                                                            //If ETS location from the ETS timeline doesn't work then add blank dataset to list
                        }
                    }
                }
                else
                {
                    ETSs.Add(dataSet);                              //If input file isn't the ETS timeline then just add input dataset to list
                }

                return ETSs;                        //Return list of 12 datasets if input file is the ETS timeline or 1 dataset if input file is just an ETS
            }
            catch (Exception e)
            {
                DataSet d = new DataSet();
                //d.DataSetName = e.Message;
                //d.Tables.Add(new DataTable(e.Message));
                return new List<DataSet> { d };
            }
        }

        public static MemoryStream autoGetTimeline()
        {
            try
            {
                IFileProvider fileProvider = new PhysicalFileProvider(@"\\10.147.210.4\ETS Documents\ETS Store\");
                var fileInfo = fileProvider.GetFileInfo("Current ETS's_Timeline.xlsx");
                MemoryStream ms = new MemoryStream();
                Stream stream = fileInfo.CreateReadStream();
                stream.CopyTo(ms);
                stream.Dispose();
                return ms;
            }
            catch (Exception)
            {
                return null;
            }
            
        }
    }
}
