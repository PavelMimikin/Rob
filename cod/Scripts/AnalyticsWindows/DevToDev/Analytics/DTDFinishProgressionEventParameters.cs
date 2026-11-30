using System.Collections.Generic;
using Newtonsoft.Json;

namespace DevToDev.Analytics
{
	public sealed class DTDFinishProgressionEventParameters
	{
		[JsonProperty("successfulCompletion")]
		public bool SuccessfulCompletion { get; set; }

		[JsonProperty("duration")]
		public int Duration { get; set; }

		[JsonProperty("spent")]
		public IDictionary<string, long> Spent { get; set; }

		[JsonProperty("earned")]
		public IDictionary<string, long> Earned { get; set; }

		internal DTDFinishProgressionEventParameters Clone()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
