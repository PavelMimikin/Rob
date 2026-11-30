using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct CopyInputDeviceInformationByIndexOptionsInternal : ISettable<CopyInputDeviceInformationByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_DeviceIndex;

		public void Set(ref CopyInputDeviceInformationByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
