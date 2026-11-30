using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[NullableContext(2)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false, Inherited = false)]
	internal sealed class JsonPolymorphicAttribute : JsonAttribute
	{
		public string TypeDiscriminatorPropertyName { get; set; }

		public JsonUnknownDerivedTypeHandling UnknownDerivedTypeHandling { get; set; }

		public bool IgnoreUnrecognizedTypeDiscriminators { get; set; }
	}
}
