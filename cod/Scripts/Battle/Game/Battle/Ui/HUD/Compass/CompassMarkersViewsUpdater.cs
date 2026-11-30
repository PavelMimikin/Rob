using System.Collections.Generic;
using ColorTheme;
using Content.ContentWrappers;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Markers;
using Game.Global.Party;

namespace Game.Battle.Ui.HUD.Compass
{
	public class CompassMarkersViewsUpdater : IUpdater
	{
		private readonly CompassView _compassView;

		private readonly CompassMarkersModel _markersModel;

		private readonly INow _now;

		private readonly Dictionary<CompassMarkerModel, IDisposableContent<CompassMarkerView>> _markers;

		private readonly PooledLoadedComponentContent<CompassMarkerView> _alarmMarkerContent;

		private readonly PooledLoadedComponentContent<CompassMarkerView> _partyMarkerContent;

		private readonly ColorPartyViewDescription _partyColor;

		private readonly PaletteColor _singlePlayerMarkerColor;

		private readonly MarkerFadeByTimerViewDescription _markerFadeByTimerViewDescription;

		public CompassMarkersViewsUpdater(CompassView compassView, CompassMarkersModel markersModel, BattleScreenContent battleScreenContent, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateAdded()
		{
		}

		private void UpdateRemoved()
		{
		}

		private void UpdateMarkersViews()
		{
		}

		private float GetAlpha(CompassMarkerModel model)
		{
			return 0f;
		}
	}
}
