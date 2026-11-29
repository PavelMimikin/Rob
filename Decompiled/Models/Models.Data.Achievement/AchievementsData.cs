using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.Set;
using Models.References.Achievement;

namespace Models.Data.Achievement;

public class AchievementsData : CompositeData
{
	public SetData<AchievementDescription> AchievementsCompleted { get; }

	public DictionaryData<AchievementDescription, IPrimitiveData<int>> AchievementsInProgress { get; }

	public void Clear()
	{
	}
}
