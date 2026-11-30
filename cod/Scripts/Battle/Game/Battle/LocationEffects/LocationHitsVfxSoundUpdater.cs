using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Battle.ContactType;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.ParticleUtility;
using Game.Global.SoundEmit;
using Models.Physics.PhysicsBodies;
using Models.References.Location;
using Models.References.Weapon;
using UnityEngine;

namespace Game.Battle.LocationEffects
{
	public class LocationHitsVfxSoundUpdater : IUpdater
	{
		private readonly LocationHitsModel _hitsModel;

		private readonly ParticleRecyclerModel _particleRecyclerModel;

		private readonly PlayerHitClusterModel _playerHitClusterModel;

		private readonly ParticleSpawner _particleSpawner;

		private readonly SoundEmitter _soundEmitter;

		private readonly SurfaceTypeViewDescriptions _surfaceTypeViewDescriptions;

		private readonly Camera _camera;

		private readonly BattleCameraModel _cameraModel;

		private readonly ParticleRecyclerUpdater _recyclerUpdater;

		private readonly BattleCharacterViewDescription _battleCharacterViewDescription;

		private WeaponDescription _weapon;

		private WeaponDescription _eventWeapon;

		private WeaponDescription _weaponHitGlassSurface;

		private PhysicsBodyId _bodyId;

		public LocationHitsVfxSoundUpdater(LocationHitsModel hitsModel, BattleScreenContent battleScreenContent, SoundEmitter soundEmitter, Camera camera, BattleCameraModel cameraModel, LocationDescription locationDescription)
		{
		}

		public void Update()
		{
		}

		private void Vfx([In][IsReadOnly] ref LocationHit hit)
		{
		}

		private bool ShouldDrawHit([In][IsReadOnly] ref LocationHit hit)
		{
			return false;
		}

		private bool ShouldDrawByHitContext(LocationHit hit)
		{
			return false;
		}

		private bool CheckPointWithinCameraFrustum(Vector3 point)
		{
			return false;
		}

		private void Hit3dSound([In][IsReadOnly] ref LocationHit hit)
		{
		}

		private void Hit2dSound([In][IsReadOnly] ref LocationHit hit, bool isPlayerOwner)
		{
		}
	}
}
