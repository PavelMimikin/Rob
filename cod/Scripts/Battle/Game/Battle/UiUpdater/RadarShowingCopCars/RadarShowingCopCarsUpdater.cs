using Content.ContentWrappers;
using Content.Disposable;
using Core;
using Core.Updater;
using UnityEngine;
using Utils.MinimapRenderer;

namespace Game.Battle.UiUpdater.RadarShowingCopCars
{
	public class RadarShowingCopCarsUpdater : IUpdater
	{
		private const float ScaleZ = 1f;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CachedLoadedComponentContent<RadarShowingCopCarsView> _viewTemplate;

		private readonly Transform _parent;

		private readonly float _radarShowingCopCarsXyScale;

		private readonly float _priority;

		private readonly MinimapRenderersModel _renderersModel;

		private IDisposableContent<RadarShowingCopCarsView> _disposableContent;

		private Renderer _renderer;

		private bool _isInsideVehicle;

		private bool _hasRadioInCar;

		public RadarShowingCopCarsUpdater(IBattleEntitiesModel battleEntitiesModel, CachedLoadedComponentContent<RadarShowingCopCarsView> viewTemplate, Transform parent, float radarShowingCopCarsXyScale, float priority, MinimapRenderersModel renderersModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Dispose()
		{
		}
	}
}
