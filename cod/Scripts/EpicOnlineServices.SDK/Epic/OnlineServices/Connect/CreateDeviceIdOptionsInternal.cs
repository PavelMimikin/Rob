using System;

namespace Epic.OnlineServices.Connect
{
	internal struct CreateDeviceIdOptionsInternal : ISettable<CreateDeviceIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_DeviceModel;

		public void Set(ref CreateDeviceIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
