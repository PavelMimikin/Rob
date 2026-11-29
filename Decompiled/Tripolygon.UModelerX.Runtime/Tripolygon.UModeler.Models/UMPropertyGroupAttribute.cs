using System;

namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets.Class)]
public class UMPropertyGroupAttribute : Attribute
{
	public string Name { get; }

	public string Category { get; set; }

	public UMPropertyGroupAttribute()
	{
	}

	public UMPropertyGroupAttribute(string name)
	{
	}

	public UMPropertyGroupAttribute(Type type)
	{
	}
}
