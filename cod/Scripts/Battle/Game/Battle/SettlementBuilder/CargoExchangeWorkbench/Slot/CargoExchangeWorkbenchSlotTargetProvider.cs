using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.CargoExchangeWorkbenchSlot;

namespace Game.Battle.SettlementBuilder.CargoExchangeWorkbench.Slot
{
	public class CargoExchangeWorkbenchSlotTargetProvider : TargetProvider
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CargoExchangeWorkbenchSlotTargetActions _actions;

		private readonly CargoExchangeWorkbenchSlotModel _slotModel;

		private readonly UnavailableTargetActionsKeys _unavailable;

		public CargoExchangeWorkbenchSlotTargetProvider(BattleModel battleModel, CargoExchangeWorkbenchSlotTargetActions actions, CargoExchangeWorkbenchSlotModel slotModel, UnavailableTargetActionsKeys unavailable)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
