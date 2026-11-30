using Framework.Async.Awaiter;
using Game.Global.Hardware;
using Game.Shared.Models.Screens;

namespace Game.HardwareWarningDialog
{
	public class HardwareWarningDialogModel : ScreenModel
	{
		public Awaiter<bool> UserAnswerAwaiter { get; private set; }

		public HardwareIssue Issue { get; private set; }

		public void OpenDialog(HardwareIssue issue)
		{
		}

		public void CloseDialog()
		{
		}
	}
}
