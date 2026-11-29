using System;

namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets.Class)]
public class UMPropertyTypeAttribute : Attribute
{
	public Type PropertyType { get; }

	public UMPropertyTypeAttribute(Type propertyType)
	{
	}
}
