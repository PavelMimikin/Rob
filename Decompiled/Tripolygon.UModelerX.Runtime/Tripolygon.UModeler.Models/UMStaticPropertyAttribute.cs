using System;

namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
public class UMStaticPropertyAttribute : Attribute
{
	public string TypeName { get; }

	public string[] PropertyNames { get; }

	internal Type StaticType { get; }

	public UMStaticPropertyAttribute(string typeName, params string[] propertyNames)
	{
	}

	public UMStaticPropertyAttribute(Type staticType, params string[] propertyNames)
	{
	}

	internal bool Verify(UMPropertyDescriptor descriptor)
	{
		return false;
	}
}
