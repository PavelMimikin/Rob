using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class SentryValues<T> : ISentryJsonSerializable
	{
		[CompilerGenerated]
		private readonly IEnumerable<T> _003CValues_003Ek__BackingField;

		public IEnumerable<T> Values
		{
			[CompilerGenerated]
			get
			{
				return _003CValues_003Ek__BackingField;
			}
		}

		public SentryValues([Nullable(new byte[] { 2, 1 })] IEnumerable<T> values)
		{
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}
	}
}
