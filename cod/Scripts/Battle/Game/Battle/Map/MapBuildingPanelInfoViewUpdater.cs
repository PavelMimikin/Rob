using System;
using System.Collections.Generic;
using Content.ContentWrappers;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Battle.Map.MapObjectInfoPanelViews;
using Game.Common;
using Game.Global;
using Game.Global.Clan.Model;
using Game.Global.Inventory;
using Game.Global.Party;
using Game.Global.UI;
using Game.Locations.BuildingDifficulty;
using Models.Models.GatherSettlementCollections;
using Models.Models.PublicId;

namespace Game.Battle.Map
{
	public class MapBuildingPanelInfoViewUpdater : IUpdater
	{
		private const int _wideSize = 2;

		private const int _narrowSize = 1;

		private readonly MapObjectInfoPanelView _view;

		private readonly MapDialogModel _mapDialogModel;

		private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		private readonly PooledLoadedComponentContent<MapObjectInfoRewardItemView> _itemTemplate;

		private readonly PointerButtonsItemModel _openTooltipButtonsModel;

		private readonly PointerButtonsCargoModel _pointerButtonsCargoModel;

		private readonly BattleModel _battleModel;

		private readonly PublicIdModel _publicIdModel;

		private readonly PartyModel _partyModel;

		private readonly ClanModel _clanModel;

		private readonly InventoryScreenContent _inventoryScreenContent;

		private readonly GatherSettlementCollectionsModel _gatherSettlementCollectionsModel;

		private readonly List<IDisposableContent<MapObjectInfoRewardItemView>> _shownItems;

		private readonly List<IDisposable> _disposables;

		private IMapMarkerModel _oldMapInfoDescription;

		private readonly MapMarkerViewDescriptions _mapMarkerViewDescriptions;

		public MapBuildingPanelInfoViewUpdater(MapObjectInfoPanelView view, MapDialogModel mapDialogModel, PooledLoadedComponentContent<MapObjectInfoRewardItemView> itemTemplate, PointerButtonsItemModel openTooltipButtonsModel, PointerButtonsCargoModel pointerButtonsCargoModel, BattleModel battleModel, GlobalModel globalModel, InventoryScreenContent inventoryScreenContent, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void SetupMarkerInfo(IMapMarkerModel infoMapMarkerModel)
		{
		}

		private void SetupBuildingOwnershipInfo(IBuildingMapMarkerModel buildingMapMarkerModel)
		{
		}

		private bool IsOwnerKnown(long ownerPublicId)
		{
			return false;
		}

		private void SetupBuildingCommonInfo(MapBuildingDescription mapViewDescription)
		{
		}

		private void ProcessActivity(LocationActivity activity)
		{
		}

		private void UpdateRewards(MapBuildingDescription mapViewDescription)
		{
		}

		private void ClearCachedBuildingInfo()
		{
		}
	}
}
