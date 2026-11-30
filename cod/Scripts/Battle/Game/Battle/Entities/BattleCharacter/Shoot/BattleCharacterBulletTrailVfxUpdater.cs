using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Weapon.Models;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.BattleCharacter;
using Models.Models.ShotArgs;
using Models.Models.ShotResultModel;
using Models.References.Weapon;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Shoot
{
	public class BattleCharacterBulletTrailVfxUpdater : IUpdater
	{
		private readonly ShotResultModel _shotResult;

		private readonly SelectedWeaponModel _selectedWeaponModel;

		private readonly BattleCharacterClientModel _clientModel;

		private readonly BulletTrailVfxSpawner _vfxSpawner;

		private readonly ShotArgsModel _shotArgs;

		private long _tickIndex;

		public BattleCharacterBulletTrailVfxUpdater(BattleCharacterModel battleCharacterModel, SelectedWeaponModel selectedWeaponModel, BattleScreenView screenView, BattleCharacterClientModel clientModel)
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

		public void Update()
		{
		}

		private WeaponShotPatternDescription GetPattern(WeaponDescription weapon)
		{
			return null;
		}
	}
}
