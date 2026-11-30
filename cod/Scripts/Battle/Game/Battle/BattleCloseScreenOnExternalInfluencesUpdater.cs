using ClientCore.Time;
using Core.Updater;
using Game.Shared.Models.Screens;

namespace Game.Battle
{
	public class BattleCloseScreenOnExternalInfluencesUpdater : IUpdater
	{
		private readonly ScreenModel _model;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TimeModel _timeModel;

		public BattleCloseScreenOnExternalInfluencesUpdater(ScreenModel model, IBattleEntitiesModel battleEntitiesModel, TimeModel timeModel)
		{
		}

		public void Update()
		{
		}
	}
}
