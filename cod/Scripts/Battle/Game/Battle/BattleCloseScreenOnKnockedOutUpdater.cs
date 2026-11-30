using Core.Updater;
using Game.Shared.Models.Screens;

namespace Game.Battle
{
	public class BattleCloseScreenOnKnockedOutUpdater : IUpdater
	{
		private readonly ScreenModel _screenModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public BattleCloseScreenOnKnockedOutUpdater(ScreenModel screenModel, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
