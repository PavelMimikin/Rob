using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.Markers;
using Models.Models.Grenade;
using Models.Models.HitBoxes;
using Models.Models.Raycast;
using Models.References.Grenade;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeMarkersUpdater : UpdaterPoolItem, IUpdater
	{
		private const long _impactCheckFrequencyTs = 500L;

		private GrenadeClientModel _grenadeClientModel;

		private IBattleEntitiesModel _battleEntitiesModel;

		private INow _now;

		private HitBoxesModel _hitBoxesModel;

		private RaycastModel _raycastModel;

		private GrenadeDescription _grenadeDescription;

		private GrenadeViewDescriptions _viewDescriptions;

		private GrenadeViewDescription _viewDescription;

		private MarkersModel _markersHud;

		private GrenadeMarkerModel _grenadeMarkerHud;

		private long _tsToShow;

		private float _visibleSqrDistance;

		private float _farSqrDistance;

		private bool _isVisible;

		private bool _cachedCanImpact;

		private long _nextImpactTs;

		public GrenadeMarkersUpdater Init(GrenadeClientModel grenadeClientModel, GrenadeModel grenadeModel, BattleModel battleModel, HitBoxesModel hitBoxesModel, RaycastModel raycastModel, GrenadeViewDescriptions grenadeViewDescriptions)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private bool GetIsVisible()
		{
			return false;
		}

		private bool CanImpactPlayer()
		{
			return false;
		}

		private void CreateMarker()
		{
		}

		private void RemoveMarker()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
