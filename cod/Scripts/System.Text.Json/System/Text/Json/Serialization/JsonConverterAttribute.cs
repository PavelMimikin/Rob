using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface, AllowMultiple = false)]
	public class JsonConverterAttribute : JsonAttribute
	{
		[CompilerGenerated]
		private readonly Type _003CConverterType_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(2)]
		[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)]
		public Type ConverterType
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CConverterType_003Ek__BackingField;
			}
		}

		public JsonConverterAttribute([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] Type converterType)
		{
		}

		public virtual JsonConverter CreateConverter(Type typeToConvert)
		{
			return null;
		}
	}
}
