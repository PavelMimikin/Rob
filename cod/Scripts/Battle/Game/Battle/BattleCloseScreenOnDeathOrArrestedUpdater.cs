using Core.Updater;
using Game.Shared.Models.Screens;

namespace Game.Battle
{
	public class BattleCloseScreenOnDeathOrArrestedUpdater : IUpdater
	{
		private readonly ScreenModel _screenModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private bool _isDead;

		public BattleCloseScreenOnDeathOrArrestedUpdater(ScreenModel screenModel, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
