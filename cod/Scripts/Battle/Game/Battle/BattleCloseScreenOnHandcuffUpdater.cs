using Core.Updater;
using Game.Shared.Models.Screens;

namespace Game.Battle
{
	public class BattleCloseScreenOnHandcuffUpdater : IUpdater
	{
		private readonly ScreenModel _screenModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public BattleCloseScreenOnHandcuffUpdater(ScreenModel screenModel, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
