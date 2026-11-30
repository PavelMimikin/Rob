using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.Equipment.Weapon;
using Models.Models.Aiming;
using Models.Models.PrimitiveModel;
using Models.Models.WeaponModel;
using Models.References;
using UnityEngine.Rendering.Universal;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerDepthOfFieldUpdater : IUpdater
	{
		private const float _apertureInProcess = 5.5f;

		private const float _apertureNotInProcess = 5.5f;

		private readonly DepthOfField _depthOfField;

		private readonly CharacterAimingModel _characterAimingModel;

		private readonly IWeaponModel _weapon;

		private readonly WeaponViewDescriptions _weaponViewDescriptions;

		private readonly AimingModel _aimingModel;

		private readonly IPrimitiveModel<AimModeDescription> _aimModeModel;

		private bool _isInProcess;

		public PlayerDepthOfFieldUpdater(DepthOfField depthOfField, CharacterAimingModel characterAimingModel, IWeaponModel weapon, WeaponViewDescriptions weaponViewDescriptions, AimingModel aimingModel, IPrimitiveModel<AimModeDescription> aimModeModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateAperture()
		{
		}
	}
}
