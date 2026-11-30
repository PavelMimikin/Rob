using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct CopyAchievementDefinitionV2ByAchievementIdOptions
	{
		public Utf8String AchievementId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
