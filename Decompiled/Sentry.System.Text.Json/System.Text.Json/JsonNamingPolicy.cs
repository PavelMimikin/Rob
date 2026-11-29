namespace System.Text.Json;

internal abstract class JsonNamingPolicy
{
	public static JsonNamingPolicy CamelCase { get; }

	public static JsonNamingPolicy SnakeCaseLower { get; }

	public static JsonNamingPolicy SnakeCaseUpper { get; }

	public static JsonNamingPolicy KebabCaseLower { get; }

	public static JsonNamingPolicy KebabCaseUpper { get; }

	public abstract string ConvertName(string name);
}
