using Core;
using Core.Updater;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Battle.Ui.HUD.Compass;
using Game.Global.Party;
using Game.Shared.Models;
using Models.Models.PlayerMapMark;
using UnityEngine;

namespace Game.Battle.UiUpdater
{
	public class CustomMarkerViewUpdater : IUpdater
	{
		private const float Epsilon = 0.001f;

		private readonly MapMarkersModel _mapMarkersModel;

		private readonly IMarkersModel _markersModel;

		private readonly CompassMarkersModel _compassMarkersModel;

		private readonly PlayerMapMarkModel _playerMapMarkModel;

		private readonly PartyModel _partyModel;

		private readonly BattleUISoundModel _uiSoundModel;

		private readonly MapMarkerViewDescription _mapMarkerViewCustomMarkerDescription;

		private Vector3 _pos;

		private bool _isVisible;

		private bool _hasParty;

		private IMapMarkerModel _mapMarkerModel;

		private IMarkerModel _markerModel;

		private CompassMarkerModel _compassMarkerModel;

		public CustomMarkerViewUpdater(BattleModel battleModel, PartyModel partyModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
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
