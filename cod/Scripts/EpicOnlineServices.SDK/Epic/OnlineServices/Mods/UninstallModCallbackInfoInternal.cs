using System;

namespace Epic.OnlineServices.Mods
{
	internal struct UninstallModCallbackInfoInternal : ICallbackInfoInternal, IGettable<UninstallModCallbackInfo>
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

		public void Get(out UninstallModCallbackInfo other)
		{
			other = default(UninstallModCallbackInfo);
		}
	}
}
