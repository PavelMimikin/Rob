using Models.Models.PoliceBadgeRepository;

namespace Game.Battle.EntityModel.PoliceBadgeRepository;

public class PoliceBadgeRepositoryEntityModel : EntityModel
{
	public PoliceBadgeRepositoryModel PoliceBadgeRepositoryModel { get; }

	public PoliceBadgeRepositoryEntityModel(int entityId, PoliceBadgeRepositoryModel model)
		: base(0)
	{
	}
}
