using System;
using System.Reflection;

namespace Tripolygon.UModeler.Models;

internal class SourceInstance
{
	public object Instance { get; }

	public Type Type { get; }

	protected BindingFlags BindingFlags => BindingFlags.Default;

	public SourceInstance(object instance)
	{
	}

	public SourceInstance(Type staticType)
	{
	}

	public void Invoke(MethodInfo methodInfo, object[] parameters)
	{
	}

	public object GetValue(FieldInfo fieldInfo)
	{
		return null;
	}

	public object GetFieldValue(string fieldName)
	{
		return null;
	}

	public object GetPropertyValue(string propertyName)
	{
		return null;
	}

	public FieldInfo GetFieldInfo(string fieldName)
	{
		return null;
	}

	public EventInfo GetEventInfo(string eventName)
	{
		return null;
	}

	public PropertyInfo GetPropertyInfo(string propertyName)
	{
		return null;
	}

	public (SourceInstance, MemberInfo) GetSourceInstance(string sourceName)
	{
		return default;
	}
}
