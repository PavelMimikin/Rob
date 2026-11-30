using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Inventory;
using Game.Global.UI;
using Models.References.Inventory;

namespace Game.Battle.Laptop
{
	public class LaptopFiltersNewNotificationUpdater : IUpdater
	{
		private readonly NewAvailableItemsModel _availableItemsModel;

		private readonly LaptopDialogModel _dialogModel;

		private readonly LaptopDialogView _laptopDialogView;

		[TupleElementNames(new string[] { "filterIndex", "subFilterIndex" })]
		private readonly Dictionary<InventoryItemType, ValueTuple<int, int>> _itemTypeToFilters;

		private readonly Dictionary<int, int> _currentFilterCounts;

		private readonly Dictionary<int, int> _lastFilterCounts;

		private readonly Dictionary<int, int> _currentSubFilterCounts;

		private readonly Dictionary<int, int> _lastSubFilterCounts;

		public LaptopFiltersNewNotificationUpdater(PlayerEntityModel playerEntityModel, LaptopDialogModel dialogModel, LaptopDialogView laptopDialogView, LaptopViewDescriptions viewDescriptions)
		{
		}

		public void Update()
		{
		}

		private void UpdateItemsCount()
		{
		}

		private void UpdateFilterViews(Dictionary<int, int> currentCounts, Dictionary<int, int> lastCounts, ChosenCompositeButtonView[] tabs)
		{
		}

		private static void HideIndicators(ChosenCompositeButtonView[] tabs)
		{
		}

		private void CacheFiltersState(Dictionary<int, int> source, Dictionary<int, int> destination)
		{
		}
	}
}
