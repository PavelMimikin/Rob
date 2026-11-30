using Newtonsoft.Json;

namespace DevToDev.Core.Internal.Backends.Json
{
	internal class ABTestsInvolvedExperimentsJson
	{
		[JsonProperty("involvedExperiments")]
		public ABTestsInvolvedExperimentJson[] InvolvedExperiments { get; set; }
	}
}
