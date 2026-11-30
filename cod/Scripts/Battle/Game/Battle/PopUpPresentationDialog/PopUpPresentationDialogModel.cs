using Game.Shared.Models.Screens;

namespace Game.Battle.PopUpPresentationDialog
{
	public class PopUpPresentationDialogModel : ScreenModel
	{
		public PresentedObject PresentedObject { get; private set; }

		public bool IsFadeToBlack { get; set; }

		public bool IsActiveForScene
		{
			get
			{
				return false;
			}
		}

		public bool IsActiveForUI
		{
			get
			{
				return false;
			}
		}

		public void Open(PresentedObject presentedObject)
		{
		}
	}
}
