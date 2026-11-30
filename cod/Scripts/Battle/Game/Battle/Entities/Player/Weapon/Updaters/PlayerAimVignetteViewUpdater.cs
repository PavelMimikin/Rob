using Core.Updater;
using Models.Models.AimState;
using Models.Models.Aiming;
using Models.Models.BattleCharacter;
using Models.Models.PrimitiveModel;
using Models.Models.WeaponModel;
using Models.References;
using UnityEngine.Rendering.Universal;

namespace Game.Battle.Entities.Player.Weapon.Updaters
{
	public class PlayerAimVignetteViewUpdater : IUpdater
	{
		private const float _aimingVignetteIntensityValue = 0.4f;

		private const float _aimingVignetteSmoothnessValue = 0.5f;

		private const float _aimingVignetteStep = 1.15f;

		private readonly AimStateModel _aimStateModel;

		private readonly AimingModel _aiming;

		private readonly IPrimitiveModel<AimModeDescription> _aimModeModel;

		private readonly IWeaponModel _weapon;

		private readonly Vignette _vignette;

		private readonly float _vignetteBaseIntensityValue;

		private readonly float _vignetteBaseSmoothnessValue;

		public PlayerAimVignetteViewUpdater(BattleCharacterModel playerServerModel, Vignette vignette)
		{
		}

		public void Update()
		{
		}
	}
}
