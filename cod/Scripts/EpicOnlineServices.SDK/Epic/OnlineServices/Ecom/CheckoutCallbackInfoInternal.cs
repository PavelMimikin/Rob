using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct CheckoutCallbackInfoInternal : ICallbackInfoInternal, IGettable<CheckoutCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_TransactionId;

		private IntPtr m_CTCToken;

		private IntPtr m_CTCTokenType;

		private IntPtr m_CatalogRegion;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out CheckoutCallbackInfo other)
		{
			other = default(CheckoutCallbackInfo);
		}
	}
}
