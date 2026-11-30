using System;
using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Inputs;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace Game.Global.ModalDialog
{
	public class ModalDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private readonly List<IUpdater> _inputUpdaters;

		private ModalDialogData _model;

		private ModalDialogModel _modalDialogModel;

		private GlobalModel _globalModel;

		private InputHandlersManager _inputHandlersManager;

		private IInputHandler _inputHandler;

		private IDisposable _disposableContent;

		private ModalDialogComponentFactory _modalDialogComponentFactory;

		public ModalDialogUpdater Init(ModalDialogModel modalDialogModel, GlobalScreenContent globalScreenContent, GlobalModel globalModel, InputHandlersManager inputHandlersManager, InputActions inputActions, Transform canvasParent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private static void SetText(LocalizedString modelLocalizedString, LocalizeStringEvent viewLocalizedStringEvent)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
