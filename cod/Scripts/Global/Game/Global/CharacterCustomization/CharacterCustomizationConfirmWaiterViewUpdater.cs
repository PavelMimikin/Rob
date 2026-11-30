using Core.Updater;
using Game.Global.SkinCenter.UI.Models;

namespace Game.Global.CharacterCustomization
{
	public class CharacterCustomizationConfirmWaiterViewUpdater : IUpdater
	{
		private readonly SkinCenterConfirmModel _confirmModel;

		private readonly CharacterCustomizationDialogView _view;

		private bool _wasAwaiting;

		public CharacterCustomizationConfirmWaiterViewUpdater(SkinCenterConfirmModel confirmModel, CharacterCustomizationDialogView view)
		{
		}

		public void Update()
		{
		}

		private bool IsAwaiting()
		{
			return false;
		}

		private void Apply(bool isAwaiting)
		{
		}
	}
}
