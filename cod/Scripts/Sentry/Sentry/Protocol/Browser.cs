using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol
{
	[NullableContext(1)]
	[Nullable(0)]
	public sealed class Browser : ISentryJsonSerializable, ICloneable<Browser>, IUpdatable<Browser>, IUpdatable
	{
		public const string Type = "browser";

		[Nullable(2)]
		[field: Nullable(2)]
		public string Name
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public string Version
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		internal Browser Clone()
		{
			return null;
		}

		Browser ICloneable<Browser>.Clone()
		{
			return null;
		}

		internal void UpdateFrom(Browser source)
		{
		}

		void IUpdatable.UpdateFrom(object source)
		{
		}

		void IUpdatable<Browser>.UpdateFrom(Browser source)
		{
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger _)
		{
		}

		public static Browser FromJson(JsonElement json)
		{
			return null;
		}
	}
}
