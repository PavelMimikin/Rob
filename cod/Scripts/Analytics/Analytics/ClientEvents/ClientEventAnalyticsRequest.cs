using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.ClientEvents
{
	public class ClientEventAnalyticsRequest : AnalyticsRequest
	{
		[CompilerGenerated]
		private readonly string _003CLocation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClientEventTag _003CEventTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CAuthority_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CLabel1_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CLabel2_003Ek__BackingField;

		[JsonPropertyName("location")]
		public string Location
		{
			[CompilerGenerated]
			get
			{
				return _003CLocation_003Ek__BackingField;
			}
		}

		[JsonPropertyName("tag")]
		public ClientEventTag EventTag
		{
			[CompilerGenerated]
			get
			{
				return _003CEventTag_003Ek__BackingField;
			}
		}

		[JsonPropertyName("authority")]
		public long Authority
		{
			[CompilerGenerated]
			get
			{
				return _003CAuthority_003Ek__BackingField;
			}
		}

		[JsonPropertyName("label_1")]
		public string Label1
		{
			[CompilerGenerated]
			get
			{
				return _003CLabel1_003Ek__BackingField;
			}
		}

		[JsonPropertyName("label_2")]
		public string Label2
		{
			[CompilerGenerated]
			get
			{
				return _003CLabel2_003Ek__BackingField;
			}
		}

		public ClientEventAnalyticsRequest(string location, ClientEventTag eventTag, long authority, ClientEventLabel label1 = ClientEventLabel.None, string label2 = null)
			: base(null)
		{
		}

		public ClientEventAnalyticsRequest(string location, ClientEventTag eventTag, long authority, string label1, string label2)
			: base(null)
		{
		}

		public override JsonTypeInfo GetJsonTypeInfo()
		{
			return null;
		}
	}
}
