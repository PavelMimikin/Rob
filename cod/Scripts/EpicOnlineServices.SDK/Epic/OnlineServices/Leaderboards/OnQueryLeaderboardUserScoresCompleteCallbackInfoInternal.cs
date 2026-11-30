using System;

namespace Epic.OnlineServices.Leaderboards
{
	internal struct OnQueryLeaderboardUserScoresCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryLeaderboardUserScoresCompleteCallbackInfo>
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		public IntPtr ClientDataPointer
		{
			get
			{
				return (IntPtr)0;
			}
		}

		public void Get(out OnQueryLeaderboardUserScoresCompleteCallbackInfo other)
		{
			other = default(OnQueryLeaderboardUserScoresCompleteCallbackInfo);
		}
	}
}
