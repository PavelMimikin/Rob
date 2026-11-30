using Core.Updater;
using Game.Battle;
using Game.Battle.Inputs;
using UnityEngine.InputSystem;

namespace Game.Global.Inputs
{
	public class VehiclePerformedInputActionUpdater : IUpdater
	{
		private readonly InputModel _inputModel;

		private readonly InputAction _inputAction;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private bool _wasPressedOutOfVehicle;

		public VehiclePerformedInputActionUpdater(InputModel inputModel, InputAction inputAction, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
