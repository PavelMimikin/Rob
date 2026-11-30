using System;

namespace Epic.OnlineServices.ProgressionSnapshot
{
	internal struct SubmitSnapshotCallbackInfoInternal : ICallbackInfoInternal, IGettable<SubmitSnapshotCallbackInfo>
	{
		private Result m_ResultCode;

		private uint m_SnapshotId;

		private IntPtr m_ClientData;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out SubmitSnapshotCallbackInfo other)
		{
			other = default(SubmitSnapshotCallbackInfo);
		}
	}
}
