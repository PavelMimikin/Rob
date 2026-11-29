using System.Collections.Generic;
using Game.Battle.Inventory.Pages;
using Game.Battle.PlotLoot.Dialog.View;
using Models.Models.CargoInventoryPages;
using Models.Models.InventoryPages;

namespace Game.Battle.PlotLoot.Dialog;

public class PlotLootDialogModel
{
	private readonly Dictionary<PlotLootTab, int> _tabItemCounts;

	public PlotLootTab CurrentTab { get; private set; }

	public ItemInventoryPaginatorModel ItemPaginatorModel { get; }

	public CargoInventoryPaginatorModel CargoPaginatorModel { get; }

	public bool IsTakeAllAvailable => false;

	public PlotLootDialogModel(InventoryPagesModel inventoryPagesModel, CargoInventoryPagesModel cargoInventoryPagesModel, int[] pagesEntitiesIds)
	{
	}

	public void SetTab(PlotLootTab currentTab)
	{
	}

	public void SetCount(PlotLootTab tab, int count)
	{
	}

	public int GetCount(PlotLootTab tab)
	{
		return 0;
	}
}
