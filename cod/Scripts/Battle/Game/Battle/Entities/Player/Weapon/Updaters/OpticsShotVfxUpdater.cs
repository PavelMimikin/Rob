using System.Collections.Generic;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Shoot;
using Game.Battle.Equipment.Weapon;
using Game.Global;
using Models.Models.Aiming;
using Models.Models.PrimitiveModel;
using Models.Models.ShotResultModel;
using Models.References;
using UnityEngine;

namespace Game.Battle.Entities.Player.Weapon.Updaters
{
	public class OpticsShotVfxUpdater : IUpdater
	{
		private readonly ShotResultModel _shotResultModel;

		private readonly BulletTrailVfxSpawner _spawner;

		private readonly Transform _muzzle;

		private readonly WeaponViewDescription _weaponViewDescription;

		private readonly ScopesLoadingModel _loadingModel;

		private readonly CharacterFireModel _fireModel;

		private readonly IPrimitiveModel<AimModeDescription> _aimModeModel;

		private readonly Dictionary<AimModeDescription, WeaponAimViewDescription> _weaponAimViewDescriptions;

		private readonly AimingModel _aiming;

		private ParticleSystem _vfx;

		private IDisposableContent<ParticleSystem> _vfxContent;

		private bool _isContentLoaded;

		private long _targetTickIndex;

		public OpticsShotVfxUpdater(BattleScreenView battleScreenView, CharacterFireModel fireModel, IPrimitiveModel<AimModeDescription> aimModeModel, Dictionary<AimModeDescription, WeaponAimViewDescription> weaponAimViewDescriptions, AimingModel aiming, ShotResultModel shotResultModel, Transform muzzle, WeaponViewDescriptions weaponViewDescriptions, WeaponViewDescription weaponViewDescription, ScopesLoadingModel loadingModel, IRegisterDisposable disposable)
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

		private void Dispose()
		{
		}
	}
}
