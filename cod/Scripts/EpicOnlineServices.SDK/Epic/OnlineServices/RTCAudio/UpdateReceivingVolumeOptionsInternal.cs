using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct UpdateReceivingVolumeOptionsInternal : ISettable<UpdateReceivingVolumeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private float m_Volume;

		public void Set(ref UpdateReceivingVolumeOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
