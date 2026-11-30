using Core.Updater;
using Game.Global.Inventory;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI;
using Models.Models.GatherSettlementCollection;
using Models.Models.GatherSettlementCollections;
using Models.Models.WeaponSkins;
using Models.References.Collection;
using Models.References.Inventory;

namespace Game.Battle.Map
{
	internal class MapCollectionViewUpdater : IUpdater
	{
		private readonly WeaponSkinsModel _weaponSkinsModel;

		private readonly MapCollectionContentView _view;

		private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		private readonly WeaponSkinViewDescriptions _weaponSkinViewDescriptions;

		private readonly PointerButtonsItemModel _openTooltipButtonsModel;

		private readonly GatherSettlementCollectionModel _gatherSettlementCollection;

		private CollectionDescription _collection;

		public MapCollectionViewUpdater(WeaponSkinsModel weaponSkinsModel, MapCollectionContentView view, InventoryItemViewDescriptions inventoryItemViewDescriptions, WeaponSkinViewDescriptions weaponSkinViewDescriptions, GatherSettlementCollectionsModel gatherSettlementCollectionsModel, PointerButtonsItemModel openTooltipButtonsModel, CollectionTableSlotDescription tableSlotDescription)
		{
		}

		public void Update()
		{
		}

		private void SetItem(InventoryItemDescription itemDescription, MapCollectionItemView view, int current, int maxCount)
		{
		}

		private void UnsetItem(MapCollectionItemView itemView)
		{
		}
	}
}
