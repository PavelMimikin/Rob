using System;

namespace Epic.OnlineServices.Auth
{
	internal struct VerifyIdTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<VerifyIdTokenCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_ApplicationId;

		private IntPtr m_ClientId;

		private IntPtr m_ProductId;

		private IntPtr m_SandboxId;

		private IntPtr m_DeploymentId;

		private IntPtr m_DisplayName;

		private int m_IsExternalAccountInfoPresent;

		private ExternalAccountType m_ExternalAccountIdType;

		private IntPtr m_ExternalAccountId;

		private IntPtr m_ExternalAccountDisplayName;

		private IntPtr m_Platform;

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
