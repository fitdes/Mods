using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IO;
using System.Linq;

namespace UtilitiesExtensionsLib.Extensions
{
	[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	public class FileExtensionsAttribute : ValidationAttribute
	{
		private string _extensions;

		public string Extensions
		{
			// Default file extensions match those from jquery validate.
			get => string.IsNullOrWhiteSpace(_extensions) ? "pdf" : _extensions;
			set => _extensions = value;
		}

		private string ExtensionsFormatted => ExtensionsParsed.Aggregate((left, right) => left + ", " + right);

		private string ExtensionsNormalized =>
			Extensions.Replace(" ", string.Empty).Replace(".", string.Empty).ToLowerInvariant();

		private IEnumerable<string> ExtensionsParsed
		{
			get { return ExtensionsNormalized.Split(',').Select(e => "." + e); }
		}

		public override string FormatErrorMessage(string name) =>
			string.Format(CultureInfo.CurrentCulture, ErrorMessageString, name, ExtensionsFormatted);

		public override bool IsValid(object value)
		{
			if (value == null)
			{
				return true;
			}

			var valueAsIFormFile = value as IFormFile;
			if (valueAsIFormFile != null)
			{
				return ValidateExtension(valueAsIFormFile.FileName);
			}

			var valueAsString = value as string;
			if (valueAsString != null)
			{
				return ValidateExtension(valueAsString);
			}

			return false;
		}

		private bool ValidateExtension(string fileName)
		{
			return ExtensionsParsed.Contains(Path.GetExtension(fileName).ToLowerInvariant());
		}
	}
}
