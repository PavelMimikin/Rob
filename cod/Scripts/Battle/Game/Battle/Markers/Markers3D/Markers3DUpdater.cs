using System;
using System.Collections.Generic;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.Markers.Markers3D.Models;
using Game.Battle.Markers.Markers3D.Updaters;
using Game.Battle.Markers.Markers3D.View;
using Models.RegularGrid;

namespace Game.Battle.Markers.Markers3D
{
	public class Markers3DUpdater : IUpdater
	{
		private const int _markers3DGridCellSize = 30;

		private const int _markers3DGridGetRadius = 45;

		private readonly Markers3DModel _markers3DModel;

		private readonly BattleCameraModel _cameraModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly IRegularGrid _regularGrid;

		private readonly Dictionary<Marker3DModel, int> _markers;

		private readonly Dictionary<Marker3DModel, int> _dynamicMarkers;

		private readonly Dictionary<int, Marker3DModel> _indexes;

		private readonly Dictionary<Marker3DModel, Marker3DUpdater> _updaters;

		private readonly Dictionary<Marker3DModel, IDisposable> _contents;

		private readonly Dictionary<Marker3DModel, Marker3DView> _views;

		private readonly List<int> _activeIndexes;

		private readonly HashSet<int> _deactivatedIndexes;

		private bool _hideAllMarkers;

		private int _index;

		public Markers3DUpdater(BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, INow now, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateVisibility()
		{
		}

		private void RemoveMarkers()
		{
		}

		private void AddMarkers()
		{
		}

		private void UpdateMarkers()
		{
		}

		private ValueTuple<Marker3DUpdater, IDisposable, Marker3DView> CreateMarker(Marker3DModel model)
		{
			return default(ValueTuple<Marker3DUpdater, IDisposable, Marker3DView>);
		}
	}
}
