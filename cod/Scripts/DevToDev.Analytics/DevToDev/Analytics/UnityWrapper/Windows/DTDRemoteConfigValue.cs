namespace DevToDev.Analytics.UnityWrapper.Windows
{
	public class DTDRemoteConfigValue
	{
		private object value;

		private DTDRemoteConfigSource localSource;

		public string StringValue
		{
			get
			{
				return null;
			}
		}

		public float FloatValue
		{
			get
			{
				return 0f;
			}
		}

		public double DoubleValue
		{
			get
			{
				return 0.0;
			}
		}

		public short Int16Value
		{
			get
			{
				return 0;
			}
		}

		public int Int32Value
		{
			get
			{
				return 0;
			}
		}

		public long Int64Value
		{
			get
			{
				return 0L;
			}
		}

		public bool BoolValue
		{
			get
			{
				return false;
			}
		}

		internal object Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public DTDRemoteConfigSource Source
		{
			get
			{
				return DTDRemoteConfigSource.Undefined;
			}
			set
			{
			}
		}

		internal DTDRemoteConfigValue(object value, DTDRemoteConfigSource source)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
