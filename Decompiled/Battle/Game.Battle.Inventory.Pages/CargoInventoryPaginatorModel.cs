using Models.Models.CargoInventory;
using Models.Models.CargoInventoryPages;

namespace Game.Battle.Inventory.Pages;

public sealed class CargoInventoryPaginatorModel : InventoryPaginatorModel
{
	private readonly CargoInventoryPagesModel _pagesModel;

	public override bool IsEmpty => false;

	public CargoInventoryModel CurrentPageModel => null;

	public CargoInventoryPaginatorModel(CargoInventoryPagesModel pagesModel)
		: base(0)
	{
	}

	public CargoInventoryModel GetPageModel(int pageIndex)
	{
		return null;
	}
}
