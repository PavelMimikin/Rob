using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct GetAudioInputDevicesCountOptionsInternal : ISettable<GetAudioInputDevicesCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		public void Set(ref GetAudioInputDevicesCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
