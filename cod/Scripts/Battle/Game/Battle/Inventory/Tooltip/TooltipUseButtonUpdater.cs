using ClientCore.Time;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Equipment;
using Game.Battle.EntityModel.Player;
using Game.Global.UI;
using Game.Global.UI.Tooltip;
using Models.Models.CharacterCargo;

namespace Game.Battle.Inventory.Tooltip
{
	public class TooltipUseButtonUpdater : UpdaterPoolItem, IUpdater
	{
		private TooltipModel _tooltipModel;

		private ItemTooltipView _itemTooltipView;

		private UsePlate _usePlateRule;

		private SingleUseItem _singleUseItemRule;

		private BlockedSlotsModel _blockedSlotsModel;

		private CharacterCargoModel _cargoModel;

		private TimeModel _timeModel;

		private ITooltipContext _tooltipContext;

		private bool _isActive;

		public TooltipUseButtonUpdater Init(TooltipModel tooltipModel, PlayerEntityModel playerEntityModel, TimeModel timeModel, ItemTooltipView itemTooltipView)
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
