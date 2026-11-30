using System.Text.Json.Serialization;

namespace Game.Start
{
	public class PlatformConfigDto
	{
		[JsonRequired]
		[JsonPropertyName("min_build_number")]
		public int MinBuildNumber { get; set; }
	}
}
