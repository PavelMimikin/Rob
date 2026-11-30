using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct OnAchievementsUnlockedCallbackInfo : ICallbackInfo
	{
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

		public Utf8String[] AchievementIds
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
