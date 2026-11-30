using System.Collections.Generic;
using DevToDev.Core.Internal.Backends.Json.Identification;
using Newtonsoft.Json;

namespace DevToDev.Core.Internal.Backends.Json.ABTests
{
	internal class RemoteConfigJson
	{
		[JsonProperty("userData")]
		public UserDataJson userData { get; set; }

		[JsonProperty("experiments")]
		public ABTestsExperimentJson[] Experiments { get; set; }

		[JsonProperty("experimentsVersion")]
		public long ExperimentsVersion { get; set; }

		[JsonProperty("remoteVersion")]
		public long RemoteVersion { get; set; }

		[JsonProperty("userProperties")]
		public ABTestsUserProperties UserProperties { get; set; }

		[JsonProperty("remote")]
		public IDictionary<string, object> RemoteParameters { get; set; }

		[JsonProperty("remoteDefault")]
		public IDictionary<string, object> RemoteDefaults { get; set; }
	}
}
