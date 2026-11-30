using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct CopyAchievementDefinitionByIndexOptions
	{
		public uint AchievementIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
