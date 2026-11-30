using Core.Updater;
using Framework.Core.Now;
using Models.Models.AimState;
using Models.Models.Aiming;
using Models.Models.Health;
using Models.Models.WeaponModel;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterAimAnimationModelUpdater : IUpdater
	{
		private readonly CharacterAimingModel _aimingModel;

		private readonly IWeaponModel _weaponModel;

		private readonly AimStateModel _aimTransition;

		private readonly AimingModel _aiming;

		private readonly INow _now;

		private readonly HealthModel _health;

		public CharacterAimAnimationModelUpdater(CharacterAimingModel aimingModel, IWeaponModel weaponModel, AimStateModel aimTransition, AimingModel aiming, INow now, HealthModel health)
		{
		}

		public void Update()
		{
		}
	}
}
