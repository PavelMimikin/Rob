namespace DevToDev.Analytics.UnityWrapper.Windows;

public class DTDRemoteConfigValue
{
	private object value;

	private DTDRemoteConfigSource localSource;

	public string StringValue => null;

	public float FloatValue => 0f;

	public double DoubleValue => 0.0;

	public short Int16Value => 0;

	public int Int32Value => 0;

	public long Int64Value => 0L;

	public bool BoolValue => false;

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
