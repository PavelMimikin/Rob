using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct CopyAchievementDefinitionV2ByIndexOptions
	{
		public uint AchievementIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
