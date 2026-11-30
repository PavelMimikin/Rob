using System;

namespace Epic.OnlineServices.Mods
{
	internal struct InstallModCallbackInfoInternal : ICallbackInfoInternal, IGettable<InstallModCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_LocalUserId;

		private IntPtr m_ClientData;

		private IntPtr m_Mod;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out InstallModCallbackInfo other)
		{
			other = default(InstallModCallbackInfo);
		}
	}
}
