using DevToDev.Core.Internal.Domain.Entities.ABTests;
using Newtonsoft.Json;

namespace DevToDev.Core.Internal.Backends.Json.ABTests
{
	internal class ABTestsUserProperties
	{
		[JsonProperty("country")]
		public string Country { get; set; }

		public ABTestsUserPropertiesEntity ToEntity()
		{
			return null;
		}
	}
}
