using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct GetOutputDevicesCountOptionsInternal : ISettable<GetOutputDevicesCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		public void Set(ref GetOutputDevicesCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
