using Models.Models.CopRewardBox;

namespace Game.Battle.EntityModel.CopRewardBox;

public class CopRewardBoxEntityModel : EntityModel
{
	public CopRewardBoxModel CopRewardBoxModel { get; }

	public CopRewardBoxEntityModel(int entityId, CopRewardBoxModel copRewardBoxModel)
		: base(0)
	{
	}
}
