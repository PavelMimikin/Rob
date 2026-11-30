using System.Collections.Generic;
using Core.Updater;
using Game.Global.Localization;
using Game.Shared.Models;
using UnityEngine.Localization;

namespace Game.Global.Party
{
	public class PartyReadyCheckFailedNotificationUpdater : IUpdater
	{
		private readonly PartyModel _partyModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly LocalizedString _memberNotReady;

		private readonly HashSet<long> _notifiedMembers;

		private readonly Dictionary<long, string> _unansweredMembers;

		private bool _wasReadyCheck;

		private bool _wasPlayerReady;

		public PartyReadyCheckFailedNotificationUpdater(GlobalModel globalModel, PartyLocalization partyLocalization)
		{
		}

		public void Update()
		{
		}

		private bool IsReadyCheckTimedOut()
		{
			return false;
		}

		private void TrackMembers()
		{
		}

		private void NotifyUnansweredMembers()
		{
		}

		private void TryNotify(long publicId, string nickname)
		{
		}
	}
}
