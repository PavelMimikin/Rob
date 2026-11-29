using System;

namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = true)]
public sealed class DependencyPropertyAttribute : DependencyAttributeBase
{
	public string SourceName { get; }

	public string PropertyName { get; }

	public override object TypeId => null;

	internal Type StaticType { get; }

	public DependencyPropertyAttribute(string propertyName)
	{
	}

	public DependencyPropertyAttribute(string sourceName, string propertyName)
	{
	}

	public DependencyPropertyAttribute(Type staticType, string propertyName)
	{
	}
}
