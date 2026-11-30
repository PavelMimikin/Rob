using System.Collections.Generic;
using DevToDev.Core.Internal.Domain.Entities.ABTests;
using Newtonsoft.Json;

namespace DevToDev.Core.Internal.Backends.Json.ABTests
{
	internal class ABTestsExperimentParameterJson
	{
		[JsonProperty("values")]
		public IDictionary<string, object> Values;

		[JsonProperty("key")]
		public string Key { get; set; }

		public ABTestsExperimentParameterEntity ToEntity()
		{
			return null;
		}
	}
}
