using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MODS.Pages
{
    public class TestModel : PageModel
    {
		//model binding class
		[BindProperty]
		public TestClass TestClass1 { get; set; }

		public void OnPostFormSubmit()
		{
			if (ModelState.IsValid)
			{
				//run functions here
			}
			else
			{
				//go back to the page
			}
		}
	}
	
	public class TestClass
	{
		//add validtion to members of class
		[Required(ErrorMessage = "This Input is Required!")]
		public string Test1 { get; set; }
		[Required]
		[Range(0, 10)] //integer in range 0 to 10
		public int Test2 { get; set; }
	}
}