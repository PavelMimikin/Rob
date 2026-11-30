using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct GetAudioOutputDevicesCountOptionsInternal : ISettable<GetAudioOutputDevicesCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		public void Set(ref GetAudioOutputDevicesCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
