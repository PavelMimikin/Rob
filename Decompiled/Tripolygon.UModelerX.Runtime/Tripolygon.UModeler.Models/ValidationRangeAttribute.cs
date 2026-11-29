using System;

namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets.Property)]
public class ValidationRangeAttribute : ValidationAttribute
{
	public float Min { get; }

	public float Max { get; }

	public ValidationRangeAttribute(float min, float max)
	{
	}

	public override object Check(object value)
	{
		return null;
	}
}
