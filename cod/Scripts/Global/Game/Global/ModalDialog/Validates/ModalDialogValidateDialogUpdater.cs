using System;
using Core.Pool;
using Core.Updater;
using Game.Shared.Models.Screens;

namespace Game.Global.ModalDialog.Validates
{
	public class ModalDialogValidateDialogUpdater : UpdaterPoolItem, IUpdater
	{
		private Func<bool> _validation;

		private IScreenModel _screen;

		public ModalDialogValidateDialogUpdater Init(Func<bool> validation, IScreenModel screen)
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
