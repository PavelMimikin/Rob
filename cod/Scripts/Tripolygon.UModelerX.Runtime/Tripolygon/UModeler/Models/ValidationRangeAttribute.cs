using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Property)]
	public class ValidationRangeAttribute : ValidationAttribute
	{
		[CompilerGenerated]
		private readonly float _003CMin_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMax_003Ek__BackingField;

		public float Min
		{
			[CompilerGenerated]
			get
			{
				return _003CMin_003Ek__BackingField;
			}
		}

		public float Max
		{
			[CompilerGenerated]
			get
			{
				return _003CMax_003Ek__BackingField;
			}
		}

		public ValidationRangeAttribute(float min, float max)
		{
		}

		public override object Check(object value)
		{
			return null;
		}
	}
}
