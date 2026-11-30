using Newtonsoft.Json;

namespace DevToDev.Analytics
{
	public class DTDStartProgressionEventParameters
	{
		[JsonProperty("difficulty")]
		public int? Difficulty { get; set; }

		[JsonProperty("source")]
		public string Source { get; set; }

		internal DTDStartProgressionEventParameters Clone()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
