using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics
{
	public abstract class AnalyticsRequest
	{
		[CompilerGenerated]
		private readonly string _003CTag_003Ek__BackingField;

		[JsonPropertyName("tag_name")]
		public string Tag
		{
			[CompilerGenerated]
			get
			{
				return _003CTag_003Ek__BackingField;
			}
		}

		[JsonPropertyName("eventtime")]
		public long EventTime { get; private set; }

		[JsonPropertyName("platform")]
		public string Platform { get; private set; }

		[JsonPropertyName("game_version")]
		public string GameVersion { get; private set; }

		[JsonPropertyName("uid")]
		public string Uid { get; private set; }

		protected AnalyticsRequest(string tag)
		{
		}

		public abstract JsonTypeInfo GetJsonTypeInfo();

		internal void SetCommonFields(long ts, string platform, string version, string uid)
		{
		}
	}
}
