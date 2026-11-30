using Core;
using Core.Updater;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Common;
using Game.Global;
using Game.Global.Settings;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.EntityModel.Door
{
	public class UnlockRequirementMarkerUpdater : IUpdater
	{
		private readonly IChangeBufferValue<bool> _keyMarker3DInHudSettings;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly MapMarkersModel _mapMarkersModel;

		private readonly MarkersModel _markersModel;

		private readonly InventoryItemDescription _requirementItem;

		private readonly IMapMarkerModel _mapMarkerModel;

		private readonly IMarkerModel _markerModel;

		private bool _isVisible;

		private bool _needShowMarkers;

		public UnlockRequirementMarkerUpdater(Vector3 position, InventoryItemDescription requirementItem, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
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
