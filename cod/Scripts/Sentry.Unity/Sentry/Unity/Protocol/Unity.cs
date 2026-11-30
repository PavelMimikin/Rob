using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Unity.Protocol
{
	[NullableContext(2)]
	[Nullable(0)]
	public sealed class Unity : ISentryJsonSerializable
	{
		[Nullable(1)]
		public const string Type = "unity";

		public string EditorVersion { get; set; }

		public string InstallMode { get; set; }

		public bool? IsMainThread { get; set; }

		public string CopyTextureSupport { get; set; }

		public string RenderingThreadingMode { get; set; }

		public string TargetFrameRate { get; set; }

		public string ActiveSceneName { get; set; }

		[NullableContext(1)]
		internal Unity Clone()
		{
			return null;
		}

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[NullableContext(1)]
		public static Unity FromJson(JsonElement json)
		{
			return null;
		}

		[NullableContext(1)]
		public string ToJsonString([Nullable(2)] IDiagnosticLogger logger = null)
		{
			return null;
		}
	}
}
