using Core.Updater;
using Game.Shared.Models.Screens;
using Models.Models.BattleCharacterStateModel;

namespace Game.Battle
{
	public class BattleCloseScreenOnKnockOutStartUpdater : IUpdater
	{
		private readonly ScreenModel _screenModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private BattleCharacterState _state;

		public BattleCloseScreenOnKnockOutStartUpdater(ScreenModel screenModel, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
