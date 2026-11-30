using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface, AllowMultiple = false)]
	internal class JsonConverterAttribute : JsonAttribute
	{
		[Nullable(2)]
		[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)]
		public Type ConverterType
		{
			[NullableContext(2)]
			get;
			private set; }

		public JsonConverterAttribute([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] Type converterType)
		{
		}

		protected JsonConverterAttribute()
		{
		}

		public virtual JsonConverter CreateConverter(Type typeToConvert)
		{
			return null;
		}
	}
}
