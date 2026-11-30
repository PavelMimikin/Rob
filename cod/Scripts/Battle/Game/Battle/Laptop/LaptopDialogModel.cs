using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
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

namespace Game.Battle.Laptop
{
	public class LaptopDialogModel : ScreenModel
	{
		[CompilerGenerated]
		private readonly DirtyCashModel _003CDirtyCashModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TabData<int> _003CFilterIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TabData<int> _003CSubFilterIndex_003Ek__BackingField;

		[TupleElementNames(new string[] { "filter", "subFilter" })]
		private readonly Dictionary<LocationNpcDescription, ValueTuple<int, int>> _cachedTradersTabs;

		[CompilerGenerated]
		private readonly Dictionary<TierDescription, InputModel> _003C_levelTooltipInputModel_003Ek__BackingField;

		private Dictionary<LaptopViewDescriptions.SubFilter, List<TierDescription>> _hasItemsWithSubFiltersCache;

		public CurrentInventoryModel.Trader CurrentInventoryModel { get; private set; }

		public bool NeedLoad { get; set; }

		public DirtyCashModel DirtyCashModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDirtyCashModel_003Ek__BackingField;
			}
		}

		public TabData<int> FilterIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CFilterIndex_003Ek__BackingField;
			}
		}

		public TabData<int> SubFilterIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CSubFilterIndex_003Ek__BackingField;
			}
		}

		public LocalizedString Title { get; private set; }

		public InventoryFilterViewDescription[] SingleFilters { get; private set; }

		public LaptopViewDescriptions.Filter[] DoubleFilters { get; private set; }

		private Dictionary<TierDescription, InputModel> _levelTooltipInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003C_levelTooltipInputModel_003Ek__BackingField;
			}
		}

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
			hasItemsWithSubFilters = default(bool);
			return 0;
		}

		private void CreateSubFilterCache(TierDescription currentTier, TraderInventoryDescription traderInventory, LaptopViewDescriptions.SubFilter subFilter)
		{
		}
	}
}
