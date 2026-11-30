using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[NullableContext(2)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	internal sealed class JsonSerializableAttribute : JsonAttribute
	{
		public string TypeInfoPropertyName { get; set; }

		public JsonSourceGenerationMode GenerationMode { get; set; }

		[NullableContext(1)]
		public JsonSerializableAttribute(Type type)
		{
		}
	}
}
