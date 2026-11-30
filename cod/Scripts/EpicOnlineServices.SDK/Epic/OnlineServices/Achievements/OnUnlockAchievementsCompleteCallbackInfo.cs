using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct OnUnlockAchievementsCompleteCallbackInfo : ICallbackInfo
	{
		public Result ResultCode
		{
			[IsReadOnly]
			get;
			set; }

		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId UserId
		{
			[IsReadOnly]
			get;
			set; }

		public uint AchievementsCount
		{
			[IsReadOnly]
			get;
			set; }

		public object GetClientData()
		{
			return null;
		}

		public Result? GetResultCode()
		{
			return null;
		}
	}
}
