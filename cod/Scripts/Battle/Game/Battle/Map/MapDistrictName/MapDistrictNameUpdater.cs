using System.Collections.Generic;
using Content.ContentWrappers;
using Content.Disposable;
using Core;
using Core.Updater;
using Inputs;
using UnityEngine;

namespace Game.Battle.Map.MapDistrictName
{
	public class MapDistrictNameUpdater : IUpdater
	{
		private readonly MapDistrictNamesModel _mapDistrictNamesModel;

		private readonly PooledLoadedComponentContent<MapDistrictNameView> _template;

		private readonly Transform _viewContainer;

		private readonly MapMarkerViewDescriptions _mapMarkerViewDescriptions;

		private readonly MapConfigModel _mapConfigModel;

		private readonly float _mapScale;

		private readonly float _minimapScale;

		private readonly Dictionary<MapDistrictNameModel, IDisposableContent<MapDistrictNameView>> _viewsDict;

		private bool _isMinimap;

		private float _cameraSize;

		public MapDistrictNameUpdater(BattleModel battleModel, BattleScreenContent battleScreenContent, Transform viewContainer, DeviceModel deviceModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Remove()
		{
		}

		private void CreateNew()
		{
		}

		private void UpdateExisting()
		{
		}
	}
}
