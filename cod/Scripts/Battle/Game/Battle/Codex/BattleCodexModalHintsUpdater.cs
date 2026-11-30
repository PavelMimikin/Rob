using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Codex.Models;
using Network.Connection;

namespace Game.Battle.Codex
{
	public class BattleCodexModalHintsUpdater : IUpdater
	{
		private readonly ClientCodexModel _clientCodexModel;

		private readonly IUpdater _hintUpdater;

		private readonly IUpdater _closeUpdater;

		public BattleCodexModalHintsUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, IBattleEntitiesModel battleEntitiesModel, IRoomConnection connection, InputActions inputActions)
		{
		}

		public void Update()
		{
		}
	}
}
