using System.Collections.Generic;
using Game.Battle.Entities.Player.Camera;
using Game.Targets;
using UnityEngine;

namespace Game.Battle.Target
{
	public class UnityRaycastTargetSubsystem : TargetSubsystem<UnityRaycastTargetObject>
	{
		private readonly float _maxDistance;

		private readonly float _upOffset;

		private readonly int _layerMask;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnityCastTargetSubsystemChecker _checker;

		private readonly BattleCameraModel _cameraModel;

		private readonly UnityRaycastResultModel _model;

		private readonly Dictionary<Collider, UnityRaycastTargetObject> _targetObjectsByColliders;

		public UnityRaycastTargetSubsystem(IBattleEntitiesModel battleEntitiesModel, UnityCastTargetSubsystemChecker checker, TargetModel targetModel, BattleCameraModel cameraModel, UnityRaycastResultModel model)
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

		protected override void OnAdd(UnityRaycastTargetObject targetObject)
		{
		}

		protected override void OnRemove(UnityRaycastTargetObject targetObject)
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
