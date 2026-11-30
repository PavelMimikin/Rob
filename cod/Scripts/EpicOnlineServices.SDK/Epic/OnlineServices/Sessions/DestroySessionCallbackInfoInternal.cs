using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct DestroySessionCallbackInfoInternal : ICallbackInfoInternal, IGettable<DestroySessionCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out DestroySessionCallbackInfo other)
		{
			other = default(DestroySessionCallbackInfo);
		}
	}
}
