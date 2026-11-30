using Newtonsoft.Json;

namespace DevToDev.Core.Internal.Backends
{
	internal class ErrorJson
	{
		[JsonProperty("title")]
		public string Title { get; set; }

		[JsonProperty("detail")]
		public string Details { get; set; }
	}
}
