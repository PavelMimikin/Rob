using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct EndSessionCallbackInfoInternal : ICallbackInfoInternal, IGettable<EndSessionCallbackInfo>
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

		public void Get(out EndSessionCallbackInfo other)
		{
			other = default(EndSessionCallbackInfo);
		}
	}
}
