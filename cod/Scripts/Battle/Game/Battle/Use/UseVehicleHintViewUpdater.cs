using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.Player;
using Game.Battle.Target;
using Game.Battle.TargetHint;
using Inputs;
using UnityEngine;

namespace Game.Battle.Use
{
	public class UseVehicleHintViewUpdater : IUpdater
	{
		private const float _minSqrMagnitude = 0.002f;

		private const float _maxSqrMagnitude = 0.2f;

		private readonly TargetHintViewDescription _platformHintViewDescription;

		private readonly PreferredTargetModel _preferredTargetModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly RectTransform _rectCanvas;

		private readonly RectTransform _parent;

		private readonly TargetHintViewDescriptions _targetHintViewDescriptions;

		private readonly Camera _camera;

		private readonly INow _now;

		private readonly IDisposableContent<TargetHintMarkerView> _viewContent;

		private bool _isActive;

		public UseVehicleHintViewUpdater(DeviceModel deviceModel, PreferredTargetModel preferredTargetModel, BattleScreenContent battleScreenContent, IBattleEntitiesModel battleEntitiesModel, RectTransform rectCanvas, RectTransform parent, Camera camera, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateView(TargetHintMarkerView view, Vector3 parentNormalizedPosition)
		{
		}

		private bool HasIntentionToLeaveVehicle(PlayerEntityModel player)
		{
			return false;
		}

		private float GetAlpha(Vector3 viewportPosition)
		{
			return 0f;
		}
	}
}
