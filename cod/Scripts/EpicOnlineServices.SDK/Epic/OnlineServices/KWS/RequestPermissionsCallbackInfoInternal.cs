using System;

namespace Epic.OnlineServices.KWS
{
	internal struct RequestPermissionsCallbackInfoInternal : ICallbackInfoInternal, IGettable<RequestPermissionsCallbackInfo>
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

		public void Get(out RequestPermissionsCallbackInfo other)
		{
			other = default(RequestPermissionsCallbackInfo);
		}
	}
}
