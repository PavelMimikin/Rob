using System.Collections.Generic;
using Game.Battle.DirtyCash;
using Game.Battle.Inputs;
using Game.Battle.Inventory;
using Game.Battle.Laptop.ShopBuy;
using Game.Battle.TraderInventory;
using Game.Global;
using Game.Shared.Models.Screens;
using Models.References.Inventory;
using Models.References.Location.LocationTraders;
using Models.References.Realm;
using Models.References.Trader;
using UnityEngine.Localization;

namespace Game.Battle.Laptop;

public class LaptopDialogModel : ScreenModel
{
	private readonly Dictionary<LocationNpcDescription, (int filter, int subFilter)> _cachedTradersTabs;

	private Dictionary<LaptopViewDescriptions.SubFilter, List<TierDescription>> _hasItemsWithSubFiltersCache;

	public CurrentInventoryModel.Trader CurrentInventoryModel { get; private set; }

	public bool NeedLoad { get; set; }

	public DirtyCashModel DirtyCashModel { get; }

	public TabData<int> FilterIndex { get; }

	public TabData<int> SubFilterIndex { get; }

	public LocalizedString Title { get; private set; }

	public InventoryFilterViewDescription[] SingleFilters { get; private set; }

	public LaptopViewDescriptions.Filter[] DoubleFilters { get; private set; }

	private Dictionary<TierDescription, InputModel> _levelTooltipInputModel { get; }

	public InputModel GetLevelTooltipInputModel(TierDescription key)
	{
		return null;
	}

	public void OpenWithDoubleFilter(TraderInventoryModel traderInventoryModel, LocalizedString title, LaptopViewDescriptions.Filter[] filters, LaptopDialogView.DialogType type)
	{
	}

	public void OpenWithSingleFilter(TraderInventoryModel traderInventoryModel, LocalizedString title, InventoryFilterViewDescription[] filters)
	{
	}

	public void CacheTabs()
	{
	}

	public bool IsItemTypeInCurrentFilter(InventoryItemDescription itemDescription)
	{
		return false;
	}

	public int GetGroupIndexByTier(TierDescription currentTier, out bool hasItemsWithSubFilters)
	{
		hasItemsWithSubFilters = default;
		return 0;
	}

	private void CreateSubFilterCache(TierDescription currentTier, TraderInventoryDescription traderInventory, LaptopViewDescriptions.SubFilter subFilter)
	{
	}
}
