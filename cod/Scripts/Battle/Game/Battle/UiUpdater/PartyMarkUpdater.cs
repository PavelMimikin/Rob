using Core;
using Core.Updater;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Battle.Ui.HUD.Compass;
using Game.Global.Party;
using UnityEngine;

namespace Game.Battle.UiUpdater
{
	public class PartyMarkUpdater : IUpdater
	{
		private readonly PartyMemberModel _partyMemberModel;

		private readonly PartyModel _partyModel;

		private readonly MapMarkersModel _mapMarkersModel;

		private readonly IMarkersModel _markersModel;

		private readonly CompassMarkersModel _compassMarkersModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly MapMarkerViewDescription _mapMarkerViewCustomMarkerDescription;

		private IMapMarkerModel _mapMarkerModel;

		private bool _isVisible;

		private Vector3 _pos;

		private readonly float _exp;

		private PartyMarkerModel _markerModel;

		private CompassPartyMarkerModel _compassMarkerModel;

		public PartyMarkUpdater(PartyMemberModel partyMemberModel, BattleModel battleModel, PartyModel partyModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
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
