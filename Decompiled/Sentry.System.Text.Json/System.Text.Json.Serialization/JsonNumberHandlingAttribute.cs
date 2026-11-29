namespace System.Text.Json.Serialization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
internal sealed class JsonNumberHandlingAttribute : JsonAttribute
{
	public JsonNumberHandling Handling { get; }

	public JsonNumberHandlingAttribute(JsonNumberHandling handling)
	{
	}
}
