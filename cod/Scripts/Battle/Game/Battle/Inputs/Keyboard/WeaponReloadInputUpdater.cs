using ClientCore.Time;
using Core.Updater;
using Models.Prediction.BattleInput;
using UnityEngine.InputSystem;

namespace Game.Battle.Inputs.Keyboard
{
	public class WeaponReloadInputUpdater : IUpdater
	{
		private readonly InputAction _action;

		private readonly TimeModel _time;

		private readonly BattleInputModel _battleInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ShotInputLockModel _shotInputLockModel;

		public WeaponReloadInputUpdater(BattleModel battleModel, InputAction action)
		{
		}

		public void Update()
		{
		}
	}
}
