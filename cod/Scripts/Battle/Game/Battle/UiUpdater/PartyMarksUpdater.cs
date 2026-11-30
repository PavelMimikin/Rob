using ClientCore.Time;
using Core;
using Core.Updater;
using Game.Battle.Markers;
using Game.Global.Party;

namespace Game.Battle.UiUpdater
{
	public class PartyMarksUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public PartyMarksUpdater(BattleModel battleModel, PartyModel partyModel, IBattleEntitiesModel battleEntitiesModel, TimeModel time, MarkerViewDescriptions markerViewDescriptions, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
