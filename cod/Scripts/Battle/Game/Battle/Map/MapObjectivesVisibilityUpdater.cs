using Core.Updater;
using Utils.UiState;

namespace Game.Battle.Map
{
	public class MapObjectivesVisibilityUpdater : IUpdater
	{
		private readonly EnumStateElement<MapObjectivesPanelView.ObjectivesPanelVisibility> _panelVisibilityState;

		private readonly MapObjectivesModel _objectivesModel;

		public MapObjectivesVisibilityUpdater(EnumStateElement<MapObjectivesPanelView.ObjectivesPanelVisibility> panelVisibilityState, MapObjectivesModel objectivesModel)
		{
		}

		public void Update()
		{
		}
	}
}
