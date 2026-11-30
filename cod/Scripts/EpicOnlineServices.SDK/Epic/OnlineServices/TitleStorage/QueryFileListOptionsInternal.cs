using System;

namespace Epic.OnlineServices.TitleStorage
{
	internal struct QueryFileListOptionsInternal : ISettable<QueryFileListOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_ListOfTags;

		private uint m_ListOfTagsCount;

		public void Set(ref QueryFileListOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
