using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct RegisterPlayersCallbackInfoInternal : ICallbackInfoInternal, IGettable<RegisterPlayersCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_RegisteredPlayers;

		private uint m_RegisteredPlayersCount;

		private IntPtr m_SanctionedPlayers;

		private uint m_SanctionedPlayersCount;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out RegisterPlayersCallbackInfo other)
		{
			other = default(RegisterPlayersCallbackInfo);
		}
	}
}
