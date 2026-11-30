using System;

namespace Epic.OnlineServices.Leaderboards
{
	internal struct OnQueryLeaderboardDefinitionsCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryLeaderboardDefinitionsCompleteCallbackInfo>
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

		public void Get(out OnQueryLeaderboardDefinitionsCompleteCallbackInfo other)
		{
			other = default(OnQueryLeaderboardDefinitionsCompleteCallbackInfo);
		}
	}
}
