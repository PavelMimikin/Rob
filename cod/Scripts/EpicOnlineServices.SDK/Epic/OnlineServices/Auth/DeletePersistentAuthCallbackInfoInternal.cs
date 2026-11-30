using System;

namespace Epic.OnlineServices.Auth
{
	internal struct DeletePersistentAuthCallbackInfoInternal : ICallbackInfoInternal, IGettable<DeletePersistentAuthCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out DeletePersistentAuthCallbackInfo other)
		{
			other = default(DeletePersistentAuthCallbackInfo);
		}
	}
}
