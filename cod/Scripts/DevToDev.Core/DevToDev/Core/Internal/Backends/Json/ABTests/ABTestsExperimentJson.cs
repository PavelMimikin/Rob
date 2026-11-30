using DevToDev.Core.Internal.Domain.Models.ABTests;
using Newtonsoft.Json;

namespace DevToDev.Core.Internal.Backends.Json.ABTests
{
	internal class ABTestsExperimentJson
	{
		[JsonProperty("conditions")]
		[JsonConverter(typeof(ExpirationDateConverter))]
		public ABTestsExperimentConditionJson[] Conditions { get; set; }

		[JsonProperty("parameters")]
		public ABTestsExperimentParameterJson[] Parameters { get; set; }

		[JsonProperty("id")]
		public long Id { get; set; }

		[JsonProperty("creationDate")]
		public long CreationDate { get; set; }

		[JsonProperty("updateDate")]
		public long UpdateDate { get; set; }

		[JsonProperty("completionDate")]
		public long CompletionDate { get; set; }

		[JsonProperty("isTesting")]
		public bool IsTesting { get; set; }

		public ABTestsExperimentEntity ToEntity(long projectId)
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
