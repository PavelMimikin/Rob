using Newtonsoft.Json;

namespace DevToDev.Core.Internal.Backends.Json.Identification
{
	internal class RetryAfterJson
	{
		[JsonProperty("retryAfter")]
		public long RetryAfter { get; set; }
	}
}
