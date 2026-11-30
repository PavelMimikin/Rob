using Newtonsoft.Json;

namespace DevToDev.Core.Internal.Backends.Json.Identification
{
	internal class UserDataJson
	{
		[JsonProperty("devtodevId")]
		public long DevtodevId { get; set; }

		[JsonProperty("crossPlatformDevtodevId")]
		public long CrossPlatformDevtodevId { get; set; }

		[JsonProperty("devtodevIdTimestamp")]
		public long DevtodevIdTimestamp { get; set; }

		[JsonProperty("pCount")]
		public long? PCount { get; set; }

		[JsonProperty("pSum")]
		public double? PSum { get; set; }

		[JsonProperty("created")]
		public long? Created { get; set; }

		[JsonProperty("newUser")]
		public bool? NewUser { get; set; }

		[JsonProperty("firstVersion")]
		public string FirstVersion { get; set; }

		[JsonProperty("pCapacity")]
		public long? PCapacity { get; set; }

		[JsonProperty("sbsCount")]
		public long? SBSCount { get; set; }

		[JsonProperty("sbsSum")]
		public double? SBSSum { get; set; }

		[JsonProperty("sbsStatus")]
		public SBSStatus? SBSStatus { get; set; }

		[JsonProperty("channel")]
		public long? Channel { get; set; }

		[JsonProperty("campaign")]
		public long? Campaign { get; set; }
	}
}
