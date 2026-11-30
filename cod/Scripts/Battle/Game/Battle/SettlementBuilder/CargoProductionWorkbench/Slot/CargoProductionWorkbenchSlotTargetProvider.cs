using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;

namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench.Slot
{
	public class CargoProductionWorkbenchSlotTargetProvider : TargetProvider
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CargoProductionWorkbenchSlotTargetActions _actions;

		private readonly UnavailableTargetActionsKeys _unavailable;

		private ITargetAction _action;

		public CargoProductionWorkbenchSlotTargetProvider(BattleModel battleModel, CargoProductionWorkbenchSlotTargetActions actions, UnavailableTargetActionsKeys unavailable)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
