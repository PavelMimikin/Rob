using System;
using System.Collections;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Property)]
	public class ValidationSetAttribute : ValidationAttribute
	{
		private readonly object[] items;

		public ValidationSetAttribute()
		{
		}

		public ValidationSetAttribute(params object[] items)
		{
		}

		public virtual IEnumerable GetItems()
		{
			return null;
		}

		public override object Check(object value)
		{
			return null;
		}
	}
}
