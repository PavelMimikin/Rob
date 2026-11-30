using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct AudioBufferInternal : IGettable<AudioBuffer>, ISettable<AudioBuffer>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Frames;

		private uint m_FramesCount;

		private uint m_SampleRate;

		private uint m_Channels;

		public void Get(out AudioBuffer other)
		{
			other = default(AudioBuffer);
		}

		public void Set(ref AudioBuffer other)
		{
		}

		public void Dispose()
		{
		}
	}
}
