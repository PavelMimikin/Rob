using System;

namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Field)]
public class ManagedAttribute : DependencyAttributeBase
{
	public bool CanInitialize { get; }

	public bool CanDispose { get; }

	public ManagedAttribute()
	{
	}

	protected ManagedAttribute(bool canInitialize, bool canDispose)
	{
	}
}
