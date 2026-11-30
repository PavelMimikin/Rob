using System;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.PlotLoot.Dialog.View;
using Game.Global;
using Game.Shared.Models;

namespace Game.Battle.PlotLoot.Dialog
{
	public class PlotLootDialogInputUpdater : UpdaterPoolItem, IUpdater
	{
		private PlotLootDialogModel _model;

		private InputActions _inputActions;

		private IUpdater _updater;

		private readonly TabData<PlotLootTab> _currentTab;

		private bool _isTakeAllAvailable;

		private GlobalUISoundModel _uiSoundModel;

		private readonly Action _playSound;

		public PlotLootDialogInputUpdater Init(PlotLootDialogModel model, GlobalUISoundModel uiSoundModel, InputActions inputActions, PlotLootDialogView view, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateTabs()
		{
		}

		private void PlaySound()
		{
		}

		private void UpdateTakeAllAction()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
