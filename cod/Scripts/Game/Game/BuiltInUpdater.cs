using Core.Updater;
using Game.Screens;
using Inputs;
using Start;
using UnityEngine;

namespace Game
{
	public class BuiltInUpdater : IUpdater
	{
		private readonly BuiltInModel _model;

		private readonly InputHandlersUpdater _inputHandlersUpdater;

		private readonly MaintenanceScreenUpdater _maintenanceScreenUpdater;

		private readonly IUpdater _stopSoundUpdater;

		private readonly IUpdater _gameAnalyticsSendUpdater;

		private readonly IUpdater _networkAnalyticsSendUpdater;

		private bool _isApplicationFocused;

		private CursorLockMode _lastCursorLockMode;

		public BuiltInUpdater(BuiltInModel model, ViewContainer viewContainer)
		{
		}

		public void Update()
		{
		}

		private void UpdateApplicationFocused()
		{
		}

		private void UpdateCursorLockMode()
		{
		}

		private void UpdateApplicationQuit()
		{
		}
	}
}
