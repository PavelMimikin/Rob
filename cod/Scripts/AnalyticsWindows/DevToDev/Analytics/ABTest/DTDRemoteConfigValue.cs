using Newtonsoft.Json;

namespace DevToDev.Analytics.ABTest
{
	public class DTDRemoteConfigValue
	{
		[JsonProperty("value")]
		internal object Value { get; set; }

		[JsonProperty("source")]
		public DTDRemoteConfigSource Source { get; private set; }

		[JsonConstructor]
		internal DTDRemoteConfigValue(object value, DTDRemoteConfigSource source)
		{
		}

		internal DTDRemoteConfigValue()
		{
		}

		public override string ToString()
		{
			return null;
		}

		public string StringValue()
		{
			return null;
		}

		public float FloatValue()
		{
			return 0f;
		}

		public double DoubleValue()
		{
			return 0.0;
		}

		public int IntValue()
		{
			return 0;
		}

		public long LongValue()
		{
			return 0L;
		}

		public bool BoolValue()
		{
			return false;
		}

		public DTDRemoteConfigValue Clone()
		{
			return null;
		}
	}
}
