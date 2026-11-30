using Core;
using Core.Updater;
using Game.Global;
using Inputs;
using UnityEngine;

namespace Game.MainMenu.FutureUpdates
{
	public class FutureUpdatesDialogUpdater : IUpdater
	{
		private readonly IUpdater _viewUpdater;

		public FutureUpdatesDialogUpdater(FutureUpdatesDialogModel dialogModel, GlobalModel globalModel, MainMenuScreenContent mainMenuScreenContent, Transform dialogContainer, InputActions inputActions, InputHandlersManager inputHandlersManager, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
