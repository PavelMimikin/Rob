using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Weapon.Models;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.Aiming;
using Models.Models.BattleCharacter;
using Models.Models.PrimitiveModel;
using Models.Models.ShotArgs;
using Models.Models.ShotResultModel;
using Models.References;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Shoot
{
	public class PlayerBulletTrailVfxUpdater : IUpdater
	{
		private readonly ShotResultModel _shotResultModel;

		private readonly CharacterClientModel _characterClientModel;

		private readonly SelectedWeaponModel _selectedWeaponModel;

		private readonly BulletTrailVfxSpawner _bulletTrailVfxSpawner;

		private readonly AimingModel _aimingModel;

		private readonly ShotArgsModel _shotArgs;

		private readonly IPrimitiveModel<AimModeDescription> _aimModeModel;

		private long _targetTickIndex;

		private readonly Transform _intermediateMuzzlePositionView;

		public PlayerBulletTrailVfxUpdater(BattleCharacterModel battleCharacterModel, CharacterClientModel characterClientModel, SelectedWeaponModel selectedWeaponModel, Transform intermediatePosition, BattleScreenView battleScreenView)
		{
		}

		public void Update()
		{
		}

		private Vector3 GetStartPosition()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private Vector3 GetEndPosition(int index)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}
	}
}
