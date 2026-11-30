using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct UpdateSessionOptionsInternal : ISettable<UpdateSessionOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionModificationHandle;

		public void Set(ref UpdateSessionOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
