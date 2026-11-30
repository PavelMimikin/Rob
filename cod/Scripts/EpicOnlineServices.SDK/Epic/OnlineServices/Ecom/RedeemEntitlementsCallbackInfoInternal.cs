using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct RedeemEntitlementsCallbackInfoInternal : ICallbackInfoInternal, IGettable<RedeemEntitlementsCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private uint m_RedeemedEntitlementIdsCount;

		private uint m_PreviouslyRedeemedEntitlementIdsCount;

		private uint m_InvalidEntitlementIdsCount;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out RedeemEntitlementsCallbackInfo other)
		{
			other = default(RedeemEntitlementsCallbackInfo);
		}
	}
}
