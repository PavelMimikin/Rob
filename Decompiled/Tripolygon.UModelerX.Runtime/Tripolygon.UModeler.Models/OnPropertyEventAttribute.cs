using System;
using System.Reflection;

namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public abstract class OnPropertyEventAttribute : DependencyAttributeBase
{
	public string PropertyName { get; }

	public OnPropertyEventAttribute(string propertyName)
	{
	}

	internal string GetPreferredMethodNameInternal(PropertyInfo propertyInfo)
	{
		return null;
	}

	protected abstract string GetPreferredMethodName(PropertyInfo propertyInfo);
}
