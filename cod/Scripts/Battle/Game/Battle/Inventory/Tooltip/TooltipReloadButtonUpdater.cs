using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Equipment;
using Game.Battle.EntityModel.Player;
using Game.Global.UI;
using Game.Global.UI.Tooltip;
using Models.Models.CharacterCargo;

namespace Game.Battle.Inventory.Tooltip
{
	public class TooltipReloadButtonUpdater : UpdaterPoolItem, IUpdater
	{
		private ItemTooltipView _itemTooltipView;

		private UseReloadWeapon _useReloadWeapon;

		private CharacterCargoModel _characterCargoModel;

		private TooltipModel _tooltipModel;

		private ITooltipContext _tooltipContext;

		private bool _isActive;

		public TooltipReloadButtonUpdater Init(TooltipModel tooltipModel, PlayerEntityModel playerEntityModel, ItemTooltipView itemTooltipView)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private bool IsActive(ITooltipContext tooltipContext)
		{
			return false;
		}

		private bool IsInteractable(ITooltipContext tooltipContext)
		{
			return false;
		}

		void IUpdater.Update()
		{
		}
	}
}
