using Core.Updater;
using Game.Shared.Models.Screens;
using UI;

namespace Game.Global.UI.SideMenu.Dialog.Input.Updaters
{
	public class CloseDialogInputUpdater : IUpdater
	{
		private readonly PointerButtonView _pointerButtonView;

		private readonly IScreenModel _dialog;

		public CloseDialogInputUpdater(PointerButtonView pointerButtonView, IScreenModel dialog)
		{
		}

		public void Update()
		{
		}
	}
}
