using System;

namespace Epic.OnlineServices.Platform
{
	internal struct InitializeOptionsInternal : ISettable<InitializeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_AllocateMemoryFunction;

		private IntPtr m_ReallocateMemoryFunction;

		private IntPtr m_ReleaseMemoryFunction;

		private IntPtr m_ProductName;

		private IntPtr m_ProductVersion;

		private IntPtr m_Reserved;

		private IntPtr m_SystemInitializeOptions;

		private IntPtr m_OverrideThreadAffinity;

		public void Set(ref InitializeOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
