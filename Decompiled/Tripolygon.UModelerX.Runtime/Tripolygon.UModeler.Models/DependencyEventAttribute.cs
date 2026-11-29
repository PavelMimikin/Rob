using System;

namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = true)]
public sealed class DependencyEventAttribute : DependencyAttributeBase
{
	public string SourceName { get; }

	public string EventName { get; }

	public override object TypeId => null;

	internal Type StaticType { get; }

	public DependencyEventAttribute(string eventName)
	{
	}

	public DependencyEventAttribute(string sourceName, string eventName)
	{
	}

	public DependencyEventAttribute(Type staticType, string eventName)
	{
	}
}
