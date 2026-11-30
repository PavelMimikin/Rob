using Framework.Async.Awaiter;
using Game.Shared.Models.Screens;

namespace Game.ReloadAddressablesDialog
{
	public class ReloadAddressablesDialogModel : ScreenModel
	{
		public Awaiter<bool> UserAnswerAwaiter { get; private set; }

		public void OpenDialog()
		{
		}

		public void CloseDialog()
		{
		}
	}
}
