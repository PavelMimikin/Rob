using Core.Updater;
using Framework.Core.Now;
using Game.Battle.PopUpPresentationDialog;
using Game.Common;
using Game.Global;
using Game.Global.Party;
using Models.Models.BattleCharacterStateModel;

namespace Game.Battle.Party
{
	public class BattlePartyPanelUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		private readonly PartyModel _partyModel;

		private readonly PartyMemberPanelsView _view;

		private readonly GlobalModel _globalModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PopUpPresentationDialogModel _presentationDialogModel;

		private bool _isVisible;

		public BattlePartyPanelUpdater(GlobalModel globalModel, BattleModel battleModel, PartyMemberPanelsView panelsView, INow now, GlobalScreenContent globalScreenContent, IBattleEntitiesModel battleEntitiesModel, PopUpPresentationDialogModel presentationDialogModel)
		{
		}

		public void Update()
		{
		}

		private bool IsVisible(BattleCharacterState state)
		{
			return false;
		}
	}
}
