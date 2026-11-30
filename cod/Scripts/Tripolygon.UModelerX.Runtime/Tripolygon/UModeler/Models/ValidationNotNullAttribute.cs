using System;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Property)]
	public class ValidationNotNullAttribute : ValidationAttribute
	{
		public override object Check(object value)
		{
			return null;
		}
	}
}
