using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.Set;
using Models.References.Achievement;

namespace Models.Data.Achievement
{
	public class AchievementsData : CompositeData
	{
		[CompilerGenerated]
		private readonly SetData<AchievementDescription> _003CAchievementsCompleted_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<AchievementDescription, IPrimitiveData<int>> _003CAchievementsInProgress_003Ek__BackingField;

		public SetData<AchievementDescription> AchievementsCompleted
		{
			[CompilerGenerated]
			get
			{
				return _003CAchievementsCompleted_003Ek__BackingField;
			}
		}

		public DictionaryData<AchievementDescription, IPrimitiveData<int>> AchievementsInProgress
		{
			[CompilerGenerated]
			get
			{
				return _003CAchievementsInProgress_003Ek__BackingField;
			}
		}

		public void Clear()
		{
		}
	}
}
