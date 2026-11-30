using System;
using Core.Pool;
using Core.Updater;
using UI;

namespace Game.Global.ModalDialog.Button
{
	public class ModalPrimaryButtonCooldownUpdater : UpdaterPoolItem, IUpdater
	{
		private ModalDialogData _modalDialogData;

		private TextLabel<TimeSpan> _cooldownText;

		private bool _isOnCooldown;

		public ModalPrimaryButtonCooldownUpdater Init(ModalDialogData modalDialogData, TextLabel<TimeSpan> cooldownText)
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
