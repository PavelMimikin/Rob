using System;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Property)]
	public class SliderTickAttribute : ValidationAttribute
	{
		public float[] Values { get; private set; }

		public float First { get; private set; }

		public float Last { get; private set; }

		public SliderTickAttribute(params float[] values)
		{
		}

		public override object Check(object value)
		{
			return null;
		}

		private float ValidateValue(float value)
		{
			return 0f;
		}
	}
}
