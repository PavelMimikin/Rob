using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol
{
	[NullableContext(2)]
	[Nullable(0)]
	public sealed class OperatingSystem : ISentryJsonSerializable, ICloneable<OperatingSystem>, IUpdatable<OperatingSystem>, IUpdatable
	{
		[Nullable(1)]
		public const string Type = "os";

		public string Name { get; set; }

		public string Version { get; set; }

		public string RawDescription { get; set; }

		public string Build { get; set; }

		public string KernelVersion { get; set; }

		public bool? Rooted { get; set; }

		[NullableContext(1)]
		internal OperatingSystem Clone()
		{
			return null;
		}

		[NullableContext(1)]
		OperatingSystem ICloneable<OperatingSystem>.Clone()
		{
			return null;
		}

		[NullableContext(1)]
		internal void UpdateFrom(OperatingSystem source)
		{
		}

		[NullableContext(1)]
		void IUpdatable.UpdateFrom(object source)
		{
		}

		[NullableContext(1)]
		void IUpdatable<OperatingSystem>.UpdateFrom(OperatingSystem source)
		{
		}

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger _)
		{
		}

		[NullableContext(1)]
		public static OperatingSystem FromJson(JsonElement json)
		{
			return null;
		}
	}
}
