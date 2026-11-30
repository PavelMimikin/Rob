using Core.Updater;
using Game.Shared.Models;
using UI;

namespace Game.Global.UI.SkinCenter
{
	public class TouchSkinCenterColorToggleInputUpdater : IUpdater
	{
		private readonly GlobalUISoundModel _soundModel;

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly ClickButtonView _buttonView;

		public TouchSkinCenterColorToggleInputUpdater(GlobalUISoundModel soundModel, SkinCenterDialogModel dialogModel, ClickButtonView buttonView)
		{
		}

		public void Update()
		{
		}
	}
}
