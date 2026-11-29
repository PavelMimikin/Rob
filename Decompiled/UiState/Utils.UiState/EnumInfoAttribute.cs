using System;

namespace Utils.UiState;

[AttributeUsage(AttributeTargets.Field)]
public class EnumInfoAttribute : Attribute
{
	public Type Enum { get; }

	public EnumInfoAttribute(Type @enum)
	{
	}
}
