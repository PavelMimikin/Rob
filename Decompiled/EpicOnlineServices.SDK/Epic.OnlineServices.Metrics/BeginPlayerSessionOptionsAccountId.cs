namespace Epic.OnlineServices.Metrics;

public struct BeginPlayerSessionOptionsAccountId
{
	private EpicAccountId m_Epic;

	private Utf8String m_External;

	private MetricsAccountIdType m_AccountIdType;

	public EpicAccountId Epic
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Utf8String External
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public MetricsAccountIdType AccountIdType => MetricsAccountIdType.Epic;

	public static implicit operator BeginPlayerSessionOptionsAccountId(EpicAccountId value)
	{
		return default;
	}

	public static implicit operator BeginPlayerSessionOptionsAccountId(Utf8String value)
	{
		return default;
	}

	public static implicit operator BeginPlayerSessionOptionsAccountId(string value)
	{
		return default;
	}
}
