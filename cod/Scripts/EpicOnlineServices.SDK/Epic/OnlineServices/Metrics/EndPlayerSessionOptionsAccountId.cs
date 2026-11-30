namespace Epic.OnlineServices.Metrics
{
	public struct EndPlayerSessionOptionsAccountId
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

		public MetricsAccountIdType AccountIdType
		{
			get
			{
				return MetricsAccountIdType.Epic;
			}
		}

		public static implicit operator EndPlayerSessionOptionsAccountId(EpicAccountId value)
		{
			return default(EndPlayerSessionOptionsAccountId);
		}

		public static implicit operator EndPlayerSessionOptionsAccountId(Utf8String value)
		{
			return default(EndPlayerSessionOptionsAccountId);
		}

		public static implicit operator EndPlayerSessionOptionsAccountId(string value)
		{
			return default(EndPlayerSessionOptionsAccountId);
		}
	}
}
