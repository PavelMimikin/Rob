using System.Threading;
using System.Threading.Tasks;
using Game.Shared.Models.Screens;

namespace Game.Global.Mail.Models
{
	public class MailDialogModel : ScreenModel
	{
		public const int NoSelection = -1;

		public int SelectedMailId { get; set; }

		public CancellationTokenSource LoadingSource { get; set; }

		public CancellationTokenSource UnloadingSource { get; set; }

		public bool Loaded { get; set; }

		public Task SkinCenterSpritesLoadingTask { get; set; }
	}
}
