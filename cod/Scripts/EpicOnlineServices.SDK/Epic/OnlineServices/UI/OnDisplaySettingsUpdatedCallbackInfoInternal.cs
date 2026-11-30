using System;

namespace Epic.OnlineServices.UI
{
	internal struct OnDisplaySettingsUpdatedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnDisplaySettingsUpdatedCallbackInfo>
	{
		private IntPtr m_ClientData;

		private int m_IsVisible;

		private int m_IsExclusiveInput;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnDisplaySettingsUpdatedCallbackInfo other)
		{
			other = default(OnDisplaySettingsUpdatedCallbackInfo);
		}
	}
}
