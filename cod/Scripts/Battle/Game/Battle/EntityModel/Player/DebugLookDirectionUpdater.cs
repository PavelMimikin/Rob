using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Crouch;
using Models.Models.Aiming;
using Models.Models.LookDirection;
using Models.Models.PrimitiveModel;
using Models.Models.TransformModel;
using Models.Models.WeaponModel;
using Models.References;
using Models.References.Character;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class DebugLookDirectionUpdater : IUpdater
	{
		private readonly ITransformModel _transformModel;

		private readonly LookDirectionModel _lookDirectionModel;

		private readonly CharacterCrouchModel _crouchModel;

		private readonly IPrimitiveModel<bool> _isLeftShoulderView;

		private readonly AimingModel _aimingModel;

		private readonly IPrimitiveModel<AimModeDescription> _aimModeModel;

		private readonly IWeaponModel _weaponModel;

		private readonly BattleCharacterConfig _config;

		private readonly DebugLookDirectionView _directionView;

		public DebugLookDirectionUpdater(ITransformModel transformModel, LookDirectionModel lookDirectionModel, GameObject parent, CharacterCrouchModel crouchModel, BattleCharacterConfig config, IPrimitiveModel<bool> isLeftShoulderView, AimingModel aimingModel, IPrimitiveModel<AimModeDescription> aimModeModel, IWeaponModel weaponModel)
		{
		}

		public void Update()
		{
		}
	}
}
