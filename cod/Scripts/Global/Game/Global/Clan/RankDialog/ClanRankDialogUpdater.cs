using Core;
using Core.Updater;
using Game.Common;
using Game.Global.Clan.Model;
using Inputs;
using Network.Connections;
using UnityEngine;

namespace Game.Global.Clan.RankDialog
{
	public class ClanRankDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		private readonly ClanRankDialogModel _dialogModel;

		private readonly ClanRankDialogView _dialogView;

		private readonly ClanMemberModel _clanMember;

		private readonly ClanModel _clanModel;

		private readonly long _publicId;

		public ClanRankDialogUpdater(GlobalModel globalModel, InputHandlersManager inputHandlersManager, InputActions inputActions, IRegisterDisposable registerDisposable, Transform dialogContainer, GlobalScreenContent globalScreenContent, IRoomConnections roomConnections)
		{
		}

		public void Update()
		{
		}

		private bool CanSelect()
		{
			return false;
		}
	}
}
