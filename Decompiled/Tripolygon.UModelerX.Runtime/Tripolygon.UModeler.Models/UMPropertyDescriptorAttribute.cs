using System;

namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets.Class)]
public class UMPropertyDescriptorAttribute : Attribute
{
	public Type Type { get; }

	public UMPropertyDescriptorAttribute(Type type)
	{
	}
}
