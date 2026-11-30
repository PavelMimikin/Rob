using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	internal struct WriteFileCallbackInfoInternal : ICallbackInfoInternal, IGettable<WriteFileCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_Filename;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out WriteFileCallbackInfo other)
		{
			other = default(WriteFileCallbackInfo);
		}
	}
}
