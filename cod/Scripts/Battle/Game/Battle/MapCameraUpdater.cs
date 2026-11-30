using Core;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Map;
using Game.Global;
using Game.Locations;
using UnityEngine;

namespace Game.Battle
{
	public class MapCameraUpdater : IUpdater
	{
		private readonly BattleModel _battleModel;

		private readonly GlobalModel _globalModel;

		private readonly MapMeshView _mapMeshView;

		private readonly MapConfigModel _mapConfigModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly MinimapView _minimapView;

		private readonly PlayerRotationInputModel _playerRotationInput;

		private readonly RenderTexture _renderTexture;

		private readonly BattleScreenView _battleScreenView;

		private bool _wasMinimap;

		private float _cameraSize;

		private bool _isCameraEnabled;

		private float _minimapFinalZoom;

		private bool _inVehicle;

		private const float _eps = 0.01f;

		public MapCameraUpdater(BattleModel battleModel, GlobalModel globalModel, MapMeshView mapMeshView, MapConfigModel mapConfigModel, IBattleEntitiesModel battleEntitiesModel, MinimapView minimapView, RenderTexture renderTexture, PlayerRotationInputModel playerRotationInput, BattleScreenView battleScreenView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateEnabled(PlayerEntityModel player)
		{
		}

		private void UpdateMinimapPosition(PlayerEntityModel player)
		{
		}

		private void UpdateMinimapRotation()
		{
		}

		private void UpdateRenderConfig()
		{
		}

		private void UpdateMinimapZoomSize(PlayerEntityModel player)
		{
		}

		private void UpdateMinimapZoom()
		{
		}
	}
}
