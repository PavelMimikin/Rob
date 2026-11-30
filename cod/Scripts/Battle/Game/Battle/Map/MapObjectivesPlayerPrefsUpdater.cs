using Core.Updater;
using Game.Global.PlayerPrefsFile;

namespace Game.Battle.Map
{
	public class MapObjectivesPlayerPrefsUpdater : IUpdater
	{
		private readonly MapObjectivesModel _objectivesModel;

		private readonly PlayerPrefsModel _playerPrefsModel;

		private bool _wasObjectivesPanelVisible;

		public MapObjectivesPlayerPrefsUpdater(MapObjectivesModel objectivesModel, PlayerPrefsModel playerPrefsModel)
		{
		}

		public void Update()
		{
		}
	}
}
