using Models.Models.InventoryModel;
using Models.Models.InventoryPages;

namespace Game.Battle.Inventory.Pages;

public sealed class ItemInventoryPaginatorModel : InventoryPaginatorModel
{
	private readonly InventoryPagesModel _pagesModel;

	public int[] PagesEntitiesIds { get; }

	public override bool IsEmpty => false;

	public bool TryGetCurrentPage(out IInventoryModel inventoryModel, out int entityId)
	{
		inventoryModel = null;
		entityId = default;
		return false;
	}

	public ItemInventoryPaginatorModel(InventoryPagesModel pagesModel, int[] pagesEntitiesIds)
		: base(0)
	{
	}

	public IInventoryModel GetPageModel(int pageIndex)
	{
		return null;
	}
}
