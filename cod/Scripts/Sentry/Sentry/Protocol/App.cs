using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol
{
	[NullableContext(2)]
	[Nullable(0)]
	public sealed class App : ISentryJsonSerializable, ICloneable<App>, IUpdatable<App>, IUpdatable
	{
		[Nullable(1)]
		public const string Type = "app";

		public string Identifier { get; set; }

		public DateTimeOffset? StartTime { get; set; }

		public string Hash { get; set; }

		public string BuildType { get; set; }

		public string Name { get; set; }

		public string Version { get; set; }

		public string Build { get; set; }

		public long? Memory { get; set; }

		public bool? InForeground { get; set; }

		[NullableContext(1)]
		internal App Clone()
		{
			return null;
		}

		[NullableContext(1)]
		App ICloneable<App>.Clone()
		{
			return null;
		}

		[NullableContext(1)]
		internal void UpdateFrom(App source)
		{
		}

		[NullableContext(1)]
		void IUpdatable.UpdateFrom(object source)
		{
		}

		[NullableContext(1)]
		void IUpdatable<App>.UpdateFrom(App source)
		{
		}

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger _)
		{
		}

		[NullableContext(1)]
		public static App FromJson(JsonElement json)
		{
			return null;
		}
	}
}
