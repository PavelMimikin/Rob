using System;

namespace UnityEngine.UIElements;

public class FilterIdFieldAttribute : PropertyAttribute
{
	public Type DescriptionType { get; }

	public FilterIdFieldAttribute(Type descriptionType)
	{
	}
}
