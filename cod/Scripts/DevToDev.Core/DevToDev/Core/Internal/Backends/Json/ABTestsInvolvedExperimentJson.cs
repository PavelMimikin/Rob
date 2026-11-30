using Newtonsoft.Json;

namespace DevToDev.Core.Internal.Backends.Json
{
	internal class ABTestsInvolvedExperimentJson
	{
		[JsonProperty("id")]
		public long Id { get; set; }

		[JsonProperty("group")]
		public string Group { get; set; }
	}
}
