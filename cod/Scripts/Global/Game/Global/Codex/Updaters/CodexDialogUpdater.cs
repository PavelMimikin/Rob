using Core;
using Core.Updater;
using Game.Common;
using Inputs;
using Network.Connection;
using UnityEngine;

namespace Game.Global.Codex.Updaters
{
	public class CodexDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public CodexDialogUpdater(GlobalModel globalModel, IBuffAdapter buffAdapter, GlobalScreenContent globalScreenContent, InputHandlersManager inputHandlersManager, IRoomConnection roomConnection, InputActions inputActions, Transform parent, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
