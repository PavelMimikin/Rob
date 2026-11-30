using System;

namespace Epic.OnlineServices.KWS
{
	internal struct CreateUserCallbackInfoInternal : ICallbackInfoInternal, IGettable<CreateUserCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_KWSUserId;

		private int m_IsMinor;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out CreateUserCallbackInfo other)
		{
			other = default(CreateUserCallbackInfo);
		}
	}
}
