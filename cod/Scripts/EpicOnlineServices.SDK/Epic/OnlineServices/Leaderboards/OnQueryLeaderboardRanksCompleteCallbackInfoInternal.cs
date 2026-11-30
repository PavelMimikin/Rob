using System;

namespace Epic.OnlineServices.Leaderboards
{
	internal struct OnQueryLeaderboardRanksCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryLeaderboardRanksCompleteCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LeaderboardId;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnQueryLeaderboardRanksCompleteCallbackInfo other)
		{
			other = default(OnQueryLeaderboardRanksCompleteCallbackInfo);
		}
	}
}
