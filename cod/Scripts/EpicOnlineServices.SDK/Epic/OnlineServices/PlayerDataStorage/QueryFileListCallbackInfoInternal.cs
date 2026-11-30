using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	internal struct QueryFileListCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryFileListCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private uint m_FileCount;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out QueryFileListCallbackInfo other)
		{
			other = default(QueryFileListCallbackInfo);
		}
	}
}
