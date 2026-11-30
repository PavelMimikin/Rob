using Core;
using Core.Updater;
using Game.Battle.Map;
using Game.Battle.UiUpdater.EntityMarkerModel;
using Game.Global.Party;

namespace Game.Battle.UiUpdater
{
	public class EntityMarkerUpdater : IUpdater
	{
		private readonly IEntityMarkerModel _entityMarkerModel;

		private readonly MapMarkersModel _mapMarkersModel;

		private readonly MapMarkerType _mapMarkerType;

		private readonly PartyModel _partyModel;

		private bool _isVisible;

		private IMapMarkerModel _mapMarkerModel;

		private bool _hasParty;

		public EntityMarkerUpdater(IEntityMarkerModel entityMarkerModel, MapMarkersModel mapMarkersModel, IRegisterDisposable registerDisposable, MapMarkerType mapMarkerType, PartyModel partyModel)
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
