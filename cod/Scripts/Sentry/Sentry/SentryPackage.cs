using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public sealed class SentryPackage : ISentryJsonSerializable
	{
		[CompilerGenerated]
		private readonly string _003CName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CVersion_003Ek__BackingField;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public string Version
		{
			[CompilerGenerated]
			get
			{
				return _003CVersion_003Ek__BackingField;
			}
		}

		public SentryPackage(string name, string version)
		{
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public static SentryPackage FromJson(JsonElement json)
		{
			return null;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}
	}
}
