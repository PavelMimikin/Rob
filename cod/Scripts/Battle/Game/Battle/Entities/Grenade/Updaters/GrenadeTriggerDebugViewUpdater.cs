using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Models.References.Grenade;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeTriggerDebugViewUpdater : IUpdater
	{
		private readonly SetMovementModel _setMovement;

		private readonly ClientGrenadeTriggerModel _trigger;

		private readonly bool _enabled;

		private bool _triggerInProcess;

		private float _triggerRadius;

		private readonly float _minRadius;

		private readonly float _maxRadius;

		private readonly float _changeRadiusSpeed;

		private const float _minRadiusPercent = 0.1f;

		private const float _changeRadiusTime = 0.2f;

		public GrenadeTriggerDebugViewUpdater(SetMovementModel setMovement, ClientGrenadeTriggerModel trigger, GrenadeDescription grenadeDescription, bool enabled)
		{
		}

		public void Update()
		{
		}

		private float CalculateMaxRadius(GrenadeDescription grenadeDescription)
		{
			return 0f;
		}
	}
}
