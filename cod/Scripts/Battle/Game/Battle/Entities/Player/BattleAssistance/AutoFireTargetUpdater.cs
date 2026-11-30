using Core.Updater;
using Game.Battle.EntityModel.Player;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	public class AutoFireTargetUpdater : IUpdater
	{
		private readonly BattleAssistanceModel _battleAssistanceModel;

		private readonly AutoFireModel _autoFireModel;

		public AutoFireTargetUpdater(BattleModel battleModel, PlayerEntityModel playerModel)
		{
		}

		public void Update()
		{
		}
	}
}
