using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class SentryAttributeSerializer
	{
		internal static void WriteStringAttribute(Utf8JsonWriter writer, string propertyName, string value)
		{
		}

		internal static void WriteAttribute(Utf8JsonWriter writer, string propertyName, SentryAttribute attribute, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		internal static void WriteAttribute(Utf8JsonWriter writer, string propertyName, [Nullable(2)] object value, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		private static void WriteAttributeValue(Utf8JsonWriter writer, object value, [Nullable(2)] string type, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		private static void WriteAttributeValue(Utf8JsonWriter writer, object value, [Nullable(2)] IDiagnosticLogger logger)
		{
		}
	}
}
