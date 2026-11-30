using System;

namespace Epic.OnlineServices.KWS
{
	internal struct QueryAgeGateCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryAgeGateCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_CountryCode;

		private uint m_AgeOfConsent;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out QueryAgeGateCallbackInfo other)
		{
			other = default(QueryAgeGateCallbackInfo);
		}
	}
}
