using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct UpdateSessionCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateSessionCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_SessionName;

		private IntPtr m_SessionId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out UpdateSessionCallbackInfo other)
		{
			other = default(UpdateSessionCallbackInfo);
		}
	}
}
