using System;

namespace Epic.OnlineServices.Connect
{
	internal struct QueryExternalAccountMappingsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryExternalAccountMappingsCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out QueryExternalAccountMappingsCallbackInfo other)
		{
			other = default(QueryExternalAccountMappingsCallbackInfo);
		}
	}
}
