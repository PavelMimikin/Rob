using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct UnregisterPlayersCallbackInfoInternal : ICallbackInfoInternal, IGettable<UnregisterPlayersCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_UnregisteredPlayers;

		private uint m_UnregisteredPlayersCount;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out UnregisterPlayersCallbackInfo other)
		{
			other = default(UnregisterPlayersCallbackInfo);
		}
	}
}
