namespace Epic.OnlineServices.Presence
{
	public struct PresenceModificationSetTemplateDataOptionsValue
	{
		private int? m_AsInt32;

		private Utf8String m_AsStringId;

		private PresenceModificationTemplateType m_ValueType;

		public int? AsInt32
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Utf8String AsStringId
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public PresenceModificationTemplateType ValueType
		{
			get
			{
				return (PresenceModificationTemplateType)0;
			}
		}

		public static implicit operator PresenceModificationSetTemplateDataOptionsValue(int? value)
		{
			return default(PresenceModificationSetTemplateDataOptionsValue);
		}

		public static implicit operator PresenceModificationSetTemplateDataOptionsValue(Utf8String value)
		{
			return default(PresenceModificationSetTemplateDataOptionsValue);
		}

		public static implicit operator PresenceModificationSetTemplateDataOptionsValue(string value)
		{
			return default(PresenceModificationSetTemplateDataOptionsValue);
		}
	}
}
