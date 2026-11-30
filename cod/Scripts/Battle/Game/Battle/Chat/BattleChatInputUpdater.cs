using Core.Updater;
using Game.Battle.Inputs;
using Game.Global;

namespace Game.Battle.Chat
{
	public class BattleChatInputUpdater : IUpdater
	{
		private readonly InputModel _inputModel;

		private readonly BattleModel _battleModel;

		private readonly GlobalModel _globalModel;

		public BattleChatInputUpdater(BattleModel battleModel, GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}
	}
}
