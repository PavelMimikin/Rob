namespace System.Text.Json.Serialization;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class JsonSourceGenerationOptionsAttribute : JsonAttribute
{
	public bool AllowOutOfOrderMetadataProperties { set; }

	public bool AllowTrailingCommas { set; }

	public Type[]? Converters { set; }
}
