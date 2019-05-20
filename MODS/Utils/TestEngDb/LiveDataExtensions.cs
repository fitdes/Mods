using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.TestEngDb
{
    [ModelMetadataType(typeof(MetaData))]
    public partial class LiveData
    {
        public class MetaData
        {

        }
    }
}