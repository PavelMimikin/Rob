using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct UnlockedAchievement
	{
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
	}
}
