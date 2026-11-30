using System;

namespace Epic.OnlineServices.UI
{
	internal struct SetDisplayPreferenceOptionsInternal : ISettable<SetDisplayPreferenceOptions>, IDisposable
	{
		private int m_ApiVersion;

		private NotificationLocation m_NotificationLocation;

		public void Set(ref SetDisplayPreferenceOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
