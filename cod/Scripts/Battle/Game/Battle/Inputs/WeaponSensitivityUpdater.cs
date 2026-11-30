using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Shared.Models;
using Models.Models.WeaponModel;

namespace Game.Battle.Inputs
{
	public class WeaponSensitivityUpdater : IUpdater
	{
		private readonly CharacterAimingModel _aimingModel;

		private readonly IWeaponModel _weapon;

		private readonly SensitivityModel _sensitivityModel;

		public WeaponSensitivityUpdater(CharacterAimingModel aimingModel, IWeaponModel weapon, SensitivityModel sensitivityModel)
		{
		}

		public void Update()
		{
		}
	}
}
