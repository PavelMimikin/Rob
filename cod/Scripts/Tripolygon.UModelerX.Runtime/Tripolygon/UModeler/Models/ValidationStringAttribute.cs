using System;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Property)]
	public class ValidationStringAttribute : ValidationAttribute
	{
		public bool AllowNull { get; set; }

		public bool AllowEmpty { get; set; }

		public override object Check(object value)
		{
			return null;
		}
	}
}
