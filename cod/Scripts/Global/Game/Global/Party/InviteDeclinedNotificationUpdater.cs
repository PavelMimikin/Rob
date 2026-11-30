using System.Collections.Generic;
using Core.Updater;
using Game.Global.Localization;
using Game.Shared.Models;

namespace Game.Global.Party
{
	public class InviteDeclinedNotificationUpdater : IUpdater
	{
		private enum PartyState
		{
			NoParty = 0,
			AloneInParty = 1,
			HaveTeammates = 2
		}

		private readonly PartyModel _partyModel;

		private readonly PersonalNotificationModel _notificationModel;

		private readonly PartyLocalization _partyLocalization;

		private readonly Dictionary<long, string> _cachedInvites;

		private PartyState _lastFramePartyState;

		public InviteDeclinedNotificationUpdater(PartyModel partyModel, PersonalNotificationModel notificationModel, PartyLocalization partyLocalization)
		{
		}

		public void Update()
		{
		}

		private void ShowDeclinedInviteNotifications()
		{
		}

		private void ClearCachedInvites()
		{
		}

		private void CacheActualInvites()
		{
		}
	}
}
