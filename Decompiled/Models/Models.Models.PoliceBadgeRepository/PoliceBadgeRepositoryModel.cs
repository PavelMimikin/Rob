using Models.Data;
using Models.Models.InventoryModel;

namespace Models.Models.PoliceBadgeRepository;

public class PoliceBadgeRepositoryModel
{
	public IInventoryModel InventoryModel { get; }

	public PoliceBadgeRepositoryModel(PoliceBadgeRepositoryData data)
	{
	}
}
