using Core.Updater;

namespace Game.Battle.Inputs
{
	public class TouchResetSprintCargoUpdater : IUpdater
	{
		private readonly InputModel _sprintInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public TouchResetSprintCargoUpdater(InputModel sprintInputModel, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
