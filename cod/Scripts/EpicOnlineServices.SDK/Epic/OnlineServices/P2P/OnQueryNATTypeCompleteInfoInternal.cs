using System;

namespace Epic.OnlineServices.P2P
{
	internal struct OnQueryNATTypeCompleteInfoInternal : ICallbackInfoInternal, IGettable<OnQueryNATTypeCompleteInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private NATType m_NATType;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnQueryNATTypeCompleteInfo other)
		{
			other = default(OnQueryNATTypeCompleteInfo);
		}
	}
}
