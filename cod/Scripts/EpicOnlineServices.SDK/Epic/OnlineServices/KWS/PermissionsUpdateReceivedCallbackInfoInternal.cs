using System;

namespace Epic.OnlineServices.KWS
{
	internal struct PermissionsUpdateReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<PermissionsUpdateReceivedCallbackInfo>
	{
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

		public void Get(out PermissionsUpdateReceivedCallbackInfo other)
		{
			other = default(PermissionsUpdateReceivedCallbackInfo);
		}
	}
}
