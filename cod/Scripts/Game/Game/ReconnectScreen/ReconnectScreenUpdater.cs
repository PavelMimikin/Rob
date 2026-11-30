using Core;
using Core.Updater;
using Game.Global.Models;
using Game.Shared.Models;
using GameStates;
using Inputs;

namespace Game.ReconnectScreen
{
	public class ReconnectScreenUpdater : IUpdater
	{
		public ReconnectScreenUpdater(ReconnectDialogModel dialogModel, CursorLockModel cursorLockModel, ConnectionState connectionState, ReconnectScreenView view, InputActions.UIActions inputActions, InputHandlersManager inputHandlersManager, IRegisterDisposable registerDisposable, GlobalUISoundModel uiSoundModel, ConnectGameLoggerModel connectGameLoggerModel)
		{
		}

		public void Update()
		{
		}
	}
}
