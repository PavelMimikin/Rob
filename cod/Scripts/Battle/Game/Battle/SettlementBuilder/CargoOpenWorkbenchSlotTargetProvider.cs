using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.CargoOpenWorkbenchSlot;
using Models.Models.SettlementHelperModel;

namespace Game.Battle.SettlementBuilder
{
	public class CargoOpenWorkbenchSlotTargetProvider : TargetProvider
	{
		private readonly int _slotEntityId;

		private readonly BattleModel _battleModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CargoOpenWorkbenchSlotTargetActions _actions;

		private readonly CargoOpenWorkbenchSlotModel _slot;

		private readonly UnavailableTargetActionsKeys _unavailable;

		private readonly INow _serverNow;

		private readonly ISettlementHelperModel _settlementHelperModel;

		private ITargetAction _action;

		public CargoOpenWorkbenchSlotTargetProvider(int slotEntityId, BattleModel battleModel, CargoOpenWorkbenchSlotTargetActions actions, CargoOpenWorkbenchSlotModel slot, UnavailableTargetActionsKeys unavailable)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
