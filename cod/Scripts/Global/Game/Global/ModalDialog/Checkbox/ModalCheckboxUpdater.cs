using Core.Pool;
using Core.Updater;
using Game.Shared.Models;
using UI;

namespace Game.Global.ModalDialog.Checkbox
{
	public class ModalCheckboxUpdater : UpdaterPoolItem, IUpdater
	{
		private GlobalUISoundModel _uiSoundModel;

		private ModalCheckboxModel _modalCheckboxModel;

		private ToggleStateView _toggleView;

		private bool _isCheckboxActive;

		public ModalCheckboxUpdater Init(GlobalUISoundModel uiSoundModel, ModalCheckboxModel modalCheckboxModel, ToggleStateView toggleView)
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
