using System;

namespace Epic.OnlineServices.Ecom;

internal struct QueryOffersCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryOffersCallbackInfo>
{
	private Result m_ResultCode;

	private IntPtr m_ClientData;

	private IntPtr m_LocalUserId;

	public IntPtr ClientDataPointer => (IntPtr)0;

	public void Get(out QueryOffersCallbackInfo other)
	{
		other = default;
	}
}
