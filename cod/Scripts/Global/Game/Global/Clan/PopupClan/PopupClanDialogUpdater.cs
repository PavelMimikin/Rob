using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Inputs;
using Models.Models.Coins;
using UnityEngine;

namespace Game.Global.Clan.PopupClan
{
	public class PopupClanDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public PopupClanDialogUpdater(GlobalModel globalModel, InputHandlersManager inputHandlersManager, InputActions inputActions, Transform dialogContainer, GlobalScreenContent globalScreenContent, INow now, CoinsAccessModel coinsAccessModel, RegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
