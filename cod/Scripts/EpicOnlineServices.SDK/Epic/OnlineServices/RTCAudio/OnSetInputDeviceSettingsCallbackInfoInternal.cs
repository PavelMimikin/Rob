using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct OnSetInputDeviceSettingsCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnSetInputDeviceSettingsCallbackInfo>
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

		public void Get(out OnSetInputDeviceSettingsCallbackInfo other)
		{
			other = default(OnSetInputDeviceSettingsCallbackInfo);
		}
	}
}
