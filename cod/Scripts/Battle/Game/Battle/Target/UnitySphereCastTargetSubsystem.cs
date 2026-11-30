using System.Collections.Generic;
using Game.Battle.Entities.Player.Camera;
using Game.Targets;
using UnityEngine;

namespace Game.Battle.Target
{
	public class UnitySphereCastTargetSubsystem : TargetSubsystem<UnitySpherecastTargetObject>
	{
		private readonly float _maxDistance;

		private readonly float _sphereRadius;

		private readonly float _cameraOffset;

		private readonly float _cameraAimingOffset;

		private readonly float _upOffset;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly int _layerMask;

		private readonly UnityCastTargetSubsystemChecker _checker;

		private readonly BattleCameraModel _cameraModel;

		private readonly UnitySpherecastResultModel _model;

		private readonly BattleScreenView _battleScreenView;

		private readonly Dictionary<Collider, UnitySpherecastTargetObject> _targetObjectsByColliders;

		public UnitySphereCastTargetSubsystem(IBattleEntitiesModel battleEntitiesModel, UnityCastTargetSubsystemChecker checker, TargetModel targetModel, BattleCameraModel cameraModel, UnitySpherecastResultModel model)
			: base((TargetModel[])null)
		{
		}

		protected override bool TryFindTarget(out ITargetObject targetObject, out ITargetProvider targetProvider, out float distance)
		{
			targetObject = null;
			targetProvider = null;
			distance = default(float);
			return false;
		}

		private float GetDot(RaycastHit hit, Vector3 rayDirection)
		{
			return 0f;
		}

		protected override void OnAdd(UnitySpherecastTargetObject targetObject)
		{
		}

		protected override void OnRemove(UnitySpherecastTargetObject targetObject)
		{
		}

		protected override void OnAddProvider(ITargetProvider targetProvider, string debugId)
		{
		}

		protected override void OnRemoveProvider(ITargetProvider targetProvider)
		{
		}
	}
}
