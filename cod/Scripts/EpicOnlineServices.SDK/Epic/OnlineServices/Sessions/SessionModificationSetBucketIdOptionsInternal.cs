using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct SessionModificationSetBucketIdOptionsInternal : ISettable<SessionModificationSetBucketIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_BucketId;

		public void Set(ref SessionModificationSetBucketIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
