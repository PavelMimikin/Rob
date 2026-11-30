using Core.Updater;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.SkinCenter;
using UI;

namespace Game.Global.SkinCenter.UI.ViewUpdaters
{
	public class KeyboardSkinCenterHintViewUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly HoldPointerButtonView _backHintView;

		private readonly SkinCenterLocalization _skinCenterLocalization;

		private bool _isBack;

		public KeyboardSkinCenterHintViewUpdater(SkinCenterDialogModel dialogModel, HoldPointerButtonView backHintView, SkinCenterLocalization skinCenterLocalization)
		{
		}

		public void Update()
		{
		}
	}
}
