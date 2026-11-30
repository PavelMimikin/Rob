using Core;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Battle.TargetHint;
using Game.Targets;
using Models.Models.Settlement;

namespace Game.Battle.Entities.Car
{
	public class CarUpgradesHolderTargetHintUpdater : IUpdater
	{
		private readonly TargetHintObjectsModel _targetHintModel;

		private readonly InventoryDialogModel _inventoryDialogModel;

		private readonly VehicleOwnersModel _vehicleOwnersModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly SettlementModel _settlementModel;

		private readonly int _entityId;

		private readonly ITargetObject _targetObject;

		private bool _isVisible;

		public CarUpgradesHolderTargetHintUpdater(BattleModel battleModel, int entityId, ITargetObject targetObject, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool IsPlayerVehicle()
		{
			return false;
		}
	}
}
