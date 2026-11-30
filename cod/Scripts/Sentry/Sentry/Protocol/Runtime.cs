using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol
{
	[NullableContext(2)]
	[Nullable(0)]
	public sealed class Runtime : ISentryJsonSerializable, ICloneable<Runtime>, IUpdatable<Runtime>, IUpdatable
	{
		[Nullable(1)]
		public const string Type = "runtime";

		public string Name { get; set; }

		public string Version { get; set; }

		public string RawDescription { get; set; }

		public string Identifier { get; set; }

		public string Build { get; set; }

		[NullableContext(1)]
		internal Runtime Clone()
		{
			return null;
		}

		[NullableContext(1)]
		Runtime ICloneable<Runtime>.Clone()
		{
			return null;
		}

		[NullableContext(1)]
		internal void UpdateFrom(Runtime source)
		{
		}

		[NullableContext(1)]
		void IUpdatable.UpdateFrom(object source)
		{
		}

		[NullableContext(1)]
		void IUpdatable<Runtime>.UpdateFrom(Runtime source)
		{
		}

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger _)
		{
		}

		[NullableContext(1)]
		public static Runtime FromJson(JsonElement json)
		{
			return null;
		}
	}
}
