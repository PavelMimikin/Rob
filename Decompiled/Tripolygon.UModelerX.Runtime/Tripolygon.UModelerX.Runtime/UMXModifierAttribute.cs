using System;

namespace Tripolygon.UModelerX.Runtime;

[AttributeUsage(AttributeTargets.Class)]
public class UMXModifierAttribute : Attribute
{
	public string Name { get; }

	public Type DescriptorType { get; set; }

	public string DocumentUrl { get; set; }

	public UMXModifierAttribute()
	{
	}

	public UMXModifierAttribute(string name)
	{
	}
}
