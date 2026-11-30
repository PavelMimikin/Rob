using System.Collections.Generic;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Player.ProlongedActions;
using Models.Models.BattleCharacter;

namespace Game.Battle.EntityModel.Player
{
	public class ProlongedActionProcessUpdater : IUpdater
	{
		private readonly ProlongedActionProcessModel _prolongedActionProcessModel;

		private readonly List<IProlongedAction> _actions;

		public ProlongedActionProcessUpdater(BattleModel battleModel, BattleCharacterModel model, IBattleEntitiesModel battleEntitiesModel, INow now, BattleScreenContent content)
		{
		}

		public void Update()
		{
		}
	}
}
