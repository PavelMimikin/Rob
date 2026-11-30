using System;

namespace Epic.OnlineServices.Connect
{
	internal struct VerifyIdTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<VerifyIdTokenCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_ProductUserId;

		private int m_IsAccountInfoPresent;

		private ExternalAccountType m_AccountIdType;

		private IntPtr m_AccountId;

		private IntPtr m_Platform;

		private IntPtr m_DeviceType;

		private IntPtr m_ClientId;

		private IntPtr m_ProductId;

		private IntPtr m_SandboxId;

		private IntPtr m_DeploymentId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out VerifyIdTokenCallbackInfo other)
		{
			other = default(VerifyIdTokenCallbackInfo);
		}
	}
}
