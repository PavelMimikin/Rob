using Core.Updater;

namespace Game.Battle.Map
{
	public class PlayerAnimationMarkerUpdater : IUpdater
	{
		private readonly MapSizeModel _mapSizeModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly MapDialogView _view;

		public PlayerAnimationMarkerUpdater(MapDialogView view, MapSizeModel mapSizeModel, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
