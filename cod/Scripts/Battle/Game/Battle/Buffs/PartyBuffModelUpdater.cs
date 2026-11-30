using Core;
using Core.Updater;
using Game.Global.Party;

namespace Game.Battle.Buffs
{
	public class PartyBuffModelUpdater : IUpdater
	{
		private readonly PartyBuffModel _model;

		private readonly PartyModel _partyModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private bool _hasAuthority;

		public PartyBuffModelUpdater(PartyBuffModel model, PartyModel partyModel, IBattleEntitiesModel battleEntitiesModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
