using System;
using Core.Pool;
using Core.Updater;
using UnityEngine.InputSystem;

namespace Game.Global.ModalDialog.Button
{
	public class ModalButtonUpdater : UpdaterPoolItem, IUpdater
	{
		private ButtonModel _buttonModel;

		private ButtonView _buttonView;

		private InputAction _holdAction;

		private Func<bool> _buttonValidation;

		private bool _wasPressed;

		public ModalButtonUpdater Init(ButtonModel buttonModel, ButtonView buttonView, InputAction holdAction)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
