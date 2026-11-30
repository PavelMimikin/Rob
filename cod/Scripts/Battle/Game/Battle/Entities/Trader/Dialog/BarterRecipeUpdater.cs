using System.Collections.Generic;
using Content;
using Core;
using Core.Updater;
using Game.Battle.Inventory.Slot;
using Game.Common;
using Game.Global.UI;
using Models.Models.InventoryModel;
using Models.References.Barter;
using Models.References.Inventory;
using UI.NumberSuffix;
using UnityEngine;

namespace Game.Battle.Entities.Trader.Dialog
{
	public class BarterRecipeUpdater : IUpdater
	{
		private readonly RecipeScrollerModel _scrollerModel;

		private readonly BarterRecipeDescription _description;

		private readonly BarterRecipeView _recipeView;

		private readonly IInventoryModel _inventory;

		private readonly int _recipeIndex;

		private readonly KeyValuePair<InventoryItemDescription, int>[] _items;

		private readonly NumberSuffixViewDescriptions _numberSuffixViewDescriptions;

		public BarterRecipeUpdater(BarterRecipeDescription description, int recipeIndex, BattleModel battleModel, BarterRecipeView view, GlobalScreenContent globalScreenContent, IInventoryModel inventory, PointerButtonsItemModel itemsForTooltip, IComponentInstantiateContent<Transform> requiredForCollectionTemplate, IComponentInstantiateContent<InventoryItemCumulativeView> cumulativeTemplate, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void SetProgressLabel(int index)
		{
		}
	}
}
