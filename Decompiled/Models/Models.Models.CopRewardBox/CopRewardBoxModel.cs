using Models.Data;
using Models.Models.InventoryModel;
using Models.Models.InventoryRevealId;

namespace Models.Models.CopRewardBox;

public class CopRewardBoxModel
{
	public IInventoryModel InventoryModel { get; }

	public InventoryRevealIdModel InventoryRevealIdModel { get; }

	public CopRewardBoxModel(CopRewardBoxInventoryData data)
	{
	}
}
