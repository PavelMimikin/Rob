using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Markers;
using Game.Global.Party;

namespace Game.Battle.UiUpdater
{
	public class PartyPingMarkerUpdater : IUpdater
	{
		private readonly PartyMemberModel _slot;

		private readonly IMarkersModel _markersModel;

		private readonly INow _now;

		private readonly MarkerViewDescriptions _markerViewDescriptions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private long _oldTs;

		private bool _isVisible;

		private IMarkerModel _markerModel;

		public PartyPingMarkerUpdater(PartyMemberModel slot, IMarkersModel markersModel, MarkerViewDescriptions markerViewDescriptions, IBattleEntitiesModel battleEntitiesModel, INow now, IRegisterDisposable registerDisposable)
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
