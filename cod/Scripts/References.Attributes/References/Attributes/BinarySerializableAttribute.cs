using System;

namespace References.Attributes
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface)]
	public sealed class BinarySerializableAttribute : Attribute
	{
	}
}
