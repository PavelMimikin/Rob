using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct QueryOwnershipTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryOwnershipTokenCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_OwnershipToken;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out QueryOwnershipTokenCallbackInfo other)
		{
			other = default(QueryOwnershipTokenCallbackInfo);
		}
	}
}
