using Core;
using Core.Updater;
using Game.ExitScreen;
using Game.Global;
using Game.Global.ServerShutdownNotifications;
using UnityEngine.InputSystem;

namespace Game.Screens
{
	public class MaintenanceScreenUpdater : IUpdater
	{
		private readonly MaintenanceScreenModel _maintenanceScreenModel;

		private readonly EndGameModel _endGameModel;

		private readonly CursorLockModel _cursorLockModel;

		private readonly MaintenanceScreenView _maintenanceScreenView;

		private readonly InputAction _submit;

		public MaintenanceScreenUpdater(MaintenanceScreenModel maintenanceScreenModel, EndGameModel endGameModel, CursorLockModel cursorLockModel, MaintenanceScreenView maintenanceScreenView, InputAction submit)
		{
		}

		public void Update()
		{
		}

		private void QuitApplication()
		{
		}
	}
}
