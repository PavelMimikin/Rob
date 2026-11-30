using Core;
using Core.Updater;
using Game.Common;
using Game.Global.Chat;
using Inputs;
using Network.Connections;
using UnityEngine;

namespace Game.Global.Party.Dialog
{
	public class PartyManagerDialogUpdater : IUpdater
	{
		private readonly CompositeUpdater _updaters;

		public PartyManagerDialogUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, Transform canvasParent, IRegisterDisposable disposable, InputActions inputActions, InputHandlersManager inputHandlersManager, IRoomConnections roomConnections, ChatDialogModel chatDialogModel)
		{
		}

		public void Update()
		{
		}
	}
}
