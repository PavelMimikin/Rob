using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct OnSetOutputDeviceSettingsCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnSetOutputDeviceSettingsCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_RealDeviceId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnSetOutputDeviceSettingsCallbackInfo other)
		{
			other = default(OnSetOutputDeviceSettingsCallbackInfo);
		}
	}
}
