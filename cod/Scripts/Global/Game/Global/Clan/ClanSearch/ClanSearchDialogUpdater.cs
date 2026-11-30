using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Inputs;
using Network.Connections;
using UI;
using UnityEngine;

namespace Game.Global.Clan.ClanSearch
{
	public class ClanSearchDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		private readonly ClanLocalization _clanLocalization;

		public ClanSearchDialogUpdater(GlobalModel globalModel, InputHandlersManager inputHandlersManager, InputActions inputActions, IRegisterDisposable registerDisposable, Transform dialogContainer, GlobalScreenContent globalScreenContent, IRoomConnections roomConnections, INow now, UpdaterPool updaterPool)
		{
		}

		private bool AdviceValidate(string name, out IText result)
		{
			result = null;
			return false;
		}

		private bool FinalValidate(string name, out IText result)
		{
			result = null;
			return false;
		}

		public void Update()
		{
		}
	}
}
