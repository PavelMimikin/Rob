using System;

namespace Epic.OnlineServices.Mods
{
	internal struct EnumerateModsCallbackInfoInternal : ICallbackInfoInternal, IGettable<EnumerateModsCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_LocalUserId;

		private IntPtr m_ClientData;

		private ModEnumerationType m_Type;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out EnumerateModsCallbackInfo other)
		{
			other = default(EnumerateModsCallbackInfo);
		}
	}
}
