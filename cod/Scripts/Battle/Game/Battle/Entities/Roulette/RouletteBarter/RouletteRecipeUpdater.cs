using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Trader.Dialog;
using Game.Battle.EntityModel.Roulette.RouletteInventoryDialog;
using Game.Global;
using Game.Global.Inventory;
using Game.Global.UI;
using Models.Models.InventoryModel;
using Models.References.Inventory;
using Models.References.Roulette;

namespace Game.Battle.Entities.Roulette.RouletteBarter
{
	public class RouletteRecipeUpdater : UpdaterPoolItem, IUpdater
	{
		private RouletteRecipeView _recipeView;

		private RecipeScrollerModel _recipeScrollModel;

		private IInventoryModel _playerInventory;

		private TabData<RouletteInventoryDialogView.RouletteTab> _currentTab;

		private RouletteChipDescription _chipDescription;

		private int _recipeIndex;

		private InventoryItemDescription _cashItem;

		public RouletteRecipeUpdater Init(RecipeScrollerModel recipeScrollModel, IInventoryModel playerInventory, TabData<RouletteInventoryDialogView.RouletteTab> currentTab, RouletteChipDescription chipDescription, int recipeIndex, RouletteRecipeView view, PointerButtonsItemModel itemsForTooltip, InventoryItemViewDescriptions inventoryItemViewDescription)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
