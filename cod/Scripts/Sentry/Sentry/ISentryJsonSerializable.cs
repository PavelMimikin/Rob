using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry
{
	[NullableContext(1)]
	public interface ISentryJsonSerializable
	{
		void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger);
	}
}
