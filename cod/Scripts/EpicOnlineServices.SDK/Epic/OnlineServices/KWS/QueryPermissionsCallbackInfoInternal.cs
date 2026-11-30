using System;

namespace Epic.OnlineServices.KWS
{
	internal struct QueryPermissionsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryPermissionsCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_KWSUserId;

		private IntPtr m_DateOfBirth;

		private int m_IsMinor;

		private IntPtr m_ParentEmail;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out QueryPermissionsCallbackInfo other)
		{
			other = default(QueryPermissionsCallbackInfo);
		}
	}
}
