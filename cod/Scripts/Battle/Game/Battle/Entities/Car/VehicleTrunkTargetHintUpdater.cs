using Core;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Battle.TargetHint;
using Game.Targets;

namespace Game.Battle.Entities.Car
{
	public class VehicleTrunkTargetHintUpdater : IUpdater
	{
		private readonly TargetHintObjectsModel _targetHintModel;

		private readonly InventoryDialogModel _inventoryDialogModel;

		private readonly int _entityId;

		private readonly ITargetObject _targetObject;

		private bool _isVisible;

		public VehicleTrunkTargetHintUpdater(TargetHintObjectsModel targetHintModel, InventoryDialogModel inventoryDialogModel, int entityId, ITargetObject targetObject, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
