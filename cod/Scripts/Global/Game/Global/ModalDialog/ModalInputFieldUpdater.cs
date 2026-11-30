using Core.Pool;
using Core.Updater;
using Game.Global.Clan.ClanSettings;

namespace Game.Global.ModalDialog
{
	public class ModalInputFieldUpdater : UpdaterPoolItem, IUpdater
	{
		private InputFieldWithErrorView _view;

		private ModalInputFieldModel _model;

		private bool _setValidator;

		private string _prevStr;

		private bool IsFocused
		{
			get
			{
				return false;
			}
		}

		public ModalInputFieldUpdater Init(ModalInputFieldModel model, InputFieldWithErrorView view)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void RefreshValue()
		{
		}

		private void Validate()
		{
		}

		private InputFieldWithErrorView.InputFieldState GetState()
		{
			return InputFieldWithErrorView.InputFieldState.Default;
		}

		void IUpdater.Update()
		{
		}
	}
}
