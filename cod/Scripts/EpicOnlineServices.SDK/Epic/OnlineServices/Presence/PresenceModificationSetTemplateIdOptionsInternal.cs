using System;

namespace Epic.OnlineServices.Presence
{
	internal struct PresenceModificationSetTemplateIdOptionsInternal : ISettable<PresenceModificationSetTemplateIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TemplateId;

		public void Set(ref PresenceModificationSetTemplateIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
