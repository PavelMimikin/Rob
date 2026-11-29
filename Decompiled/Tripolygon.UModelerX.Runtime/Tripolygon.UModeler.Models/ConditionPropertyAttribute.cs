using System;

namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets.Property)]
public sealed class ConditionPropertyAttribute : Attribute
{
	public string PropertyName { get; }

	public ConditionPropertyType Type { get; set; }

	public ConditionPropertyAttribute(string propertyName)
	{
	}
}
