using System;

namespace Epic.OnlineServices.UI
{
	internal struct ShowNativeProfileCallbackInfoInternal : ICallbackInfoInternal, IGettable<ShowNativeProfileCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_TargetUserId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out ShowNativeProfileCallbackInfo other)
		{
			other = default(ShowNativeProfileCallbackInfo);
		}
	}
}
