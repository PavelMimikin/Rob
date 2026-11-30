using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	internal struct DuplicateFileCallbackInfoInternal : ICallbackInfoInternal, IGettable<DuplicateFileCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out DuplicateFileCallbackInfo other)
		{
			other = default(DuplicateFileCallbackInfo);
		}
	}
}
