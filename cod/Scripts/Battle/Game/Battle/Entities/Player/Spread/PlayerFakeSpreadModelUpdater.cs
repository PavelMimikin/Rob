using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Shoot;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.Equipment.Weapon;
using Models.Models.PrimitiveModel;
using Models.Models.WeaponModel;
using Models.References.Character;
using Models.References.Weapon;

namespace Game.Battle.Entities.Player.Spread
{
	public class PlayerFakeSpreadModelUpdater : IUpdater
	{
		private readonly PlayerFakeSpreadModel _fakeSpreadModel;

		private readonly WeaponViewDescriptions _weaponViewDescriptions;

		private readonly CharacterFireModel _characterFireModel;

		private readonly IWeaponModel _weaponModel;

		private readonly IPrimitiveModel<CharacterControllerStateDescription> _controllerModel;

		private readonly CharacterRelativeVelocityModel _velocityModel;

		private const float _msToSeconds = 0.001f;

		private const float _spreadDecayGraceTime = 0.05f;

		private const float _shotPulseDuration = 0.04f;

		private const float _shotPulseStrength = 0.15f;

		private WeaponDescription _previousWeapon;

		private float _decayStartTs;

		private float _baseSpread;

		private float _shotPulse;

		private float _shotPulseStartTime;

		private float _velocity;

		private float _targetSpread;

		public PlayerFakeSpreadModelUpdater(PlayerFakeSpreadModel fakeSpreadModel, WeaponViewDescriptions weaponViewDescriptions, CharacterFireModel characterFireModel, IWeaponModel weaponModel, IPrimitiveModel<CharacterControllerStateDescription> controllerModel, CharacterRelativeVelocityModel velocityModel)
		{
		}

		public void Update()
		{
		}

		private void ResolveMove()
		{
		}

		private void ResolveAir()
		{
		}

		private void ResolveSpread()
		{
		}

		private void ResetSpread()
		{
		}
	}
}
