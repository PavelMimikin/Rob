using System;

namespace Epic.OnlineServices.RTC
{
	internal struct SetRoomSettingOptionsInternal : ISettable<SetRoomSettingOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_SettingName;

		private IntPtr m_SettingValue;

		public void Set(ref SetRoomSettingOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
