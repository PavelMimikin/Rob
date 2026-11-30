using System;

namespace Epic.OnlineServices.RTC
{
	internal struct SetSettingOptionsInternal : ISettable<SetSettingOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SettingName;

		private IntPtr m_SettingValue;

		public void Set(ref SetSettingOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
