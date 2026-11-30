using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.UiUpdater;
using Game.Targets;
using UnityEngine;
using UnityEngine.Pool;

namespace Game.Battle.TargetHint
{
	public class TargetHintObjectsUpdater : IUpdater
	{
		private const float _minSqrMagnitude = 0.002f;

		private const float _maxSqrMagnitude = 0.2f;

		private readonly TargetModel _targetModel;

		private readonly TargetHintObjectsModel _targetHintObjectsModel;

		private readonly BattleCameraModel _cameraModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TargetHintViewDescriptions _targetHintViewDescriptions;

		private readonly Camera _camera;

		private readonly Dictionary<ITargetObject, HintParamsModel> _targetObjectParameters;

		private readonly LinkedList<ITargetObject> _raycastQueue;

		private readonly int _layerMask;

		private readonly List<ITargetObject> _toRemoveTargetObject;

		private readonly List<ITargetObject> _closestHints;

		private readonly ObjectPool<HintParamsModel> _hintParamsPool;

		public TargetHintObjectsUpdater(BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent, Camera camera, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateAlpha(HintParamsModel hintParamsModel)
		{
		}
	}
}
