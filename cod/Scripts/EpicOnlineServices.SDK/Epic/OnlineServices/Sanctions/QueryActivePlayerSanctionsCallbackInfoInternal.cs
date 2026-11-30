using System;

namespace Epic.OnlineServices.Sanctions
{
	internal struct QueryActivePlayerSanctionsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryActivePlayerSanctionsCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_TargetUserId;

		private IntPtr m_LocalUserId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out QueryActivePlayerSanctionsCallbackInfo other)
		{
			other = default(QueryActivePlayerSanctionsCallbackInfo);
		}
	}
}
