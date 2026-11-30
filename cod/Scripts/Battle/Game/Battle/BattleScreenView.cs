using Cinemachine;
using CinemachineTPSO;
using Game.Battle.Cars;
using Game.Battle.Cheats.CarSettings;
using Game.Battle.Cheats.HelicopterSettings;
using Game.Battle.Entities.Player.BattleAssistance.Debug;
using Game.Battle.Entities.Player.Debug;
using Game.Battle.Entities.Player.Debug.ReplicationBytes;
using Game.Battle.EntityModel.Player.Debug;
using Game.Battle.ParticleUtility;
using Game.Battle.PhysicsDebug.View;
using Game.Battle.Utils;
using IK;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Utils.PhysicsHitBoxDebugRenderer;
using Utils.PhysicsSceneDebugRenderer;
using Utils.PlayerSkeletonDebugRenderer;

namespace Game.Battle
{
	public class BattleScreenView : MonoBehaviour
	{
		[SerializeField]
		private PhysicsSceneDebugRendererComponent _physicsSceneDebugRenderer;

		[SerializeField]
		private PlayerSkeletonDebugRendererComponent _playerSkeletonDebugRenderer;

		[SerializeField]
		private PlayerHitBoxDebugRendererComponent _playerHitBoxDebugRenderer;

		[SerializeField]
		private GizmosContainer _gizmosContainer;

		[SerializeField]
		private DebugShotsView _debugShotsView;

		[SerializeField]
		private PhysicsDebugView _physicsDebugView;

		[SerializeField]
		private CarSettingsCheatView _carSettingsCheatView;

		[SerializeField]
		private HelicopterSettingsCheatView _helicopterSettingsCheatView;

		[SerializeField]
		private DebugEntityIdView _debugEntityIdView;

		[SerializeField]
		private DebugReplicationDataBytesView debugReplicationDataBytesView;

		[SerializeField]
		private DebugReplicationPacketsBytesView debugReplicationPacketsBytesView;

		[SerializeField]
		private BattleAssistanceDebugView _battleAssistanceDebugView;

		private CinemachineAimingCameraFollow _armedAimingCameraFollow;

		[field: SerializeField]
		public ParticleSpawner ParticleSpawner { get; private set; }

		[field: SerializeField]
		public ParticleSpawnerLate ParticleSpawnerLate { get; private set; }

		[field: SerializeField]
		public BulletTrailVfxSpawner BulletTrailVfxSpawner { get; private set; }

		[field: SerializeField]
		public Camera Camera { get; private set; }

		[field: SerializeField]
		public UniversalAdditionalCameraData UniversalAdditionalCameraData { get; private set; }

		[field: SerializeField]
		public CinemachineBrain CameraBrain { get; private set; }

		[field: SerializeField]
		public AnimationIKView CameraAnimation { get; private set; }

		[field: SerializeField]
		public Volume Volume { get; private set; }

		[field: SerializeField]
		public GameObject UiEventObject { get; private set; }

		[field: SerializeField]
		public GameObject AmbienceGameObject { get; private set; }

		[field: SerializeField]
		public CinemachineVirtualCamera ArmedCharacterCamera { get; private set; }

		[field: SerializeField]
		public CarCameraView CarCamera { get; private set; }

		[field: SerializeField]
		public CinemachineVirtualCamera HelicopterCamera { get; private set; }

		[field: SerializeField]
		public CinemachineVirtualCamera EmotionCamera { get; private set; }

		[field: SerializeField]
		public CinemachineVirtualCamera SprintCamera { get; private set; }

		[field: SerializeField]
		public CinemachineVirtualCamera HideCamera { get; private set; }

		[field: SerializeField]
		public CinemachineVirtualCamera CloseToGroundCamera { get; private set; }

		[field: SerializeField]
		public CinemachineVirtualCamera KnockoutCamera { get; private set; }

		[field: SerializeField]
		public CinemachineVirtualCamera WaterCamera { get; private set; }

		[field: SerializeField]
		public MixingCamera BattleMixingCamera { get; private set; }

		[field: SerializeField]
		public SkidTrailSpawner SkidTrailSpawner { get; private set; }

		[field: SerializeField]
		public ExhaustSmokeVfxSpawner ExhaustSmokeVfxSpawner { get; private set; }

		public PhysicsSceneDebugRendererComponent PhysicsSceneDebugRenderer
		{
			get
			{
				return null;
			}
		}

		public PlayerSkeletonDebugRendererComponent PlayerSkeletonDebugRenderer
		{
			get
			{
				return null;
			}
		}

		public PlayerHitBoxDebugRendererComponent PlayerHitBoxDebugRenderer
		{
			get
			{
				return null;
			}
		}

		public GizmosContainer GizmosContainer
		{
			get
			{
				return null;
			}
		}

		public DebugShotsView DebugShotsView
		{
			get
			{
				return null;
			}
		}

		public PhysicsDebugView PhysicsDebugView
		{
			get
			{
				return null;
			}
		}

		public CarSettingsCheatView CarSettingsCheatView
		{
			get
			{
				return null;
			}
		}

		public HelicopterSettingsCheatView HelicopterSettingsCheatView
		{
			get
			{
				return null;
			}
		}

		public DebugEntityIdView DebugEntityIdView
		{
			get
			{
				return null;
			}
		}

		public DebugReplicationDataBytesView DebugReplicationDataBytesView
		{
			get
			{
				return null;
			}
		}

		public DebugReplicationPacketsBytesView DebugReplicationPacketsBytesView
		{
			get
			{
				return null;
			}
		}

		public BattleAssistanceDebugView BattleAssistanceDebugView
		{
			get
			{
				return null;
			}
		}

		public CinemachineAimingCameraFollow ArmedAimingCameraFollow
		{
			get
			{
				return null;
			}
		}

		public void SetCameraEnabled(bool isEnabled)
		{
		}
	}
}
