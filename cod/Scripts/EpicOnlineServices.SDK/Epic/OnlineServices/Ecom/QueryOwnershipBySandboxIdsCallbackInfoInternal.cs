using System;

namespace Epic.OnlineServices.Ecom
{
	internal struct QueryOwnershipBySandboxIdsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryOwnershipBySandboxIdsCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_SandboxIdItemOwnerships;

		private uint m_SandboxIdItemOwnershipsCount;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out QueryOwnershipBySandboxIdsCallbackInfo other)
		{
			other = default(QueryOwnershipBySandboxIdsCallbackInfo);
		}
	}
}
