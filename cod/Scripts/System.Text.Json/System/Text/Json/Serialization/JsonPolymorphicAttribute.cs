using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[System.Runtime.CompilerServices.NullableContext(2)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false, Inherited = false)]
	public sealed class JsonPolymorphicAttribute : JsonAttribute
	{
		[CompilerGenerated]
		private JsonUnknownDerivedTypeHandling _003CUnknownDerivedTypeHandling_003Ek__BackingField;

		[CompilerGenerated]
		private bool _003CIgnoreUnrecognizedTypeDiscriminators_003Ek__BackingField;

		public string TypeDiscriminatorPropertyName { get; set; }

		public JsonUnknownDerivedTypeHandling UnknownDerivedTypeHandling
		{
			[CompilerGenerated]
			get
			{
				return _003CUnknownDerivedTypeHandling_003Ek__BackingField;
			}
		}

		public bool IgnoreUnrecognizedTypeDiscriminators
		{
			[CompilerGenerated]
			get
			{
				return _003CIgnoreUnrecognizedTypeDiscriminators_003Ek__BackingField;
			}
		}
	}
}
