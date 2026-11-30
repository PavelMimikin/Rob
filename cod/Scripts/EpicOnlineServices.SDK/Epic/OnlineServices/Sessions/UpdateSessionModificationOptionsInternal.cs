using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct UpdateSessionModificationOptionsInternal : ISettable<UpdateSessionModificationOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		public void Set(ref UpdateSessionModificationOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
