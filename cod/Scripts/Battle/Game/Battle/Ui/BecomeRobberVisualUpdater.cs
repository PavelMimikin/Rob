using Core.Updater;
using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BecomeRobber;
using Game.Battle.Inputs;
using Game.Global.Party;
using Game.Shared.Models;

namespace Game.Battle.Ui
{
	internal class BecomeRobberVisualUpdater : IUpdater
	{
		private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

		private readonly InputHoldModel _becomeRobberInputModel;

		private readonly BecomeRobberPanelView _view;

		private readonly PartyModel _partyModel;

		private readonly PersonalNotificationModel _personalNotification;

		private readonly UnavailableTargetActionsKeys _unavailableTargetActionsKeys;

		private readonly INow _now;

		private bool _isActive;

		public BecomeRobberVisualUpdater(BattleModel battleModel, BecomeRobberPanelView view, PartyModel partyModel, PersonalNotificationModel personalNotification, UnavailableTargetActionsKeys unavailableTargetActionsKeys)
		{
		}

		public void Update()
		{
		}
	}
}
