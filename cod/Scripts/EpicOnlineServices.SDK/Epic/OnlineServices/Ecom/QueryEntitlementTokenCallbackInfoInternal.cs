using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct QueryEntitlementTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryEntitlementTokenCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_EntitlementToken;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out QueryEntitlementTokenCallbackInfo other)
		{
			other = default(QueryEntitlementTokenCallbackInfo);
		}
	}
}
