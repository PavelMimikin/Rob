using Core.Updater;
using Game.Shared.Models;
using Models.References.Collection;

namespace Game.Battle.Map
{
	public class MapCollectionInputUpdater : IUpdater
	{
		private readonly MapObjectivesModel _mapObjectivesModel;

		private readonly BattleUISoundModel _uiSoundModel;

		private readonly CollectionTableSlotDescription _slot;

		private readonly IUpdater _updater;

		public MapCollectionInputUpdater(MapObjectivesModel mapObjectivesModel, MapObjectivesPanelView view, BattleUISoundModel uiSoundModel, CollectionTableSlotDescription slot)
		{
		}

		private void OnClickQuestCategoryVisible()
		{
		}

		public void Update()
		{
		}
	}
}
