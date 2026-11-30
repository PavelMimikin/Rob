using System;

namespace Epic.OnlineServices.ProgressionSnapshot
{
	internal struct DeleteSnapshotCallbackInfoInternal : ICallbackInfoInternal, IGettable<DeleteSnapshotCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_LocalUserId;

		private IntPtr m_ClientData;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out DeleteSnapshotCallbackInfo other)
		{
			other = default(DeleteSnapshotCallbackInfo);
		}
	}
}
