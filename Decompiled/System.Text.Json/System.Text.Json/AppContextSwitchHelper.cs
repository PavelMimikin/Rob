namespace System.Text.Json;

internal static class AppContextSwitchHelper
{
	public static bool IsSourceGenReflectionFallbackEnabled { get; }

	public static bool RespectNullableAnnotationsDefault { get; }

	public static bool RespectRequiredConstructorParametersDefault { get; }
}
