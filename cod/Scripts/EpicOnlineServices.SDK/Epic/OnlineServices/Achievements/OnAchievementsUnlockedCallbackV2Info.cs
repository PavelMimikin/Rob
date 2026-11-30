using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct OnAchievementsUnlockedCallbackV2Info : ICallbackInfo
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

		public Utf8String AchievementId
		{
			[IsReadOnly]
			get;
			set; }

		public DateTimeOffset? UnlockTime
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
