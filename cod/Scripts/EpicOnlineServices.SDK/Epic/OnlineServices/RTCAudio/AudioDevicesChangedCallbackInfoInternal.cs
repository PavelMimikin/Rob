using System;

namespace Epic.OnlineServices.RTCAudio
{
	internal struct AudioDevicesChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioDevicesChangedCallbackInfo>
	{
		private IntPtr m_ClientData;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out AudioDevicesChangedCallbackInfo other)
		{
			other = default(AudioDevicesChangedCallbackInfo);
		}
	}
}
