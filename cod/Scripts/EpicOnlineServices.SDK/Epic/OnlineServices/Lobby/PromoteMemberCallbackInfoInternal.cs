using System;

namespace Epic.OnlineServices.Lobby
{
	internal struct PromoteMemberCallbackInfoInternal : ICallbackInfoInternal, IGettable<PromoteMemberCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LobbyId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out PromoteMemberCallbackInfo other)
		{
			other = default(PromoteMemberCallbackInfo);
		}
	}
}
