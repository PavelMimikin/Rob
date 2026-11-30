using Core.Updater;
using Game.Common;
using Game.Global.UI;
using Models.Models.GatherSettlementCollections;
using Models.Models.WeaponSkins;

namespace Game.Battle.Map
{
	public class MapCollectionsViewUpdater : IUpdater
	{
		private readonly GatherSettlementCollectionsModel _gatherSettlementCollection;

		private readonly MapCollectionsModel _mapCollectionsModel;

		private readonly IUpdater[] _panelsUpdater;

		public MapCollectionsViewUpdater(MapObjectivesPanelView view, MapDialogModel mapDialogModel, GatherSettlementCollectionsModel gatherSettlementCollection, WeaponSkinsModel weaponSkinsModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, PointerButtonsItemModel buttons)
		{
		}

		public void Update()
		{
		}

		private int GetFirstLockSlotIndex()
		{
			return 0;
		}
	}
}
