using System;

namespace Epic.OnlineServices.Connect
{
	internal struct QueryProductUserIdMappingsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryProductUserIdMappingsCallbackInfo>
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

		public void Get(out QueryProductUserIdMappingsCallbackInfo other)
		{
			other = default(QueryProductUserIdMappingsCallbackInfo);
		}
	}
}
