using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Global.Inventory;
using Game.Global.UI;
using Game.Global.UI.Tooltip;
using Models.Models.BattleCharacter;
using Models.References;
using UnityEngine.Localization;

namespace Game.Battle.Inventory.Tooltip
{
	public class TooltipUseConsumableItemButtonUpdater : UpdaterPoolItem, IUpdater
	{
		private BattleModeDescription _battleModeDescription;

		private TooltipModel _tooltipModel;

		private ItemTooltipView _itemTooltipView;

		private BattleCharacterModel _battleCharacterModel;

		private InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		private ITooltipContext _tooltipContext;

		private bool _isActive;

		private bool? _cachedInteractable;

		public TooltipUseConsumableItemButtonUpdater Init(BattleModeDescription battleModeDescription, TooltipModel tooltipModel, PlayerEntityModel playerEntityModel, ItemTooltipView itemTooltipView, InventoryItemViewDescriptions inventoryItemViewDescriptions)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private bool IsActive(ITooltipContext context)
		{
			return false;
		}

		private bool IsInteractable()
		{
			return false;
		}

		private bool TryGetLocalization(ITooltipContext context, out LocalizedString localizedString)
		{
			localizedString = null;
			return false;
		}

		void IUpdater.Update()
		{
		}
	}
}
