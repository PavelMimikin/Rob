namespace System.Text.Json;

public abstract class JsonNamingPolicy
{
	private static readonly JsonNamingPolicy SnakeCaseLower;

	private static readonly JsonNamingPolicy SnakeCaseUpper;

	private static readonly JsonNamingPolicy KebabCaseLower;

	private static readonly JsonNamingPolicy KebabCaseUpper;

	public static JsonNamingPolicy CamelCase { get; }

	public abstract string ConvertName(string name);
}
