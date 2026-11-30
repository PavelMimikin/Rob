using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.Player.Shoot;
using Game.Battle.Equipment.Weapon;
using Models.Models.BattleCharacter;
using Models.Models.PhysicsBodies;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class ShootingDebugUpdater : IUpdater
	{
		private enum TracerHit
		{
			Miss = 0,
			Obstacle = 1,
			Character = 2
		}

		[IsReadOnly]
		private struct Tracer
		{
			[CompilerGenerated]
			private readonly Vector3 _003CStart_003Ek__BackingField;

			[CompilerGenerated]
			private readonly Vector3 _003CEnd_003Ek__BackingField;

			[CompilerGenerated]
			private readonly TracerHit _003CHit_003Ek__BackingField;

			[CompilerGenerated]
			private readonly float _003CTime_003Ek__BackingField;

			public Vector3 Start
			{
				[CompilerGenerated]
				get
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					return _003CStart_003Ek__BackingField;
				}
			}

			public Vector3 End
			{
				[CompilerGenerated]
				get
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					return _003CEnd_003Ek__BackingField;
				}
			}

			public TracerHit Hit
			{
				[CompilerGenerated]
				get
				{
					return _003CHit_003Ek__BackingField;
				}
			}

			public float Time
			{
				[CompilerGenerated]
				get
				{
					return _003CTime_003Ek__BackingField;
				}
			}

			public Tracer(Vector3 start, Vector3 end, TracerHit hit, float time)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				_003CStart_003Ek__BackingField = default(Vector3);
				_003CEnd_003Ek__BackingField = default(Vector3);
				_003CHit_003Ek__BackingField = TracerHit.Miss;
				_003CTime_003Ek__BackingField = 0f;
			}
		}

		private const int MaxTracers = 512;

		private const float SpreadDrawDistance = 5f;

		private const float MarkerScreenSize = 0.04f;

		private readonly BattleCharacterModel _serverModel;

		private readonly PlayerClientModel _clientModel;

		private readonly PlayerRotationInputModel _playerRotationInput;

		private readonly ShotBlockedModel _shotBlockedModel;

		private readonly ShotBlockedDebugModel _shotBlockedDebugModel;

		private readonly RecoilDebugModel _recoilDebugModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly WeaponViewDescriptions _weaponViewDescriptions;

		private readonly Transform _cameraTransform;

		private readonly INow _now;

		private readonly List<Tracer> _tracers;

		private long _shotTargetTickIndex;

		public ShootingDebugUpdater(BattleCharacterModel serverModel, PlayerClientModel clientModel, BattleModel battleModel, PhysicsBodiesModel physicsBodiesModel, WeaponViewDescriptions weaponViewDescriptions, BattleScreenView battleScreenView, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void AddNewTracers()
		{
		}

		private void RemoveExpiredTracers()
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
