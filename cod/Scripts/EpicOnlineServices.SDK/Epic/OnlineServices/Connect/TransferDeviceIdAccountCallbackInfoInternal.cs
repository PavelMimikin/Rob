using System;

namespace Epic.OnlineServices.Connect
{
	internal struct TransferDeviceIdAccountCallbackInfoInternal : ICallbackInfoInternal, IGettable<TransferDeviceIdAccountCallbackInfo>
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

		public void Get(out TransferDeviceIdAccountCallbackInfo other)
		{
			other = default(TransferDeviceIdAccountCallbackInfo);
		}
	}
}
