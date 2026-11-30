using Core.Updater;
using Game.Global;
using Game.Global.Chat;
using Models.References;

namespace Game.Battle.Player
{
	public class BattleChatRestrictionUpdater : IUpdater
	{
		private readonly BattleModeDescription _battleMode;

		private readonly ChatRestrictionModel _chatRestrictionModel;

		private readonly BattleModel _battleModel;

		public BattleChatRestrictionUpdater(GlobalModel globalModel, BattleModel battleModel)
		{
		}

		public void Update()
		{
		}
	}
}
