using Core.Updater;
using Models.Models.GatherSettlementCollections;
using Models.References.Collection;

namespace Game.Battle.Map
{
	public class MapCollectionPanelStateUpdater : IUpdater
	{
		private readonly MapCollectionPanelView _collectionPanelView;

		private readonly MapObjectivesModel _mapObjectivesModel;

		private readonly GatherSettlementCollectionsModel _gatherSettlementCollections;

		private readonly MapCollectionsModel _collectionsModel;

		private readonly CollectionTableSlotDescription _slotDescription;

		private readonly int _slotIndex;

		public MapCollectionPanelStateUpdater(MapCollectionPanelView collectionPanelView, MapDialogModel mapDialogModel, GatherSettlementCollectionsModel gatherSettlementCollections, MapCollectionsModel collectionsModel, CollectionTableSlotDescription slotDescription)
		{
		}

		public void Update()
		{
		}

		private MapCollectionPanelView.CollectionPanelState GetState()
		{
			return MapCollectionPanelView.CollectionPanelState.CompletelyHidden;
		}
	}
}
