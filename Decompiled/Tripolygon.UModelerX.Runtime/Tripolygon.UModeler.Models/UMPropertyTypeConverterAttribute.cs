using System;

namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets.Class)]
public class UMPropertyTypeConverterAttribute : Attribute
{
	public Type Type { get; }

	public UMPropertyTypeConverterAttribute(Type type)
	{
	}
}
