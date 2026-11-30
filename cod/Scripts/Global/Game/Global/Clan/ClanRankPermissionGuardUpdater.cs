using System;
using Core.Updater;
using Game.Global.Clan.Model;
using Game.Shared.Models;
using Game.Shared.Models.Screens;
using Models.References.Clan;
using UnityEngine.Localization;

namespace Game.Global.Clan
{
	public class ClanRankPermissionGuardUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly Func<ClanRankDescription, bool> _hasPermission;

		private readonly IScreenModel _screen;

		private readonly PersonalNotificationModel _notificationModel;

		private readonly LocalizedString _notification;

		private ClanRankDescription _lastRank;

		public ClanRankPermissionGuardUpdater(ClanModel clanModel, Func<ClanRankDescription, bool> hasPermission, IScreenModel screen, PersonalNotificationModel notificationModel, LocalizedString notification)
		{
		}

		public void Update()
		{
		}
	}
}
