using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities.ABTests
{
	internal class ABTestsExperimentMarkerEntity
	{
		[JsonProperty("id")]
		public long Id { get; set; }

		[JsonProperty("group")]
		public string Group { get; set; }

		public JObject ToJson()
		{
			return null;
		}
	}
}
