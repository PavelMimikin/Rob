using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct CopyAchievementDefinitionByAchievementIdOptions
	{
		public Utf8String AchievementId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
