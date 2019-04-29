using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbEFModel
{
	[ModelMetadataType(typeof(MetaData))]
	public partial class eng
	{
		public class MetaData	//internal subclass --> only visible within class containing it
		{
			//[Required]
			//public int locationTypeId { get; set; }
		}
	}
}
