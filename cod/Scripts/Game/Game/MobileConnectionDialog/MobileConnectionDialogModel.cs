using Framework.Async.Awaiter;
using Game.Shared.Models.Screens;

namespace Game.MobileConnectionDialog
{
	public class MobileConnectionDialogModel : ScreenModel
	{
		public Awaiter<bool> UserAnswerAwaiter { get; private set; }

		public long DownloadingSize { get; private set; }

		public void OpenDialog(long downloadingSize)
		{
		}

		public void CloseDialog()
		{
		}
	}
}
