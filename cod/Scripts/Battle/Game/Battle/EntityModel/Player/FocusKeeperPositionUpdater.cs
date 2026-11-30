using Cinemachine;
using CinemachineTPSO;
using Core.Updater;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class FocusKeeperPositionUpdater : IUpdater
	{
		private const float _maxDistance = 100f;

		private const float _minimalFocusRange = 4.5f;

		private const float _minFocusRangeSqr = 20.25f;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CinemachineBrain _cinemachineBrain;

		private readonly Transform _cinemachineTransform;

		private readonly int _layerCollision;

		private readonly CinemachineVirtualCamera _armedCamera;

		private readonly CinemachineAimingCameraFollow _aimingCameraFollow;

		private readonly PlayerRotationInputModel _rotationInputModel;

		private readonly MixingCameraBlendModel _mixingCameraBlendModel;

		private float _oldBlendWeight;

		private float _oldBlendWeight2;

		public FocusKeeperPositionUpdater(CinemachineBrain cinemachineBrain, CinemachineVirtualCamera armedCamera, BattleModel battleModel)
		{
		}

		public void Update()
		{
		}

		private float AngleCameraTargetShoulder(float blendWeight, float blendWeight2, float followToTargetMagnitude)
		{
			return 0f;
		}

		private float Cross(Vector2 a, Vector2 b)
		{
			return 0f;
		}

		private static float Pitch(Vector2 origin, float hand, Vector2 target)
		{
			return 0f;
		}

		private static Vector2 VectorYZ(Vector3 vector)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private static Vector2 VectorXZ(Vector3 vector)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}
	}
}
