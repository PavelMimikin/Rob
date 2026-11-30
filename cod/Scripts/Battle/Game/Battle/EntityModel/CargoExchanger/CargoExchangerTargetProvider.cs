using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.Player;
using Game.Battle.Target;
using Game.Global;
using Game.Targets;
using Models.Models.Settlement;

namespace Game.Battle.EntityModel.CargoExchanger
{
	public class CargoExchangerTargetProvider : TargetProvider
	{
		private readonly CargoExchangerEntityModel _exchangerEntityModel;

		private readonly UnityRaycastTargetOptions _raycastTargetOptions;

		private readonly CargoExchangerTargetActions _actions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly NotificationKeys _notificationKeys;

		private readonly GlobalModel _globalModel;

		private readonly SettlementModel _settlementModel;

		private ITargetAction _targetAction;

		public CargoExchangerTargetProvider(BattleModel battleModel, BattleScreenContent screenContent, CargoExchangerEntityModel exchangerEntityModel, CargoExchangerTargetActions actions, GlobalModel globalModel)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}

		private TargetAction GetTakeTargetAction(PlayerEntityModel player)
		{
			return null;
		}

		private bool CanTakeMoney(PlayerEntityModel player)
		{
			return false;
		}

		private bool CanPutCargo()
		{
			return false;
		}

		private bool CanArrest()
		{
			return false;
		}

		private bool HasCargoInCar()
		{
			return false;
		}

		private bool HasMoneyInCar()
		{
			return false;
		}
	}
}
