using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Analytics.Performance
{
	public class WwisePerformanceRequest : AnalyticsRequest
	{
		[JsonPropertyName("location")]
		public string Location { get; set; }

		[JsonPropertyName("total_cpu_avg")]
		public float TotalCpuAvg { get; set; }

		[JsonPropertyName("total_cpu_max")]
		public float TotalCpuMax { get; set; }

		[JsonPropertyName("plugin_cpu_avg")]
		public float PluginCpuAvg { get; set; }

		[JsonPropertyName("plugin_cpu_max")]
		public float PluginCpuMax { get; set; }

		[JsonPropertyName("physical_voices_avg")]
		public float PhysicalVoicesAvg { get; set; }

		[JsonPropertyName("physical_voices_max")]
		public uint PhysicalVoicesMax { get; set; }

		[JsonPropertyName("virtual_voices_avg")]
		public float VirtualVoicesAvg { get; set; }

		[JsonPropertyName("virtual_voices_max")]
		public uint VirtualVoicesMax { get; set; }

		[JsonPropertyName("total_voices_avg")]
		public float TotalVoicesAvg { get; set; }

		[JsonPropertyName("total_voices_max")]
		public uint TotalVoicesMax { get; set; }

		[JsonPropertyName("active_events_avg")]
		public float ActiveEventsAvg { get; set; }

		[JsonPropertyName("active_events_max")]
		public uint ActiveEventsMax { get; set; }

		public WwisePerformanceRequest()
			: base(null)
		{
		}

		public override JsonTypeInfo GetJsonTypeInfo()
		{
			return null;
		}
	}
}
