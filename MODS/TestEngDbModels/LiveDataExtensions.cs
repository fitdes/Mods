using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MODS.TestEngDbModels
{
    [ModelMetadataType(typeof(MetaData))]
    public partial class LiveData
    {
        public class MetaData
        {

        }
    }
}