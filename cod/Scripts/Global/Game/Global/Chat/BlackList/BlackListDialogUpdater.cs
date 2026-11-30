using Core;
using Core.Updater;
using Game.Common;
using Inputs;
using Network.Connections;
using UnityEngine;

namespace Game.Global.Chat.BlackList
{
	public class BlackListDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public BlackListDialogUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, InputHandlersManager inputHandlers, InputActions inputActions, RectTransform parent, IRoomConnections roomConnections, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
