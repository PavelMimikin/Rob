using Core.Updater;
using Game.Battle.Inputs;
using Game.Global;
using Game.Global.Codex.Models;
using Models.References.Battle;

namespace Game.Battle.UiUpdater.InfoHints
{
	public class ChangeRoleInfoHintUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly InputHoldModel _becomeRobberInputModel;

		private readonly ClientCodexModel _clientCodexModel;

		private PlayerRoleDescription _role;

		private bool _isActive;

		public ChangeRoleInfoHintUpdater(IBattleEntitiesModel battleEntitiesModel, InputHoldModel becomeRobberInputModel, GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}
	}
}
