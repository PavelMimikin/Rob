using System;

namespace Epic.OnlineServices.Presence
{
	internal struct PresenceModificationSetTemplateDataOptionsInternal : ISettable<PresenceModificationSetTemplateDataOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Key;

		private PresenceModificationSetTemplateDataOptionsValueInternal m_Value;

		private PresenceModificationTemplateType m_ValueType;

		public void Set(ref PresenceModificationSetTemplateDataOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
