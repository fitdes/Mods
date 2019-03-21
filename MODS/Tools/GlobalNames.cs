using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Tools
{
    public class GlobalNames
    {
        //http session objects
        public static readonly string httpSessObj_FuelCert = "FuelData_NewCert";
        public static readonly string httpSessObj_PdfBytes = "PdfByteArray";

        //asp model expressions
        public static readonly string aspModel_FuelPdfSupplier = "Pdf_Data.Supplier";
        public static readonly string aspModel_FuelPdf = "Pdf_Data.Document";
        public static readonly string aspModel_FuelPdfLabel = "Pdf_Data_Document";

        //on screen text
        public static readonly string text_RequiredFieldNotice = " Denotes Required Field";
        public static readonly string text_ChosenFile = "Chosen file:";
    }
}
