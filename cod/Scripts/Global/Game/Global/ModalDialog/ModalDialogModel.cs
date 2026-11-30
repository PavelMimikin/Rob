using Game.Shared.Models.Screens;

namespace Game.Global.ModalDialog
{
	public class ModalDialogModel : ScreenModel
	{
		public ModalDialogData DataModel { get; private set; }

		public void Clear()
		{
		}

		public void CloseDialog()
		{
		}

		public bool IsOpened(ModalDialogData model)
		{
			return false;
		}

		public void CloseDialogIfOpened(ModalDialogData model)
		{
		}

		public ModalDialogBuilder CreateBuilder()
		{
			return null;
		}

		public void OpenDialog(ModalDialogData model)
		{
		}
	}
}
