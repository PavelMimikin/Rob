using System;

namespace Epic.OnlineServices.KWS
{
	internal struct UpdateParentEmailOptionsInternal : ISettable<UpdateParentEmailOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_ParentEmail;

		public void Set(ref UpdateParentEmailOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
